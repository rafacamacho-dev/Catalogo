using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace Catalogo
{
    public partial class App : Application
    {
        static App()
        {
            // Precios y formatos en español (14,99 €) en código y en los bindings de XAML
            var es = new CultureInfo("es-ES");
            CultureInfo.DefaultThreadCurrentCulture = es;
            CultureInfo.DefaultThreadCurrentUICulture = es;
            Thread.CurrentThread.CurrentCulture = es;
            Thread.CurrentThread.CurrentUICulture = es;
            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(es.IetfLanguageTag)));
        }
    }
}
