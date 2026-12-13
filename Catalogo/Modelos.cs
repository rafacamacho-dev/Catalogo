using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Catalogo
{
    /// <summary>Juego tal como se lee de la tabla Juegos.</summary>
    public class Juego
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = "";
        public string Plataforma { get; set; } = "";
        public decimal Precio { get; set; }
        public string? Caratula { get; set; }
    }

    /// <summary>Línea del carrito (un juego añadido).</summary>
    public class LineaCarrito
    {
        public int JuegoId { get; init; }
        public string Titulo { get; init; } = "";
        public string Plataforma { get; init; } = "";
        public decimal Precio { get; init; }
    }

    /// <summary>Carrito de la compra: lista de juegos, contador y total.</summary>
    public class Carrito : INotifyPropertyChanged
    {
        public ObservableCollection<LineaCarrito> Lineas { get; } = new();

        public Carrito()
        {
            Lineas.CollectionChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(Cantidad));
                OnPropertyChanged(nameof(Total));
            };
        }

        public int Cantidad => Lineas.Count;
        public decimal Total => Lineas.Sum(l => l.Precio);

        public void Agregar(LineaCarrito linea) => Lineas.Add(linea);
        public void Quitar(LineaCarrito linea) => Lineas.Remove(linea);
        public void Vaciar() => Lineas.Clear();

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? p = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
    }
}
