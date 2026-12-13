using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Catalogo.Componentes;
using MySql.Data.MySqlClient;

namespace Catalogo
{
    public partial class Home : Window
    {
        private readonly Carrito carrito = new();
        private readonly List<TarjetaJuego> tarjetas = new();
        private int seleccionado = -1;
        private CarritoWindow? ventanaCarrito;
        private ReconocimientoVoz? voz;

        private static readonly Brush ColorOk = new SolidColorBrush(Color.FromRgb(0xA4, 0xD0, 0x07));
        private static readonly Brush ColorAviso = new SolidColorBrush(Color.FromRgb(0xF3, 0x9C, 0x12));
        private static readonly Brush ColorNormal = new SolidColorBrush(Color.FromRgb(0xC7, 0xD5, 0xE0));

        public Home()
        {
            InitializeComponent();
            carrito.PropertyChanged += Carrito_PropertyChanged;
        }

        public Home(string nombreUsuario) : this()
        {
            if (!string.IsNullOrEmpty(nombreUsuario))
                lblUsuarioPerfil.Text = nombreUsuario;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CargarJuegos();
            IniciarVoz();
        }

        // ======================= CATÁLOGO =======================

        /// <summary>Lee la tabla Juegos y crea una TarjetaJuego por cada juego.</summary>
        private void CargarJuegos()
        {
            panelJuegos.Children.Clear();
            tarjetas.Clear();
            seleccionado = -1;

            List<Juego> juegos;
            try
            {
                juegos = DatabaseHelper.ObtenerJuegos();
            }
            catch (MySqlException)
            {
                MessageBox.Show("No se ha podido cargar el catálogo desde la base de datos.\n" +
                                "Compruebe que el servicio de MySQL está iniciado.",
                                "Error de conexión", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            foreach (var juego in juegos)
            {
                var tarjeta = new TarjetaJuego
                {
                    JuegoId = juego.Id,
                    Titulo = juego.Titulo,
                    Plataforma = juego.Plataforma,
                    Precio = juego.Precio,
                    Caratula = CargarCaratula(juego.Caratula)
                };
                tarjeta.AgregadoAlCarrito += Tarjeta_AgregadoAlCarrito;
                tarjeta.VerDetalle += Tarjeta_VerDetalle;
                tarjetas.Add(tarjeta);
                panelJuegos.Children.Add(tarjeta);
            }

            if (tarjetas.Count > 0) Seleccionar(0);
        }

        private static ImageSource? CargarCaratula(string? fichero)
        {
            if (string.IsNullOrWhiteSpace(fichero)) return null;
            string ruta = Path.Combine(AppContext.BaseDirectory, "Caratulas", fichero);
            if (!File.Exists(ruta)) return null;   // la tarjeta muestra su icono por defecto

            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(ruta);
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }

        private void Seleccionar(int indice)
        {
            if (tarjetas.Count == 0) return;
            indice = (indice % tarjetas.Count + tarjetas.Count) % tarjetas.Count;
            if (seleccionado >= 0 && seleccionado < tarjetas.Count) tarjetas[seleccionado].Seleccionada = false;
            seleccionado = indice;
            tarjetas[seleccionado].Seleccionada = true;
            tarjetas[seleccionado].BringIntoView();
        }

        private TarjetaJuego? TarjetaSeleccionada =>
            seleccionado >= 0 && seleccionado < tarjetas.Count ? tarjetas[seleccionado] : null;

        // ======================= CARRITO =======================

        // El catálogo se suscribe al evento propio del componente
        private void Tarjeta_AgregadoAlCarrito(object? sender, CarritoEventArgs e)
        {
            carrito.Agregar(new LineaCarrito
            {
                JuegoId = e.JuegoId,
                Titulo = e.Titulo,
                Plataforma = e.Plataforma,
                Precio = e.Precio
            });
            if (sender is TarjetaJuego t) Seleccionar(tarjetas.IndexOf(t));
        }

        private void Tarjeta_VerDetalle(object? sender, CarritoEventArgs e)
        {
            MessageBox.Show($"{e.Titulo}\nPlataforma: {e.Plataforma}\nPrecio: {e.Precio:N2} €",
                            "Detalle del juego", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Carrito_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            lblContador.Text = carrito.Cantidad.ToString();
            lblTotal.Text = carrito.Total.ToString("N2") + " €";
        }

        private void BtnCarrito_Click(object sender, RoutedEventArgs e) => AbrirCarrito();

        private void AbrirCarrito()
        {
            if (ventanaCarrito == null)
            {
                ventanaCarrito = new CarritoWindow(carrito) { Owner = this };
                ventanaCarrito.Closed += (_, _) => ventanaCarrito = null;
                ventanaCarrito.Show();
            }
            else
            {
                ventanaCarrito.Activate();
            }
        }

        private void BtnRecargar_Click(object sender, RoutedEventArgs e) => CargarJuegos();

        // ======================= INTERFAZ NATURAL: VOZ =======================

        private void IniciarVoz()
        {
            try
            {
                // --voz-wav=fichero.wav  -> usa un fichero de audio en lugar del micrófono (pruebas)
                string? wav = Environment.GetCommandLineArgs()
                    .FirstOrDefault(a => a.StartsWith("--voz-wav="))?.Substring("--voz-wav=".Length);

                voz = new ReconocimientoVoz(wav);
                voz.OrdenReconocida += t => Dispatcher.Invoke(() => EjecutarOrden(t));
                voz.InteraccionNoReconocida += t => Dispatcher.Invoke(NoReconocida);
                voz.Estado += t => Dispatcher.Invoke(() =>
                {
                    if (voz?.ModoFichero == true) return;   // fin del fichero de prueba: no es un fallo
                    MostrarVoz(t, ColorNormal);
                    iconoMicro.Foreground = Brushes.Gray;
                    btnMicro.Content = "Activar voz";
                });
                voz.Iniciar();
                MostrarVoz("Escuchando... Diga «ayuda» para oír las órdenes disponibles.", ColorNormal);
                iconoMicro.Foreground = ColorOk;
            }
            catch (Exception ex)
            {
                voz = null;
                MostrarVoz("Reconocimiento de voz no disponible: " + ex.Message, ColorAviso);
                btnMicro.IsEnabled = false;
            }
        }

        private void BtnMicro_Click(object sender, RoutedEventArgs e)
        {
            if (voz == null) return;
            if (voz.Activo)
            {
                voz.Detener();
                btnMicro.Content = "Activar voz";
                iconoMicro.Foreground = Brushes.Gray;
                MostrarVoz("Reconocimiento de voz desactivado.", ColorNormal);
            }
            else
            {
                voz.Iniciar();
                btnMicro.Content = "Desactivar voz";
                iconoMicro.Foreground = ColorOk;
                MostrarVoz("Escuchando...", ColorNormal);
            }
        }

        /// <summary>Acción del catálogo asociada a cada orden de voz.</summary>
        private void EjecutarOrden(string orden)
        {
            string respuesta;
            switch (orden)
            {
                case "siguiente juego":
                    Seleccionar(seleccionado + 1);
                    respuesta = TarjetaSeleccionada?.Titulo ?? "No hay juegos";
                    break;

                case "juego anterior":
                    Seleccionar(seleccionado - 1);
                    respuesta = TarjetaSeleccionada?.Titulo ?? "No hay juegos";
                    break;

                case "añadir al carrito":
                    if (TarjetaSeleccionada is { } t)
                    {
                        t.AgregarAlCarrito();   // lanza el evento AgregadoAlCarrito del componente
                        respuesta = $"{t.Titulo} añadido al carrito. Total {carrito.Total:N2} euros";
                    }
                    else respuesta = "No hay ningún juego seleccionado";
                    break;

                case "ver carrito":
                    AbrirCarrito();
                    respuesta = $"Tiene {carrito.Cantidad} juegos en el carrito";
                    break;

                case "cerrar carrito":
                    ventanaCarrito?.Close();
                    respuesta = "Carrito cerrado";
                    break;

                case "vaciar carrito":
                    carrito.Vaciar();
                    respuesta = "Carrito vaciado";
                    break;

                case "ayuda":
                    respuesta = "Puede decir: " + string.Join(", ", ReconocimientoVoz.Ordenes);
                    break;

                default:
                    NoReconocida();
                    return;
            }

            MostrarVoz($"Orden reconocida: «{orden}» → {respuesta}", ColorOk);
            voz?.Hablar(respuesta);
        }

        private void NoReconocida()
        {
            MostrarVoz("Interacción no reconocida", ColorAviso);
            voz?.Hablar("Interacción no reconocida");
        }

        private void MostrarVoz(string texto, Brush color)
        {
            lblVoz.Text = texto;
            lblVoz.Foreground = color;
        }

        // ======================= SESIÓN =======================

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            Login ventanaLogin = new Login();
            ventanaLogin.Show();
            this.Close();
        }

        private void Window_Closed(object? sender, EventArgs e)
        {
            ventanaCarrito?.Close();
            voz?.Dispose();
            voz = null;
        }
    }
}
