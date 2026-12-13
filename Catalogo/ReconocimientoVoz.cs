using System.Globalization;
using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace Catalogo
{
    /// <summary>
    /// Interfaz natural por voz (UD2): reconoce órdenes en español con System.Speech
    /// y responde con voz sintetizada.
    /// </summary>
    public sealed class ReconocimientoVoz : IDisposable
    {
        public static readonly string[] Ordenes =
        {
            "siguiente juego", "juego anterior", "añadir al carrito",
            "ver carrito", "cerrar carrito", "vaciar carrito", "ayuda"
        };

        private const float ConfianzaMinima = 0.60f;

        private readonly SpeechRecognitionEngine motor;
        private readonly SpeechSynthesizer voz = new();
        private DateTime ignorarHasta = DateTime.MinValue;

        /// <summary>Orden reconocida (texto de la orden).</summary>
        public event Action<string>? OrdenReconocida;
        /// <summary>Se ha oído algo que no es ninguna orden.</summary>
        public event Action<string>? InteraccionNoReconocida;
        /// <summary>El micrófono / fichero de audio ha terminado o ha fallado.</summary>
        public event Action<string>? Estado;

        public bool Activo { get; private set; }

        /// <summary>true si la entrada es un fichero .wav (pruebas) en lugar del micrófono.</summary>
        public bool ModoFichero { get; }

        /// <param name="ficheroWav">Opcional: fichero .wav como entrada en lugar del micrófono (pruebas).</param>
        public ReconocimientoVoz(string? ficheroWav = null)
        {
            var cultura = new CultureInfo("es-ES");
            motor = new SpeechRecognitionEngine(cultura);

            var ordenes = new Choices(Ordenes);
            motor.LoadGrammar(new Grammar(new GrammarBuilder(ordenes) { Culture = cultura }) { Name = "ordenes" });

            ModoFichero = ficheroWav != null;
            if (ficheroWav != null) motor.SetInputToWaveFile(ficheroWav);
            else motor.SetInputToDefaultAudioDevice();

            motor.SpeechRecognized += Motor_SpeechRecognized;
            motor.SpeechRecognitionRejected += Motor_SpeechRecognitionRejected;
            motor.RecognizeCompleted += (_, e) =>
            {
                Activo = false;
                Estado?.Invoke(e.Error != null ? "Error de audio: " + e.Error.Message : "Reconocimiento de voz detenido");
            };

            var helena = voz.GetInstalledVoices(cultura).FirstOrDefault();
            if (helena?.VoiceInfo.Name is string nombreVoz) voz.SelectVoice(nombreVoz);
            voz.SetOutputToDefaultAudioDevice();
        }

        public void Iniciar()
        {
            if (Activo) return;
            motor.RecognizeAsync(RecognizeMode.Multiple);
            Activo = true;
        }

        public void Detener()
        {
            if (!Activo) return;
            motor.RecognizeAsyncCancel();
            Activo = false;
        }

        /// <summary>Respuesta hablada. Mientras habla se ignora lo que oye el micrófono.</summary>
        public void Hablar(string texto)
        {
            voz.SpeakAsyncCancelAll();
            ignorarHasta = DateTime.Now.AddMilliseconds(400 + texto.Length * 70);
            voz.SpeakAsync(texto);
        }

        private bool Ignorando => DateTime.Now < ignorarHasta;

        private void Motor_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            if (Ignorando) return;
            if (e.Result.Confidence < ConfianzaMinima)
            {
                InteraccionNoReconocida?.Invoke(e.Result.Text);
                return;
            }
            OrdenReconocida?.Invoke(e.Result.Text);
        }

        private void Motor_SpeechRecognitionRejected(object? sender, SpeechRecognitionRejectedEventArgs e)
        {
            if (Ignorando) return;
            // Ruidos muy cortos no cuentan como interacción
            if (e.Result.Audio != null && e.Result.Audio.Duration < TimeSpan.FromMilliseconds(500)) return;
            InteraccionNoReconocida?.Invoke(e.Result.Text);
        }

        public void Dispose()
        {
            try { motor.RecognizeAsyncCancel(); } catch { }
            motor.Dispose();
            voz.Dispose();
        }
    }
}
