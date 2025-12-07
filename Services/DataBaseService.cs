using System;
using System.Threading.Tasks;
using DynamicData;
using Reactive_Demo_GUI.Models;

namespace Reactive_Demo_GUI.Services;

public class DataBaseService
{
    private readonly SourceList<PersonDto> _sourcePersons = new();
    private readonly DataBaseContext _db = new();

    public IObservable<IChangeSet<PersonDto>> Connect() => _sourcePersons.Connect();

    public async Task LoadAsync()
    {
        var persons = await _db.GetAllAsync();
        _sourcePersons.Clear();
        _sourcePersons.AddRange(persons);
    }

    public async Task FilterAsync(string name)
    {
        var persons = await _db.GetAllByNameAsync(name);
        _sourcePersons.Clear();
        _sourcePersons.AddRange(persons);
    }
}