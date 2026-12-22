using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace WpfApp9;

public sealed class Fase
{
    public double Tiempo { get; }
    public double Temperatura { get; }

    public Fase(double temperatura, double tiempo)
    {
        if (!double.IsFinite(tiempo) || tiempo < 20 || tiempo > 10000)
            throw new ArgumentException("La duración debe estar entre 20 y 10000.");
        if (!double.IsFinite(temperatura) || temperatura < 0 || temperatura > 1500)
            throw new ArgumentException("La temperatura debe estar entre 0 y 1500 °C.");
        Tiempo = tiempo;
        Temperatura = temperatura;
    }

    public override string ToString() =>
        FormattableString.Invariant($"{Temperatura:R},{Tiempo:R}");
}

public sealed class Tratamiento
{
    private readonly List<Fase> fases = new();
    public string Nombre { get; }
    public IReadOnlyList<Fase> Fases => fases.AsReadOnly();
    public int NFases => fases.Count;
    public double Duracion => fases.Sum(f => f.Tiempo);
    public double TemperaturaMin => fases.Min(f => f.Temperatura);
    public double TemperaturaMax => fases.Max(f => f.Temperatura);

    private Tratamiento(string nombre) => Nombre = nombre.Trim();

    // La coma separa campos. El punto decimal hace portable la cadena entre equipos.
    public static Tratamiento FromString(string nombre, string texto)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("Escribe un nombre para el tratamiento.");
        var resultado = new Tratamiento(nombre);
        foreach (string fase in texto.Split('+'))
        {
            string[] datos = fase.Split(',');
            if (datos.Length != 2 ||
                !double.TryParse(datos[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double temperatura) ||
                !double.TryParse(datos[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double tiempo))
                throw new FormatException($"Fase {resultado.NFases + 1} incorrecta. Ejemplo válido: 250.5,120");
            resultado.fases.Add(new Fase(temperatura, tiempo));
        }
        return resultado;
    }

    public override string ToString() => string.Join("+", fases);

    public (double Min, double Max) Escala(double inicial)
    {
        if (!double.IsFinite(inicial) || inicial < 0 || inicial > 1500)
            throw new ArgumentException("La temperatura inicial debe estar entre 0 y 1500 °C.");
        double min = Math.Min(inicial, TemperaturaMin);
        double max = Math.Max(inicial, TemperaturaMax);
        return max == min ? (min - 1, max + 1) : (min, max);
    }
}
