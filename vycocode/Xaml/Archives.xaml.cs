using PedidoUpdate.Propiedades;
using PedidoUpdate.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml;


namespace PedidoUpdate.xamls
{
    /// <summary>
    /// Lógica de interacción para Archives.xaml
    /// </summary>
    public partial class Archives : Window
    {
        


        public Archives()
        {
            InitializeComponent();

            clsMouseDown.EnableDrag(this);
            MostrarArchivos();
            picLogo.Source = AppSettings.Logo;
            if (AppSettings.Licencia == "Sin licencia :C" || AppSettings.Licencia == "Sin licencia...")
            {
                
            }
        }
        public void MostrarArchivos()
        {
            wpArchivos.Children.Clear();


            if (AppSettings.carpetasTxt.Count >0)
            {
                Border borderArchivo = new Border
                {
                    CornerRadius = new CornerRadius(0, 15, 15, 15),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#253147")),
                    Margin = new Thickness(0, 0, 0, 10),
                    Effect = new System.Windows.Media.Effects.DropShadowEffect
                    {
                        Color = Colors.Black,
                        BlurRadius = 10,
                        ShadowDepth = 4,
                        Opacity = 0.3
                    }

                };
                Grid gridArchivo = new Grid
                {

                    Width = 1014,
                    Height = 76,
                    Margin = new Thickness(0, 0, 0, 10)
                };
                borderArchivo.Child = gridArchivo;

                TextBlock icon = new TextBlock
                {
                    Text = "  📂",
                    Foreground = Brushes.White,
                    FontSize = 50,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(-4, 5, 0, 0)
                };
                gridArchivo.Children.Add(icon);





                Label lblNombre = new Label
                {
                    Content = $"Archivo subidos por carpetas: {AppSettings.carpetasTxt.Count}",
                    Foreground = Brushes.White,
                    FontSize = 14,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(95, 6, 0, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };
                gridArchivo.Children.Add(lblNombre);

                Border borderButton = new Border
                {
                    CornerRadius = new CornerRadius(10, 10, 10, 0),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D03C49")),
                    Margin = new Thickness(862, 21, 25, 18),
                    Effect = new System.Windows.Media.Effects.DropShadowEffect
                    {
                        Color = Colors.Black,
                        BlurRadius = 5,
                        ShadowDepth = 3,
                        Opacity = 0.4
                    }
                };

                Button btnEliminar = new Button
                {
                    Content = "🚫 Eliminar",
                    Foreground = Brushes.White,
                    FontSize = 16,
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Cursor = Cursors.Hand,
                    Focusable = false,
                    OverridesDefaultStyle = true
                };

                var contentPresenter = new FrameworkElementFactory(typeof(ContentPresenter));
                contentPresenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
                contentPresenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
                contentPresenter.SetValue(ContentPresenter.MarginProperty, new Thickness(0));

                btnEliminar.Template = new ControlTemplate(typeof(Button))
                {
                    VisualTree = contentPresenter
                };

                btnEliminar.MouseEnter += (s, e) =>
                {
                    borderButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B5323F"));
                };

                btnEliminar.MouseLeave += (s, e) =>
                {
                    borderButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D03C49"));
                };

                btnEliminar.Click += (s, e) =>
                {
                    AppSettings.carpetasTxt.Clear();
                    MostrarArchivos();
                };

                borderButton.Child = btnEliminar;
                gridArchivo.Children.Add(borderButton);

                wpArchivos.Children.Add(borderArchivo);
            }

            if (AppSettings.archivosTxt.Count > 0)
            {
                foreach (var ruta in AppSettings.archivosTxt)
                {
                    Border borderArchivo = new Border
                    {
                        CornerRadius = new CornerRadius(0,15,15,15),
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2F343F")),
                        Margin = new Thickness(0, 0, 0, 10),
                        Effect = new System.Windows.Media.Effects.DropShadowEffect
                        {
                            Color = Colors.Black,
                            BlurRadius = 10,
                            ShadowDepth = 4,
                            Opacity = 0.3
                        }

                    };
                    Grid gridArchivo = new Grid
                    {
                        
                        Width = 1014,
                        Height = 76,
                        Margin = new Thickness(0, 0, 0, 10)
                    };
                    borderArchivo.Child = gridArchivo;

                    TextBlock icon = new TextBlock
                    {
                        Text = "  📄", 
                        Foreground = Brushes.White,
                        FontSize = 50,
                        HorizontalAlignment = HorizontalAlignment.Left,
                        VerticalAlignment = VerticalAlignment.Top,
                        Margin = new Thickness(-4, 5, 0, 0)
                    };
                    gridArchivo.Children.Add(icon);





                    Label lblNombre = new Label
                    {
                        Content = System.IO.Path.GetFileName(ruta),
                        Foreground = Brushes.White,
                        FontSize = 14,
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(95, 6, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    gridArchivo.Children.Add(lblNombre);

                    Label lblRuta = new Label
                    {
                        Content = ruta,
                        Foreground = Brushes.White,
                        FontSize = 10,
                        Margin = new Thickness(240, 6, 0, 0),
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    gridArchivo.Children.Add(lblRuta);



                    Border borderButton = new Border
                    {
                        CornerRadius = new CornerRadius(10, 10, 10, 0),
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D03C49")),
                        Margin = new Thickness(862, 21, 25, 18),
                        Effect = new System.Windows.Media.Effects.DropShadowEffect
                        {
                            Color = Colors.Black,
                            BlurRadius = 5,
                            ShadowDepth = 3,
                            Opacity = 0.4
                        }
                    };

                    Button btnEliminar = new Button
                    {
                        Content = "🚫 Eliminar",
                        Foreground = Brushes.White,
                        FontSize = 16,
                        Background = Brushes.Transparent,
                        BorderThickness = new Thickness(0),
                        Cursor = Cursors.Hand,
                        Focusable = false,
                        OverridesDefaultStyle = true
                    };

                    var contentPresenter = new FrameworkElementFactory(typeof(ContentPresenter));
                    contentPresenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
                    contentPresenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
                    contentPresenter.SetValue(ContentPresenter.MarginProperty, new Thickness(0));

                    btnEliminar.Template = new ControlTemplate(typeof(Button))
                    {
                        VisualTree = contentPresenter
                    };

                    btnEliminar.MouseEnter += (s, e) =>
                    {
                        borderButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B5323F"));
                    };

                    btnEliminar.MouseLeave += (s, e) =>
                    {
                        borderButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D03C49"));
                    };

                    btnEliminar.Click += (s, e) =>
                    {
                        string rutaNormalizada = System.IO.Path.GetFullPath(ruta).ToLower();
                        int index = AppSettings.archivosTxt.FindIndex(x =>
                            System.IO.Path.GetFullPath(x).ToLower() == rutaNormalizada);

                        if (index >= 0)
                        {
                            AppSettings.archivosTxt.RemoveAt(index);
                            MostrarArchivos();
                        }
                        else
                        {
                            MessageBox.Show($"Archivo '{ruta}' no se encontró en la lista.");
                        }

                    };

                    borderButton.Child = btnEliminar;
                    gridArchivo.Children.Add(borderButton);

                    wpArchivos.Children.Add(borderArchivo);

                }
            }
        }

        

        //===================================== option buttons
        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Main;
            this.Close();
        }

        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Proceso;
            this.Close();
        }

        private void btnResponse_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Respuestas;
            this.Close();
        }

        private void btnFiles_Click(object sender, RoutedEventArgs e) { }

        private void btnSettings_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Setting;
            this.Close();
        }

