using System.Collections.ObjectModel;
using System.Windows.Input;
using despensaf.Model;

namespace despensaf.ViewModel
{
    public class ProductoEditarViewModel
    {
        public Producto Producto { get; set; }
        private readonly ProductosViewModel _parentVM;

        // CATEGORÍAS PARA EL PICKER
        public ObservableCollection<string> Categorias { get; set; }
            = new ObservableCollection<string>
            {
                "Alimentos",
                "Limpieza",
                "Higiene"
            };

        public ICommand GuardarCommand { get; }

        public ProductoEditarViewModel(Producto producto, ProductosViewModel parentVM)
        {
            Producto = producto;
            _parentVM = parentVM;

            GuardarCommand = new Command(Guardar);
        }

        private async void Guardar()
        {
            _parentVM.ActualizarProducto(Producto);

            await Application.Current.MainPage.DisplayAlert(
                "Actualizado",
                "Producto actualizado correctamente",
                "OK"
            );

            await Application.Current.MainPage.Navigation.PopAsync();
        }
    }
}
