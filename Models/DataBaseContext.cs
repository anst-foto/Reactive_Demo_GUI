using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using Npgsql;

namespace Reactive_Demo_GUI.Models;

public class DataBaseContext
{
    private const string ConnectionString = "Server=127.0.0.1;Port=5432;Database=postgres;User Id=postgres;Password=1234;";
    private readonly NpgsqlConnection _db;

    public DataBaseContext()
    {
        _db = new NpgsqlConnection(ConnectionString);
        
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
    }

    public async Task<IEnumerable<PersonDto>> GetAllAsync()
    {
        const string sql = "SELECT * FROM table_persons";
        var persons = await _db.QueryAsync<PersonDto>(sql);
        
        return persons;
    }
    
    public async Task<IEnumerable<PersonDto>> GetAllByNameAsync(string name)
    {
        const string sql = """
                           SELECT * 
                           FROM table_persons 
                           WHERE last_name = @name OR first_name = @name
                           """;
        var persons = await _db.QueryAsync<PersonDto>(sql, new {name});
        
        return persons;
    }
}