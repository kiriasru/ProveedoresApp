using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProveedoresApp.Models;
using ProveedoresApp.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.IO;

namespace ProveedoresApp.ViewModels;

public partial class ProveedoresViewModel : ObservableObject
{
    private readonly ProveedorService _service;

    [ObservableProperty]
    ObservableCollection<Proveedor> proveedores = new();

    [ObservableProperty]
    Proveedor proveedorActual = new();

    [ObservableProperty]
    bool isEditing;

    public ProveedoresViewModel()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "proveedores.db3");
        _service = new ProveedorService(dbPath);
        _ = CargarProveedores();
    }

    [RelayCommand]
    public async Task CargarProveedores()
    {
        var lista = await _service.GetProveedoresAsync();
        Proveedores = new ObservableCollection<Proveedor>(lista);
    }

    [RelayCommand]
    public async Task GuardarProveedor()
    {
        if (string.IsNullOrWhiteSpace(ProveedorActual.Nombre))
            return;

        if (IsEditing)
            await _service.UpdateProveedorAsync(ProveedorActual);
        else
            await _service.AddProveedorAsync(ProveedorActual);

        ProveedorActual = new Proveedor();
        IsEditing = false;
        await CargarProveedores();
    }

    [RelayCommand]
    public void EditarProveedor(Proveedor proveedor)
    {
        ProveedorActual = new Proveedor
        {
            Id = proveedor.Id,
            Nombre = proveedor.Nombre,
            Telefono = proveedor.Telefono,
            Email = proveedor.Email,
            Direccion = proveedor.Direccion,
            Categoria = proveedor.Categoria
        };
        IsEditing = true;
    }

    [RelayCommand]
    public async Task EliminarProveedor(Proveedor proveedor)
    {
        await _service.DeleteProveedorAsync(proveedor);
        await CargarProveedores();
    }

    [RelayCommand]
    public void CancelarEdicion()
    {
        ProveedorActual = new Proveedor();
        IsEditing = false;
    }
}