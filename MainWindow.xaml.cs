using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp9;

public partial class MainWindow : Window
{
    private readonly Dictionary<string, (Tratamiento Perfil, double Inicial)> guardados = new();
    private Tratamiento? actual;
    private double inicial;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => Procesar(true, false);
    }

    private void Validar(object sender, RoutedEventArgs e) => Procesar(false, false);
    private void Calcular(object sender, RoutedEventArgs e) => Procesar(true, false);
    private void Guardar(object sender, RoutedEventArgs e) => Procesar(true, true);
    private void Ajustar(object sender, SizeChangedEventArgs e) => Dibujar();

    private void Procesar(bool dibujar, bool guardar)
    {
        try
        {
            var perfil = Tratamiento.FromString(cmbnombre.Text, txtfases.Text);
            string texto = txttempinicial.Text.Trim().Replace(',', '.');
            if (texto.Length == 0) texto = "25";
            if (!double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out double t))
                throw new FormatException("Revisa la temperatura inicial.");
            perfil.Escala(t);
            if (guardar)
            {
                if (guardados.ContainsKey(perfil.Nombre) &&
                    MessageBox.Show(this, "¿Sustituir el perfil guardado?", "Guardar",
                                    MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
                bool nuevo = !guardados.ContainsKey(perfil.Nombre);
                guardados[perfil.Nombre] = (perfil, t);
                if (nuevo) cmbnombre.Items.Add(perfil.Nombre);
            }
            if (dibujar)
            {
                actual = perfil;
                inicial = t;
                Dibujar();
            }
            mensaje.Foreground = Brushes.Teal;
            mensaje.Text = guardar ? "Guardado hasta cerrar la aplicación." :
                dibujar ? "Perfil actualizado." : "Datos válidos. Pulsa Calcular para actualizar la gráfica.";
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            actual = null;
            canvas.Children.Clear();
            resumen.Text = "";
            mensaje.Foreground = Brushes.Firebrick;
            mensaje.Text = ex.Message;
        }
    }

    private void cmbnombre_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (cmbnombre.SelectedItem is not string nombre || !guardados.TryGetValue(nombre, out var item))
            return;
        actual = item.Perfil;
        inicial = item.Inicial;
        txtfases.Text = actual.ToString();
        txttempinicial.Text = inicial.ToString(CultureInfo.InvariantCulture);
        Dibujar();
        mensaje.Foreground = Brushes.Teal;
        mensaje.Text = "Perfil recuperado de la sesión.";
    }

    private void Dibujar()
    {
        if (actual == null || canvas.ActualWidth < 120 || canvas.ActualHeight < 90) return;
        var perfil = actual;
        var (min, max) = perfil.Escala(inicial);
        canvas.Children.Clear();
        double w = canvas.ActualWidth - 86, h = canvas.ActualHeight - 48;
        double duracion = perfil.Duracion;
        Point Pos(double tiempo, double temp) =>
            new Point(72 + tiempo / duracion * w, 12 + (max - temp) / (max - min) * h);
        void Etiqueta(string texto, double x, double y)
        {
            var bloque = new TextBlock { Text = texto, Foreground = Brushes.White, FontSize = 12 };
            Canvas.SetLeft(bloque, x);
            Canvas.SetTop(bloque, y);
            canvas.Children.Add(bloque);
        }
        for (int i = 0; i <= 4; i++)
        {
            double temp = min + (max - min) * i / 4;
            double y = Pos(0, temp).Y;
            canvas.Children.Add(new Line { X1 = 72, X2 = 72 + w, Y1 = y, Y2 = y, Stroke = Brushes.DarkSlateGray });
            Etiqueta($"{temp:G5} °C", 0, y - 8);
            Etiqueta($"{duracion * i / 4:G5}", 65 + w * i / 4 - (i == 4 ? 25 : 0), h + 22);
        }
        var curva = new Polyline { Stroke = Brushes.Turquoise, StrokeThickness = 3 };
        curva.Points.Add(Pos(0, inicial));
        double t = 0;
        foreach (var fase in perfil.Fases)
        {
            t += fase.Tiempo;
            curva.Points.Add(Pos(t, fase.Temperatura));
        }
        canvas.Children.Add(curva);
        resumen.Text = $"{perfil.Nombre}   ·   {perfil.NFases} fases   ·   Tiempo total {duracion:G6}" +
            $"   ·   Temperaturas finales {perfil.TemperaturaMin:G6} a {perfil.TemperaturaMax:G6} °C";
    }
}
