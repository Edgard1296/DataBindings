using DataBindings.Coleccion.Models;
using System.Collections.ObjectModel;


namespace DataBindings.Coleccion.Views;

public partial class MainPage : ContentPage
{
	private ObservableCollection<OrigenDelPaquete> _origenes;

	public ObservableCollection<OrigenDelPaquete>
	public MainPage()
	{
		InitializeComponent();
		_origenes = new ObservableCollection<OrigenDelPaquete>();
		CargarDatos();
		BindingContext = this;
		//OrigenesListView.ItemsSource = _origenes;
	}

	private void CargarDatos()
	{
		_origenes.Add(new OrigenDelPaquete()
		{
			Nombre = "nuget.org",
			Origen = "https://api.nuget.org/v3/index.json",
			EstaHabilitado = true,
		});
		_origenes.Add(new OrigenDelPaquete
		{
			Nombre = "Microsoft Visual Studio Offline Packages",
			Origen = "C:??\\Program Files (x86)\\Microsoft SDKs\\NuGetPackages\\",
			EstaHabilitado = true,
		});

	}
    private void OnAddButtonClicked(object sender, EventArgs e)
	{
		var origen = new OrigenDelPaquete
        
        {
            Nombre = "Nombre del Origen del paquete",
            Origen = "URL o ruta del origen del paquete",
            EstaHabilitado = false,
        };
		_origenes.Add(origen);
		//OrigenesListView.ItemsSource = null;
		//OrigenesListView.ItemsSource = _origenes;
		//OrigenesListView.SelectedItem = origen;
		//ActualizaCamposDeEntrada();

    }

	//private void ActualizaCamposDeEntrada()
	//{
	//	var origen = OrigenesListView.SelectedItem as OrigenDelPaquete;
	//	if (origen != null)
	//	{ 
	//	NombreEntry.Text = origen.Nombre;
	//	OrigenEntry.Text = origen.Origen;
 //       }
	//	else
	//	{
 //           NombreEntry.Text = string.Empty;
 //           OrigenEntry.Text = string.Empty;
 //       }

 //   }
    private void OnRemoveButtonClicked(object sender, EventArgs e)
    {
        OrigenDelPaquete seleccionado = (OrigenDelPaquete) OriginesListView.SelectedItem;
        if (seleccionado != null)
        {
			var indice = _origenes.IndexOf(seleccionado);
            OrigenDelPaquete? nuevoSeleccionado;
            if (indice < _origenes.Count - 1)
            {
                nuevoSeleccionado = _origenes[indice + 1];

            }
            else
            {
				if (_origenes.Count > 1)
				{
                    nuevoSeleccionado = _origenes[_origenes.Count - 2];
                }
				else
				{
					nuevoSeleccionado = null;
				}

            }
            _origenes.Remove(seleccionado);
            //OriginesListView.ItemsSource = null;
            //OriginesListView.ItemsSource = _origenes;
            //OriginesListView.SelectedItem = nuevoSeleccionado;
			//ActualizaCamposDeEntrada();
        }
    }
		
		

    private void OrigenesListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
		ActualizaCamposDeEntrada();
    }

	private void OnActualizarButtonClicked(object sender, EventArgs e)
	{
		OrigenDelPaquete? seleccionado = OrigenesListView.SelectedItem as OrigenDelPaquete;
		if (seleccionado != null)
		{
			seleccionado.Nombre = NombreEntry.Text;
			seleccionado.Origen = OrigenEntry.Text;
			OrigenesListView.ItemsSource = null;
			OrigenesListView.ItemsSource = _origenes;
		}
    }

    private void OrigenesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {

    }
}