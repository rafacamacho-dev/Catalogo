using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Catalogo
{
    /// <summary>Ventana del carrito: lista de juegos, total, quitar un juego y vaciar.</summary>
    public partial class CarritoWindow : Window
    {
        private readonly Carrito carrito;

        public CarritoWindow(Carrito carrito)
        {
            InitializeComponent();
            this.carrito = carrito;
            DataContext = carrito;
            carrito.PropertyChanged += Carrito_PropertyChanged;
            Closed += (_, _) => carrito.PropertyChanged -= Carrito_PropertyChanged;
            Actualizar();
        }

        private void Carrito_PropertyChanged(object? sender, PropertyChangedEventArgs e) => Actualizar();

        private void Actualizar()
        {
            runCantidad.Text = carrito.Cantidad.ToString();
            lblTotalCarrito.Text = carrito.Total.ToString("N2") + " €";
            lblVacio.Visibility = carrito.Cantidad == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnQuitar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: LineaCarrito linea })
                carrito.Quitar(linea);
        }

        private void BtnVaciar_Click(object sender, RoutedEventArgs e) => carrito.Vaciar();

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();
    }
}
