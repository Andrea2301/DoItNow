using DoItNow.Data;
using DoItNow.Models;
using DoItNow.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace DoItNow.Tests;

public class TrashServiceTests
{
    [Fact]
    public async Task RestoreTask_MakesItVisibleAgain()
    {
        using var env = new TestEnvironment();
        var trash = new TrashService();

        int id;
        await using (var db = new AppDbContext())
        {
            var task = new TaskItem { Title = "Tarea borrada", DeletedAt = DateTime.Now };
            db.Tasks.Add(task);
            await db.SaveChangesAsync();
            id = task.Id;
        }

        var items = await trash.GetItemsAsync();
        Assert.Contains(items, i => i.Kind == TrashKind.Task && i.Id == id);

        await trash.RestoreAsync(TrashKind.Task, id);

        await using var check = new AppDbContext();
        var restored = await check.Tasks.FindAsync(id);
        Assert.NotNull(restored);
        Assert.Null(restored!.DeletedAt);
    }

    [Fact]
    public async Task DeleteForever_RemovesTaskAndItsSubTasks()
    {
        using var env = new TestEnvironment();
        var trash = new TrashService();

        int id;
        await using (var db = new AppDbContext())
        {
            var task = new TaskItem { Title = "Para siempre", DeletedAt = DateTime.Now };
            task.SubTasks.Add(new SubTaskItem { Title = "Subtarea" });
            db.Tasks.Add(task);
            await db.SaveChangesAsync();
            id = task.Id;
        }

        await trash.DeleteForeverAsync(TrashKind.Task, id);

        await using var check = new AppDbContext();
        Assert.Null(await check.Tasks.FindAsync(id));
        Assert.Equal(0, await check.SubTasks.CountAsync());
    }

    [Fact]
    public async Task Empty_RemovesOnlyDeletedItemsAndTheirAttachments()
    {
        using var env = new TestEnvironment();
        var trash = new TrashService();

        int liveEntryId;
        await using (var db = new AppDbContext())
        {
            db.CodeNotes.Add(new CodeNote { Title = "Nota borrada", DeletedAt = DateTime.Now });
            db.CodeNotes.Add(new CodeNote { Title = "Nota activa" });

            var deletedEntry = new VaultEntry { Title = "Bóveda borrada", DeletedAt = DateTime.Now };
            db.VaultEntries.Add(deletedEntry);

            var liveEntry = new VaultEntry { Title = "Bóveda activa" };
            db.VaultEntries.Add(liveEntry);
            await db.SaveChangesAsync();
            liveEntryId = liveEntry.Id;

            db.VaultAttachments.AddRange(
                new VaultAttachment
                {
                    VaultEntryId = deletedEntry.Id,
                    FileName = "borrado.txt",
                    DeletedAt = DateTime.Now
                },
                new VaultAttachment
                {
                    VaultEntryId = liveEntryId,
                    FileName = "activo.txt"
                });
            await db.SaveChangesAsync();
        }

        await trash.EmptyAsync();

        await using var check = new AppDbContext();
        Assert.Equal(1, await check.CodeNotes.CountAsync());
        Assert.Equal(0, await check.CodeNotes.CountAsync(n => n.DeletedAt != null));
        Assert.Equal(0, await check.VaultEntries.CountAsync(e => e.DeletedAt != null));

        var remainingEntry = await check.VaultEntries.FindAsync(liveEntryId);
        Assert.NotNull(remainingEntry);

        var attachments = await check.VaultAttachments.ToListAsync();
        Assert.Single(attachments);
        Assert.Equal("activo.txt", attachments[0].FileName);
    }
}
