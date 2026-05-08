using PedidoUpdate.Propiedades;
using PedidoUpdate.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PedidoUpdate.xamls
{

    public partial class Anuncios : Window
    {

        public Anuncios(bool type)
        {
            InitializeComponent();
            MostrarLicencia();
            
        }

        private void MostrarLicencia()
        {
            lblTitleNotify.Content = "📣 Mi Licencia";
            DateTime dateTimeUtc = DateTimeOffset.FromUnixTimeSeconds(AppSettings.Time).UtcDateTime;

            TimeSpan remaining = dateTimeUtc - DateTime.Now;

            var border = new Border
            {
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(5, 5, 5, 5),
                Margin = new Thickness(0, 0, 0, 10),
                Background = new LinearGradientBrush(
                            (Color)ColorConverter.ConvertFromString("#D3D4CC"),
                            (Color)ColorConverter.ConvertFromString("#5A5E64"),
                            new Point(0, 0),
                            new Point(1, 1)
                        ),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            border.Loaded += (s, e) =>
            {
                border.Width = wrpNotify.ActualWidth;
            };

            if (remaining.TotalHours <= 1 && remaining.TotalSeconds > 0)
            {

                TextBlock lb = new TextBlock()
                {
                    Text = $"⚠️ Su licencia vence en menos de una hora, adquiera una nueva",
                    Foreground = Brushes.White,
                    Background = Brushes.Transparent,
                    TextWrapping = TextWrapping.Wrap,
                    TextTrimming = TextTrimming.None,
                    FontSize = 14,
                    Margin = new Thickness(0, 0, 0, 10),
                    VerticalAlignment = VerticalAlignment.Center
                };
                border.Child = lb;
                wrpNotify.Children.Add(border);

            }
            else if (remaining.TotalSeconds <= 0)
            {
                TextBlock lb = new TextBlock()
                {
                    Text = $"Su licencia ya venció 🚫, adquira una nueva en la págian oficial de @vycocode",
                    Foreground = Brushes.White,
                    Background = Brushes.Transparent,
                    TextWrapping = TextWrapping.Wrap,
                    TextTrimming = TextTrimming.None,
                    FontSize = 14,
                    Margin = new Thickness(0, 0, 0, 10),
                    VerticalAlignment = VerticalAlignment.Center
                };
                border.Child = lb;
                wrpNotify.Children.Add(border);
            }
            else
            {
                

                TextBlock lb = new TextBlock()
                {
                    Text = $"✅ Aun dispone de tiempo para que su licencia finalice. Por el momento disfrute de la herramienta. att: @vycocode",
                    Foreground = Brushes.White,
                    Background = Brushes.Transparent,
                    TextWrapping = TextWrapping.Wrap,
                    TextTrimming = TextTrimming.None,
                    FontSize = 14,
                    Margin = new Thickness(0, 0, 0, 10),
                    VerticalAlignment = VerticalAlignment.Center
                };
                border.Child = lb;
                wrpNotify.Children.Add(border);
            }


           
        }
        public Anuncios()
        {
            InitializeComponent();
            MostrarNotificaciones();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MostrarNotificaciones()
        {
            string temp = "";

            if (AppSettings.Notificaciones.Count > 0)
            {
                foreach (var nota in AppSettings.Notificaciones)
                {
                    if (nota == temp)
                        return;

                    temp = nota;

                    var border = new Border
                    {
                        CornerRadius = new CornerRadius(8),
                        Padding = new Thickness(5,5, 5, 5),
                        Margin = new Thickness(0, 0, 0, 10),
                        Background = new LinearGradientBrush(
                            (Color)ColorConverter.ConvertFromString("#D3D4CC"),
                            (Color)ColorConverter.ConvertFromString("#5A5E64"),
                            new Point(0, 0),
                            new Point(1, 1)
                        ),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Stretch
                    };

                    border.Loaded += (s, e) =>
                    {
                        border.Width = wrpNotify.ActualWidth;
                    };

                    TextBlock lb = new TextBlock()
                    {
                        Text = nota,
                        Foreground = Brushes.White,
                        Background = Brushes.Transparent,
                        TextWrapping = TextWrapping.Wrap,
                        TextTrimming = TextTrimming.None,
                        FontSize = 14,
                        Padding = new Thickness(0),
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    border.Child = lb;
                    wrpNotify.Children.Add(border);
                }
            }
        }

    }
}
