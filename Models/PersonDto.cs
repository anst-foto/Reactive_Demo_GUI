using System;

namespace Reactive_Demo_GUI.Models;

public class PersonDto
{
    public Guid Id { get; set; }
    public string LastName {get; set;}
    public string FirstName {get; set;}
    
    public string FullName => $"{LastName} {FirstName}";
    public string ShortId => Id.ToString()[0..8];
    
    public override string ToString() => $"#{ShortId} {FullName}";
}