        private void btnExit_Click_1(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Exit;
            this.Close();
        }

        private void btnCorreosFiltrar_Click(object sender, RoutedEventArgs e)
        {
            if (AppSettings.archivosTxt.Count > 0 || AppSettings.carpetasTxt.Count > 0)
            {
                if (AppSettings.AccionesArealizarNum > 0)
                {
                    Dialog.ResulDialog = To.Proceso;
                    this.Close();
                    return;
                }
                else
                {
                    Warnning wr = new Warnning("Debes elegir al menos 1 proceso para iniciar el proceso de lectura de .txt", "OK", 2);
                    wr.ShowDialog();
                    Dialog.ResulDialog = To.Main;
                    this.Close();
                }
            }
            else
            {
                Warnning wr = new Warnning("Para iniciar un proceso debes elegir al menos 1 archivo .txt", "Subir archivo", 2);
                wr.ShowDialog();
                WriteFiles.FileUp();
                MostrarArchivos();
            }
        }

        private void btnUpArchives_Click(object sender, RoutedEventArgs e)
        {
            WriteFiles.ArchiveUp();
            MostrarArchivos();
        }

        private void btnUpFIles_Click(object sender, RoutedEventArgs e)
        {
            WriteFiles.FileUp();
            MostrarArchivos();
        }
    }
}
