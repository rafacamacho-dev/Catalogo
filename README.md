# Catálogo de videojuegos (WPF .NET 10)

- **Práctica 3**: login contra MySQL (`DatabaseHelper`, consultas parametrizadas, alta de usuarios).
- **Práctica 4**: interfaz natural por voz, componente `TarjetaJuego` y carrito de la compra.

## Cómo ejecutarlo
1. Arrancar MySQL (por ejemplo desde el panel de XAMPP).
2. Ejecutar `database.sql` como root. Crea `catalogo_db` con las tablas `Usuarios` y `Juegos`, los datos de prueba y el usuario de MySQL `catalogo_app` que usa la aplicación.
   ```
   C:\xampp\mysql\bin\mysql.exe -u root -p < database.sql
   ```
3. Abrir `Catalogo.slnx` en Visual Studio y ejecutar con F5.

Usuarios de prueba: `admin / 1234`, `jugador1 / pass2024`, `profesor / dam123`.

## Práctica 4
### Interfaz natural: voz (System.Speech)
Al entrar en la Home la aplicación escucha el micrófono (reconocedor es-ES) y responde con voz:

| Orden | Acción en el catálogo |
|---|---|
| «siguiente juego» / «juego anterior» | Cambia el juego seleccionado |
| «añadir al carrito» | Añade el juego seleccionado al carrito |
| «ver carrito» / «cerrar carrito» | Abre / cierra la ventana Carrito |
| «vaciar carrito» | Vacía el carrito |
| «ayuda» | Dice las órdenes disponibles |

Cualquier otra frase muestra «Interacción no reconocida». Para pruebas se puede usar un fichero de audio en lugar del micrófono: `Catalogo.exe --voz-wav=orden.wav`.

### Componente TarjetaJuego (`Catalogo.Componentes`)
- Biblioteca de controles WPF independiente. El control aparece en la caja de herramientas de Visual Studio.
- Propiedades con valor por defecto y atributos `Category`/`Description`: `JuegoId` (0), `Titulo` («Juego sin título»), `Plataforma` («PC»), `Precio` (0), `Caratula` (null → icono por defecto), `Seleccionada` (false).
- Eventos: `AgregadoAlCarrito` y `VerDetalle`, ambos con `CarritoEventArgs`.

### Catálogo y carrito
- La Home lee la tabla `Juegos` y crea una `TarjetaJuego` por juego dentro de un `WrapPanel` (el equivalente WPF del `FlowLayoutPanel`).
- El botón «Destacados» recarga el catálogo.
- `AgregadoAlCarrito` actualiza el contador y el total. La ventana Carrito permite quitar juegos y vaciar el carrito.

## Evidencias
- `Evidencias_Practica3.pdf` y `Evidencias/`: Práctica 3.
- `Evidencias_Practica4.pdf` y `Evidencias_P4/`: Práctica 4.
