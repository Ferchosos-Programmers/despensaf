using despensaf.ViewModel;

namespace despensaf.Views
{
    public partial class ProductosListaView : ContentPage
    {
        public ProductosListaView(ProductosViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;  // usar el MISMO ViewModel
        }
    }
}
