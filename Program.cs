using System;
using WpfApp9;

static void Verificar(bool bien, string caso)
{
    if (!bien) throw new Exception(caso);
}

var perfil = Tratamiento.FromString("Ensayo", "250,120+250,60+80,90");
Verificar(perfil.NFases == 3 && perfil.Duracion == 270, "Duración");
Verificar(perfil.TemperaturaMin == 80 && perfil.TemperaturaMax == 250, "Extremos");
Verificar(perfil.Escala(25) == (25.0, 250.0), "Temperatura inicial");
var constante = Tratamiento.FromString("Constante", "100,20");
Verificar(constante.Escala(100) == (99.0, 101.0), "Escala constante");
var limites = Tratamiento.FromString("Límites", "0,20+1500,10000+80.5,30");
Verificar(limites.ToString() == "0,20+1500,10000+80.5,30", "Ida y vuelta");
foreach (string caso in new[] {"", "5", "20,10", "0,10001", "1501,60", "-1,20",
                               "20,25,55", "NaN,30", "10,Infinity", "20,30+"})
{
    try { Tratamiento.FromString("Error", caso); }
    catch (Exception ex) when (ex is ArgumentException or FormatException) { continue; }
    throw new Exception("Se aceptó una entrada incorrecta: " + caso);
}
Console.WriteLine("OK. Perfiles, escalas, límites y errores de formato.");
