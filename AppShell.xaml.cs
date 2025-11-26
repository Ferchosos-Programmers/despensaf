using despensaf.ViewModel;

namespace despensaf
{
    public partial class AppShell : Shell
    {

        private ProductosViewModel _vm = new ProductosViewModel();
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("ProductosView", typeof(Views.ProductosView));
            Routing.RegisterRoute("ProductosListaView", typeof(Views.ProductosListaView));
        }

        protected override void OnNavigated(ShellNavigatedEventArgs args)
        {
            base.OnNavigated(args);
            Shell.Current.BindingContext = _vm;
        }
    }
}
