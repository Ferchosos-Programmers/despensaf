using despensaf.Model;
using despensaf.ViewModel;

namespace despensaf.Views;

public partial class ProductoEditarView : ContentPage
{
    public ProductoEditarView(Producto producto, ProductosViewModel parentVM)
    {
        InitializeComponent();
        BindingContext = new ProductoEditarViewModel(producto, parentVM);
    }
}
