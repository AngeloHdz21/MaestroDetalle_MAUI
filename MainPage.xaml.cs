using PruebaAppsMoviles_HernandezAngelo.Data;
using PruebaAppsMoviles_HernandezAngelo.Models;

namespace PruebaAppsMoviles_HernandezAngelo;

public partial class MainPage : ContentPage
{
    private readonly Camiones camionesDb;

    public MainPage()
    {
        InitializeComponent();
        camionesDb = new Camiones("fletes.db");
    }

    public MainPage(Compania compania, Camion? camion)
    {
        InitializeComponent();
        camionesDb = new Camiones("fletes.db");

        CompaniaInfoLabel.Text = $"Compañía: {compania.Nombre} (ID: {compania.Id})";
        CompaniaIdEntry.Text = compania.Id.ToString();

        if (camion != null)
        {
            IdEntry.Text = camion.Id.ToString();
            PlacaEntry.Text = camion.Placa;
            MarcaEntry.Text = camion.Marca;
            ModeloEntry.Text = camion.Modelo;
            CapacidadEntry.Text = camion.CapacidadToneladas.ToString();
            ConductorEntry.Text = camion.Conductor;
            EstadoEntry.Text = camion.Estado;
        }
        else
        {
            LimpiarCamposCamion();
        }
    }

    private void LimpiarCamposCamion()
    {
        IdEntry.Text = string.Empty;
        PlacaEntry.Text = string.Empty;
        MarcaEntry.Text = string.Empty;
        ModeloEntry.Text = string.Empty;
        CapacidadEntry.Text = string.Empty;
        ConductorEntry.Text = string.Empty;
        EstadoEntry.Text = string.Empty;
    }

    private async void cmdCrear_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(PlacaEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Ingrese la placa del camión", "OK");
                return;
            }

            if (!int.TryParse(CompaniaIdEntry.Text, out int companiaId))
            {
                await DisplayAlertAsync("Validación", "Compañía no válida", "OK");
                return;
            }

            double.TryParse(CapacidadEntry.Text, out double capacidad);

            Camion nuevoCamion = camionesDb.Insertar(new Camion
            {
                CompaniaId = companiaId,
                Placa = PlacaEntry.Text.Trim(),
                Marca = MarcaEntry.Text?.Trim() ?? string.Empty,
                Modelo = ModeloEntry.Text?.Trim() ?? string.Empty,
                CapacidadToneladas = capacidad,
                Conductor = ConductorEntry.Text?.Trim() ?? string.Empty,
                Estado = EstadoEntry.Text?.Trim() ?? string.Empty
            });

            IdEntry.Text = nuevoCamion.Id.ToString();
            await DisplayAlertAsync("Éxito", "Camión creado con éxito", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al crear el camión: " + ex.Message, "OK");
        }
    }

    private async void cmdLeer_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id))
            {
                await DisplayAlertAsync("Validación", "Ingrese un Id válido de camión", "OK");
                return;
            }

            Camion? camion = camionesDb.LeerPorId(id);
            if (camion != null)
            {
                CompaniaIdEntry.Text = camion.CompaniaId.ToString();
                PlacaEntry.Text = camion.Placa;
                MarcaEntry.Text = camion.Marca;
                ModeloEntry.Text = camion.Modelo;
                CapacidadEntry.Text = camion.CapacidadToneladas.ToString();
                ConductorEntry.Text = camion.Conductor;
                EstadoEntry.Text = camion.Estado;
            }
            else
            {
                await DisplayAlertAsync("Información", "Camión no encontrado", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al leer el camión: " + ex.Message, "OK");
        }
    }

    private async void cmdActualizar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id) || !int.TryParse(CompaniaIdEntry.Text, out int companiaId))
            {
                await DisplayAlertAsync("Validación", "Verifique el Id del camión y de la compañía", "OK");
                return;
            }

            double.TryParse(CapacidadEntry.Text, out double capacidad);

            bool actualizado = camionesDb.Actualizar(new Camion
            {
                Id = id,
                CompaniaId = companiaId,
                Placa = PlacaEntry.Text?.Trim() ?? string.Empty,
                Marca = MarcaEntry.Text?.Trim() ?? string.Empty,
                Modelo = ModeloEntry.Text?.Trim() ?? string.Empty,
                CapacidadToneladas = capacidad,
                Conductor = ConductorEntry.Text?.Trim() ?? string.Empty,
                Estado = EstadoEntry.Text?.Trim() ?? string.Empty
            });

            if (actualizado)
            {
                await DisplayAlertAsync("Éxito", "Camión actualizado con éxito", "OK");
            }
            else
            {
                await DisplayAlertAsync("Información", "No se pudo actualizar el camión", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al actualizar el camión: " + ex.Message, "OK");
        }
    }

    private async void cmdBorrar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id))
            {
                await DisplayAlertAsync("Validación", "Ingrese un Id válido de camión", "OK");
                return;
            }

            bool eliminado = camionesDb.Eliminar(id);
            if (eliminado)
            {
                LimpiarCamposCamion();
                await DisplayAlertAsync("Éxito", "Camión eliminado con éxito", "OK");
            }
            else
            {
                await DisplayAlertAsync("Información", "No se pudo eliminar el camión", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al eliminar el camión: " + ex.Message, "OK");
        }
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
