using despensaf.ViewModel;

namespace despensaf.Views
{
    public partial class ProductosView : ContentPage
    {
        public ProductosView(ProductosViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;  // usar el MISMO ViewModel

            vm.ProductoGuardado += async () =>
            {
                await DisplayAlert("Éxito", "Producto guardado correctamente.", "OK");
            };

        }
    }
}
