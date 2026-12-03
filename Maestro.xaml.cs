using PruebaAppsMoviles_HernandezAngelo.Data;
using PruebaAppsMoviles_HernandezAngelo.Models;

namespace PruebaAppsMoviles_HernandezAngelo;

public partial class Maestro : ContentPage
{
    private readonly Companias companiasDb;
    private readonly Camiones camionesDb;
    private Compania? companiaSeleccionada;

    public Maestro()
    {
        InitializeComponent();
        companiasDb = new Companias("fletes.db");
        camionesDb = new Camiones("fletes.db");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarCompanias();
        if (companiaSeleccionada != null)
        {
            CargarCamiones(companiaSeleccionada);
        }
    }

    private void CargarCompanias()
    {
        CompaniasCollectionView.ItemsSource = companiasDb.Leer();
    }

    private void CargarCamiones(Compania compania)
    {
        CamionesTituloLabel.Text = $"Camiones de: {compania.Nombre}";
        CamionesCollectionView.ItemsSource = camionesDb.LeerPorCompania(compania.Id);
    }

    private void LimpiarFormulario()
    {
        companiaSeleccionada = null;
        IdEntry.Text = string.Empty;
        NombreEntry.Text = string.Empty;
        RucEntry.Text = string.Empty;
        TelefonoEntry.Text = string.Empty;
        CiudadEntry.Text = string.Empty;
        CompaniasCollectionView.SelectedItem = null;
        CamionesTituloLabel.Text = "Camiones de la Compañía (Detalle)";
        CamionesCollectionView.ItemsSource = null;
    }

    private void MostrarCompaniaEnFormulario(Compania compania)
    {
        companiaSeleccionada = compania;
        IdEntry.Text = compania.Id.ToString();
        NombreEntry.Text = compania.Nombre;
        RucEntry.Text = compania.Ruc;
        TelefonoEntry.Text = compania.Telefono;
        CiudadEntry.Text = compania.Ciudad;
        CargarCamiones(compania);
    }

    private async void cmdCrear_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NombreEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Ingrese el nombre de la compañía", "OK");
                return;
            }

            Compania nueva = companiasDb.Insertar(new Compania
            {
                Nombre = NombreEntry.Text.Trim(),
                Ruc = RucEntry.Text?.Trim() ?? string.Empty,
                Telefono = TelefonoEntry.Text?.Trim() ?? string.Empty,
                Ciudad = CiudadEntry.Text?.Trim() ?? string.Empty
            });

            MostrarCompaniaEnFormulario(nueva);
            CargarCompanias();
            await DisplayAlertAsync("Éxito", "Compañía creada con éxito", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al crear la compañía: " + ex.Message, "OK");
        }
    }

    private async void cmdLeer_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(NombreEntry.Text))
            {
                List<Compania> encontradas = companiasDb.BuscarPorNombre(NombreEntry.Text.Trim());
                CompaniasCollectionView.ItemsSource = encontradas;
                if (encontradas.Count == 0)
                {
                    await DisplayAlertAsync("Información", "No se encontraron compañías con ese nombre", "OK");
                }
                return;
            }

            if (int.TryParse(IdEntry.Text, out int id))
            {
                Compania? compania = companiasDb.LeerPorId(id);
                if (compania != null)
                {
                    MostrarCompaniaEnFormulario(compania);
                    CargarCompanias();
                }
                else
                {
                    await DisplayAlertAsync("Información", "Compañía no encontrada", "OK");
                }
                return;
            }

            CargarCompanias();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al leer compañías: " + ex.Message, "OK");
        }
    }

    private async void cmdActualizar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id))
            {
                await DisplayAlertAsync("Validación", "Seleccione o ingrese un Id válido de compañía", "OK");
                return;
            }

            Compania compania = new Compania
            {
                Id = id,
                Nombre = NombreEntry.Text?.Trim() ?? string.Empty,
                Ruc = RucEntry.Text?.Trim() ?? string.Empty,
                Telefono = TelefonoEntry.Text?.Trim() ?? string.Empty,
                Ciudad = CiudadEntry.Text?.Trim() ?? string.Empty
            };

            bool actualizada = companiasDb.Actualizar(compania);
            if (actualizada)
            {
                MostrarCompaniaEnFormulario(compania);
                CargarCompanias();
                await DisplayAlertAsync("Éxito", "Compañía actualizada con éxito", "OK");
            }
            else
            {
                await DisplayAlertAsync("Información", "No se pudo actualizar la compañía", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al actualizar la compañía: " + ex.Message, "OK");
        }
    }

    private async void cmdBorrar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id))
            {
                await DisplayAlertAsync("Validación", "Seleccione o ingrese un Id válido de compañía", "OK");
                return;
            }

            bool eliminado = companiasDb.Eliminar(id);
            if (eliminado)
            {
                LimpiarFormulario();
                CargarCompanias();
                await DisplayAlertAsync("Éxito", "Compañía y sus camiones eliminados con éxito", "OK");
            }
            else
            {
                await DisplayAlertAsync("Información", "No se pudo eliminar la compañía", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al eliminar la compañía: " + ex.Message, "OK");
        }
    }

    private void cmdLimpiar_Clicked(object? sender, EventArgs e)
    {
        LimpiarFormulario();
        CargarCompanias();
    }

    private void CompaniasCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Compania seleccion)
        {
            MostrarCompaniaEnFormulario(seleccion);
        }
    }

    private async void CamionesCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Camion camionSeleccionado && companiaSeleccionada != null)
        {
            CamionesCollectionView.SelectedItem = null;
            await Navigation.PushAsync(new MainPage(companiaSeleccionada, camionSeleccionado));
        }
    }

    private async void cmdNuevoCamion_Clicked(object? sender, EventArgs e)
    {
        if (companiaSeleccionada == null && int.TryParse(IdEntry.Text, out int id))
        {
            companiaSeleccionada = companiasDb.LeerPorId(id);
        }

        if (companiaSeleccionada == null)
        {
            await DisplayAlertAsync("Información", "Primero seleccione o cree una compañía", "OK");
            return;
        }

        await Navigation.PushAsync(new MainPage(companiaSeleccionada, null));
    }
}
