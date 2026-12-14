using DoItNow.Data;
using DoItNow.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DoItNow.Services
{
    public enum TrashKind
    {
        Task,
        Note,
        VaultEntry,
        VaultAttachment
    }

    /// <summary>Elemento eliminado que todavía puede restaurarse.</summary>
    public sealed class TrashRecord
    {
        public TrashKind Kind { get; set; }
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Detail { get; set; } = string.Empty;
        public DateTime DeletedAt { get; set; }
    }

    /// <summary>
    /// Papelera local: tareas, notas, entradas de bóveda y adjuntos usan borrado lógico
    /// (<c>DeletedAt</c>). Este servicio restaura o elimina definitivamente esos registros.
    /// </summary>
    public class TrashService
    {
        public TrashService()
        {
            using var db = new AppDbContext();
            db.InitializeDatabase();
        }

        public async Task<List<TrashRecord>> GetItemsAsync()
        {
            using var db = new AppDbContext();

            var tasks = await db.Tasks
                .AsNoTracking()
                .Where(t => t.DeletedAt != null)
                .Select(t => new { t.Id, t.Title, t.Category, t.DeletedAt })
                .ToListAsync();

            var notes = await db.CodeNotes
                .AsNoTracking()
                .Where(n => n.DeletedAt != null)
                .Select(n => new { n.Id, n.Title, n.Language, n.DeletedAt })
                .ToListAsync();

            var entries = await db.VaultEntries
                .AsNoTracking()
                .Where(e => e.DeletedAt != null)
                .Select(e => new { e.Id, e.Title, e.EntryType, e.DeletedAt })
                .ToListAsync();

            var attachments = await (
                from a in db.VaultAttachments.AsNoTracking()
                join e in db.VaultEntries.AsNoTracking() on a.VaultEntryId equals e.Id
                where a.DeletedAt != null && e.DeletedAt == null
                select new { a.Id, a.FileName, a.SizeBytes, a.DeletedAt, EntryTitle = e.Title })
                .ToListAsync();

            var items = new List<TrashRecord>();

            items.AddRange(tasks.Select(t => new TrashRecord
            {
                Kind = TrashKind.Task,
                Id = t.Id,
                Title = t.Title,
                Detail = t.Category.ToString(),
                DeletedAt = t.DeletedAt!.Value
            }));

            items.AddRange(notes.Select(n => new TrashRecord
            {
                Kind = TrashKind.Note,
                Id = n.Id,
                Title = n.Title,
                Detail = n.Language,
                DeletedAt = n.DeletedAt!.Value
            }));

            items.AddRange(entries.Select(e => new TrashRecord
            {
                Kind = TrashKind.VaultEntry,
                Id = e.Id,
                Title = e.Title,
                Detail = e.EntryType,
                DeletedAt = e.DeletedAt!.Value
            }));

            items.AddRange(attachments.Select(a => new TrashRecord
            {
                Kind = TrashKind.VaultAttachment,
                Id = a.Id,
                Title = a.FileName,
                Detail = a.EntryTitle,
                DeletedAt = a.DeletedAt!.Value
            }));

            return items
                .OrderByDescending(i => i.DeletedAt)
                .ToList();
        }

        public async Task RestoreAsync(TrashKind kind, int id)
        {
            using var db = new AppDbContext();

            switch (kind)
            {
                case TrashKind.Task:
                    var task = await db.Tasks.FindAsync(id);
                    if (task != null)
                    {
                        task.DeletedAt = null;
                        task.UpdatedAt = DateTime.Now;
                    }
                    break;

                case TrashKind.Note:
                    var note = await db.CodeNotes.FindAsync(id);
                    if (note != null)
                    {
                        note.DeletedAt = null;
                        note.UpdatedAt = DateTime.Now;
                    }
                    break;

                case TrashKind.VaultEntry:
                    var entry = await db.VaultEntries.FindAsync(id);
                    if (entry != null)
                    {
                        entry.DeletedAt = null;
                        entry.UpdatedAt = DateTime.Now;
                    }
                    break;

                case TrashKind.VaultAttachment:
                    var attachment = await db.VaultAttachments.FindAsync(id);
                    var parent = attachment == null
                        ? null
                        : await db.VaultEntries.FindAsync(attachment.VaultEntryId);
                    if (attachment != null && parent?.DeletedAt == null)
                        attachment.DeletedAt = null;
                    break;
            }

            await db.SaveChangesAsync();
        }

        public async Task DeleteForeverAsync(TrashKind kind, int id)
        {
            using var db = new AppDbContext();

            switch (kind)
            {
                case TrashKind.Task:
                    var task = await db.Tasks
                        .Include(t => t.SubTasks)
                        .FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt != null);
                    if (task != null)
                    {
                        db.SubTasks.RemoveRange(task.SubTasks);
                        db.Tasks.Remove(task);
                    }
                    break;

                case TrashKind.Note:
                    var note = await db.CodeNotes
                        .FirstOrDefaultAsync(n => n.Id == id && n.DeletedAt != null);
                    if (note != null)
                        db.CodeNotes.Remove(note);
                    break;

                case TrashKind.VaultEntry:
                    var entry = await db.VaultEntries
                        .FirstOrDefaultAsync(e => e.Id == id && e.DeletedAt != null);
                    if (entry != null)
                    {
                        var attachments = await db.VaultAttachments
                            .Where(a => a.VaultEntryId == entry.Id)
                            .ToListAsync();
                        db.VaultAttachments.RemoveRange(attachments);
                        db.VaultEntries.Remove(entry);
                    }
                    break;

                case TrashKind.VaultAttachment:
                    var attachment = await db.VaultAttachments
                        .FirstOrDefaultAsync(a => a.Id == id && a.DeletedAt != null);
                    if (attachment != null)
                        db.VaultAttachments.Remove(attachment);
                    break;
            }

            await db.SaveChangesAsync();
        }

        public async Task EmptyAsync()
        {
            using var db = new AppDbContext();

            var tasks = await db.Tasks
                .Include(t => t.SubTasks)
                .Where(t => t.DeletedAt != null)
                .ToListAsync();
            db.SubTasks.RemoveRange(tasks.SelectMany(t => t.SubTasks));
            db.Tasks.RemoveRange(tasks);

            var notes = await db.CodeNotes
                .Where(n => n.DeletedAt != null)
                .ToListAsync();
            db.CodeNotes.RemoveRange(notes);

            var entries = await db.VaultEntries
                .Where(e => e.DeletedAt != null)
                .ToListAsync();
            var entryIds = entries.Select(e => e.Id).ToList();

            var attachments = await db.VaultAttachments
                .Where(a => a.DeletedAt != null || entryIds.Contains(a.VaultEntryId))
                .ToListAsync();

            db.VaultAttachments.RemoveRange(attachments);
            db.VaultEntries.RemoveRange(entries);

            await db.SaveChangesAsync();
        }
    }
}
