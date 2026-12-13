using System.ComponentModel;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Catalogo.Componentes
{
    /// <summary>
    /// Componente visual reutilizable que muestra un juego del catálogo
    /// (carátula, título, plataforma y precio) con el botón «Añadir al carrito».
    /// </summary>
    [ToolboxItem(true)]
    [Description("Tarjeta de un videojuego del catálogo con botón «Añadir al carrito».")]
    [DefaultEvent(nameof(AgregadoAlCarrito))]
    [DefaultProperty(nameof(Titulo))]
    public partial class TarjetaJuego : UserControl
    {
        public TarjetaJuego()
        {
            InitializeComponent();
        }

        // ---------------- Propiedades públicas (con valor por defecto) ----------------

        public static readonly DependencyProperty JuegoIdProperty =
            DependencyProperty.Register(nameof(JuegoId), typeof(int), typeof(TarjetaJuego),
                new PropertyMetadata(0, (d, e) => AutomationProperties.SetAutomationId(d, "tarjeta_" + e.NewValue)));

        [Category("Juego"), Description("Identificador del juego en la tabla Juegos."), DefaultValue(0)]
        public int JuegoId
        {
            get => (int)GetValue(JuegoIdProperty);
            set => SetValue(JuegoIdProperty, value);
        }

        public static readonly DependencyProperty TituloProperty =
            DependencyProperty.Register(nameof(Titulo), typeof(string), typeof(TarjetaJuego),
                new PropertyMetadata("Juego sin título"));

        [Category("Juego"), Description("Título del juego."), DefaultValue("Juego sin título")]
        public string Titulo
        {
            get => (string)GetValue(TituloProperty);
            set => SetValue(TituloProperty, value);
        }

        public static readonly DependencyProperty PlataformaProperty =
            DependencyProperty.Register(nameof(Plataforma), typeof(string), typeof(TarjetaJuego),
                new PropertyMetadata("PC"));

        [Category("Juego"), Description("Plataforma del juego (PC, PS5, Switch...)."), DefaultValue("PC")]
        public string Plataforma
        {
            get => (string)GetValue(PlataformaProperty);
            set => SetValue(PlataformaProperty, value);
        }

        public static readonly DependencyProperty PrecioProperty =
            DependencyProperty.Register(nameof(Precio), typeof(decimal), typeof(TarjetaJuego),
                new PropertyMetadata(0m));

        [Category("Juego"), Description("Precio del juego en euros.")]
        public decimal Precio
        {
            get => (decimal)GetValue(PrecioProperty);
            set => SetValue(PrecioProperty, value);
        }

        public static readonly DependencyProperty CaratulaProperty =
            DependencyProperty.Register(nameof(Caratula), typeof(ImageSource), typeof(TarjetaJuego),
                new PropertyMetadata(null));

        [Category("Juego"), Description("Imagen de la carátula. Si es null se muestra un icono por defecto."), DefaultValue(null)]
        public ImageSource? Caratula
        {
            get => (ImageSource?)GetValue(CaratulaProperty);
            set => SetValue(CaratulaProperty, value);
        }

        public static readonly DependencyProperty SeleccionadaProperty =
            DependencyProperty.Register(nameof(Seleccionada), typeof(bool), typeof(TarjetaJuego),
                new PropertyMetadata(false));

        [Category("Apariencia"), Description("Resalta la tarjeta (juego seleccionado)."), DefaultValue(false)]
        public bool Seleccionada
        {
            get => (bool)GetValue(SeleccionadaProperty);
            set => SetValue(SeleccionadaProperty, value);
        }

        // ---------------- Eventos propios ----------------

        [Category("Juego"), Description("Se produce al pulsar «Añadir al carrito».")]
        public event EventHandler<CarritoEventArgs>? AgregadoAlCarrito;

        [Category("Juego"), Description("Se produce al hacer clic en la carátula.")]
        public event EventHandler<CarritoEventArgs>? VerDetalle;

        /// <summary>Lanza AgregadoAlCarrito igual que si se pulsara el botón (lo usa la interfaz de voz).</summary>
        public void AgregarAlCarrito() => OnAgregadoAlCarrito();

        protected virtual void OnAgregadoAlCarrito() =>
            AgregadoAlCarrito?.Invoke(this, CrearArgs());

        protected virtual void OnVerDetalle() =>
            VerDetalle?.Invoke(this, CrearArgs());

        private CarritoEventArgs CrearArgs() => new(JuegoId, Titulo, Plataforma, Precio);

        private void BtnAgregar_Click(object sender, RoutedEventArgs e) => OnAgregadoAlCarrito();

        private void Caratula_Click(object sender, MouseButtonEventArgs e) => OnVerDetalle();
    }
}
