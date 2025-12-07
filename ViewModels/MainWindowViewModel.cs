using System;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using System.Threading.Tasks;
using DynamicData;
using Reactive_Demo_GUI.Models;
using Reactive_Demo_GUI.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Reactive_Demo_GUI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly DataBaseService _db = new();
    
    public MainWindowViewModel()
    {
        _db.Connect()
            .Bind(out _persons)
            .Subscribe();

        this.WhenAnyValue(x => x.SearchText)
            .Throttle(TimeSpan.FromSeconds(0.8), RxApp.TaskpoolScheduler)
            .Select(query => query?.Trim())
            .DistinctUntilChanged()
            .Where(query => !string.IsNullOrWhiteSpace(query))
            .ObserveOn(RxApp.MainThreadScheduler)
            .InvokeCommand(SearchCommand!);
    }
    
    #region Observables

    [Reactive] private string? _searchText;

    private readonly ReadOnlyObservableCollection<PersonDto> _persons;
    public ReadOnlyObservableCollection<PersonDto> Persons => _persons;
    

    #endregion
    
    #region Commands

    [ReactiveCommand]
    private async Task Load() => await _db.LoadAsync();
    
    [ReactiveCommand]
    private async Task Search(string query) => await _db.FilterAsync(query);
    

    #endregion
}