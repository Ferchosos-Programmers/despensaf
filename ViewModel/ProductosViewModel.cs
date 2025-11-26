using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using despensaf.Model;
using despensaf.Views;

namespace despensaf.ViewModel
{
    public class ProductosViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public event Action ProductoGuardado;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // --------------------------------------------------
        // CATEGORÍAS
        // --------------------------------------------------
        public ObservableCollection<string> Categorias { get; set; }
            = new ObservableCollection<string>
            {
                "Alimentos",
                "Limpieza",
                "Higiene"
            };

        // --------------------------------------------------
        // LISTA DE PRODUCTOS
        // --------------------------------------------------
        public ObservableCollection<Producto> Productos { get; set; }
            = new ObservableCollection<Producto>();


        // --------------------------------------------------
        // CAMPOS DEL FORMULARIO
        // --------------------------------------------------

        private string nombre;
        public string Nombre
        {
            get => nombre;
            set
            {
                nombre = value;
                OnPropertyChanged(nameof(Nombre));
            }
        }

        private string categoria;
        public string Categoria
        {
            get => categoria;
            set
            {
                categoria = value;
                OnPropertyChanged(nameof(Categoria));
            }
        }

        private DateTime fechaCaducidad = DateTime.Today;
        public DateTime FechaCaducidad
        {
            get => fechaCaducidad;
            set
            {
                fechaCaducidad = value;
                OnPropertyChanged(nameof(FechaCaducidad));
            }
        }



        // --------------------------------------------------
        // COMANDOS
        // --------------------------------------------------
        public ICommand GuardarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand VerDetallesCommand { get; }
        public ICommand EditarCommand { get; }


        // --------------------------------------------------
        // CONSTRUCTOR
        // --------------------------------------------------
        public ProductosViewModel()
        {
            GuardarCommand = new Command(Guardar);
            EliminarCommand = new Command<Producto>(Eliminar);
            VerDetallesCommand = new Command<Producto>(VerDetalles);
            EditarCommand = new Command<Producto>(EditarProducto);
        }


        // --------------------------------------------------
        // MÉTODO: GUARDAR PRODUCTO
        // --------------------------------------------------
        private void Guardar()
        {
            if (string.IsNullOrWhiteSpace(Nombre) || string.IsNullOrWhiteSpace(Categoria))
                return;

            Productos.Add(new Producto
            {
                Nombre = this.Nombre,
                Categoria = this.Categoria,
                FechaCaducidad = this.FechaCaducidad,
                Cantidad = 1,
                Precio = 0
            });

            // Resetear campos
            Nombre = string.Empty;
            Categoria = null;
            FechaCaducidad = DateTime.Today;

            ProductoGuardado?.Invoke();
        }



        // --------------------------------------------------
        // MÉTODO: ELIMINAR PRODUCTO
        // --------------------------------------------------
        private async void Eliminar(Producto producto)
        {
            if (producto == null) return;

            Productos.Remove(producto);

            await Application.Current.MainPage.DisplayAlert(
                "Eliminado",
                "Producto eliminado correctamente",
                "OK");
        }



        // --------------------------------------------------
        // MÉTODO: VER DETALLES
        // --------------------------------------------------
        private async void VerDetalles(Producto producto)
        {
            if (producto == null) return;

            await Application.Current.MainPage.Navigation.PushModalAsync(
                new ProductoDetallesView(producto)
            );
        }



        // --------------------------------------------------
        // MÉTODO: ABRIR VISTA DE EDICIÓN
        // --------------------------------------------------
        private async void EditarProducto(Producto producto)
        {
            if (producto == null) return;

            await Application.Current.MainPage.Navigation.PushAsync(
                new ProductoEditarView(producto, this)
            );
        }


        // --------------------------------------------------
        // MÉTODO: ACTUALIZAR PRODUCTO EDITADO
        // --------------------------------------------------
        public void ActualizarProducto(Producto producto)
        {
            // Como Producto está en ObservableCollection,
            // y usamos propiedades, el UI se refresca solo.
            OnPropertyChanged(nameof(Productos));
        }

    }
}
