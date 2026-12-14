using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DoItNow.Localization;
using DoItNow.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace DoItNow.ViewModels
{
    /// <summary>Elemento de la papelera ya preparado para mostrarse en la lista.</summary>
    public sealed class TrashRow
    {
        public TrashKind Kind { get; init; }
        public int Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Glyph { get; init; } = string.Empty;
        public string KindLabel { get; init; } = string.Empty;
        public string MetaLabel { get; init; } = string.Empty;
    }

    /// <summary>
    /// Papelera: lista lo eliminado, permite restaurarlo o borrarlo definitivamente.
    /// Los elementos se conservan hasta que el usuario vacía la papelera.
    /// </summary>
    public partial class TrashViewModel : ObservableObject
    {
        private readonly TrashService _trashService;
        private readonly Action? _onChanged;

        public ObservableCollection<TrashRow> Items { get; } = new();

        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private bool _hasItems;
        [ObservableProperty] private string _countLabel = string.Empty;
        [ObservableProperty] private string _statusMessage = string.Empty;

        public bool IsEmpty => !HasItems;

        public TrashViewModel(Action? onChanged = null)
        {
            _trashService = new TrashService();
            _onChanged = onChanged;
        }

        partial void OnHasItemsChanged(bool value) => OnPropertyChanged(nameof(IsEmpty));

        public async Task LoadAsync()
        {
            try
            {
                IsBusy = true;
                var records = await _trashService.GetItemsAsync();

                Items.Clear();
                foreach (var record in records)
                    Items.Add(ToRow(record));

                HasItems = Items.Count > 0;
                CountLabel = Items.Count == 1
                    ? Loc.T("1 elemento")
                    : Loc.F("{0} elementos", Items.Count);
            }
            catch (Exception ex)
            {
                StatusMessage = Loc.F("❌ No se pudo cargar la papelera: {0}", ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RestoreAsync(TrashRow? row)
        {
            if (row is null || IsBusy) return;

            try
            {
                IsBusy = true;
                await _trashService.RestoreAsync(row.Kind, row.Id);
                StatusMessage = Loc.F("✓ Se restauró «{0}».", row.Title);
                _onChanged?.Invoke();
                await LoadAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = Loc.F("❌ No se pudo restaurar: {0}", ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task DeleteForeverAsync(TrashRow? row)
        {
            if (row is null || IsBusy) return;

            if (!DialogService.Confirm(
                    Loc.T("Eliminar definitivamente"),
                    Loc.F("¿Eliminar «{0}» definitivamente? Esta acción no se puede deshacer.", row.Title)))
                return;

            try
            {
                IsBusy = true;
                await _trashService.DeleteForeverAsync(row.Kind, row.Id);
                StatusMessage = Loc.F("🗑 «{0}» eliminado definitivamente.", row.Title);
                _onChanged?.Invoke();
                await LoadAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = Loc.F("❌ No se pudo eliminar: {0}", ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task EmptyAsync()
        {
            if (!HasItems || IsBusy) return;

            if (!DialogService.Confirm(
                    Loc.T("Vaciar papelera"),
                    Loc.T("¿Vaciar la papelera? Se eliminarán definitivamente todos los elementos. Esta acción no se puede deshacer.")))
                return;

            try
            {
                IsBusy = true;
                await _trashService.EmptyAsync();
                StatusMessage = Loc.T("🗑 Papelera vaciada.");
                _onChanged?.Invoke();
                await LoadAsync();
            }
            catch (Exception ex)
            {
                StatusMessage = Loc.F("❌ No se pudo vaciar la papelera: {0}", ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private static TrashRow ToRow(TrashRecord record)
        {
            var (glyph, kindLabel, detail) = record.Kind switch
            {
                TrashKind.Task => ("✅", Loc.T("Tarea"), CategoryLabel(record.Detail)),
                TrashKind.Note => ("📝", Loc.T("Nota"), Loc.T(record.Detail)),
                TrashKind.VaultEntry => ("🔑", Loc.T("Entrada de bóveda"), Loc.T(record.Detail)),
                _ => ("📎", Loc.T("Adjunto"), Loc.F("En «{0}»", record.Detail))
            };

            var title = string.IsNullOrWhiteSpace(record.Title)
                ? Loc.T("Sin título")
                : record.Title;

            var deletedAt = record.DeletedAt.ToLocalTime().ToString("g");
            var deletedLabel = Loc.F("Eliminado el {0}", deletedAt);

            var meta = string.IsNullOrWhiteSpace(detail)
                ? deletedLabel
                : $"{detail} · {deletedLabel}";

            return new TrashRow
            {
                Kind = record.Kind,
                Id = record.Id,
                Title = title,
                Glyph = glyph,
                KindLabel = kindLabel,
                MetaLabel = meta
            };
        }

        private static string CategoryLabel(string category) => category switch
        {
            "Work" => Loc.T("Trabajo"),
            "Health" => Loc.T("Salud"),
            "Study" => Loc.T("Estudio"),
            "Personal" => Loc.T("Personal"),
            _ => Loc.T("Otros")
        };
    }
}
