using ProveedoresApp.Models;
using SQLite;

namespace ProveedoresApp.Services;

public class ProveedorService
{
    
    private readonly SQLiteAsyncConnection _db;

    public ProveedorService(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
        _db.CreateTableAsync<Proveedor>().Wait();
    }

    public Task<List<Proveedor>> GetProveedoresAsync() => _db.Table<Proveedor>().ToListAsync();
    public Task<int> AddProveedorAsync(Proveedor proveedor) => _db.InsertAsync(proveedor);
    public Task<int> UpdateProveedorAsync(Proveedor proveedor) => _db.UpdateAsync(proveedor);
    public Task<int> DeleteProveedorAsync(Proveedor proveedor) => _db.DeleteAsync(proveedor);
    
} // Fin de class