using despensaf.Model;

namespace despensaf.Views
{
    public partial class ProductoDetallesView : ContentPage
    {
        public ProductoDetallesView(Producto producto)
        {
            InitializeComponent();
            BindingContext = producto; // ← Se asigna el producto al Binding
        }

        private async void Cerrar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();  // Cierra el modal SIN IR A OTRA PÁGINA
        }
    }
}
