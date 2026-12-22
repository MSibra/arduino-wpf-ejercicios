# Arduino y WPF · Ejercicios de instrumentación y control

**Man SIbra** · C++ · C# · XAML · .NET 8

Three Arduino sketches and a WPF desktop application for designing temperature profiles. The projects run independently. Desktop checks use simulated inputs.

## Tratamientos térmicos

La [aplicación WPF](wpf/WpfApp9/) permite definir fases, comprobar sus límites, guardar perfiles durante la sesión y dibujar la evolución de la temperatura en función del tiempo acumulado. La gráfica representa una consigna teórica. La aplicación y los ejercicios de Arduino funcionan por separado.

![Ejemplo de calentamiento, mantenimiento y enfriamiento](docs/perfil.svg)

### Ejemplo de uso

En Windows, abre [WpfApp9.csproj](wpf/WpfApp9/WpfApp9.csproj) en Visual Studio con desarrollo de escritorio .NET y SDK 8. También puedes ejecutar desde la raíz del repositorio lo siguiente.

```powershell
dotnet run --project wpf/WpfApp9/WpfApp9.csproj
```

1. Usa el nombre **Ejemplo** y una temperatura inicial de **25 °C**.
2. En **Fases** introduce `250,120+250,60+80,90`. Cada par indica temperatura final y duración. El signo `+` separa las fases. Usa punto para decimales, por ejemplo `80.5,90`.
3. Pulsa **Calcular y dibujar**. El perfil alcanza 250 °C en el instante 120, mantiene esa temperatura hasta 180 y baja a 80 °C en 270.
4. Pulsa **Guardar en sesión**. Para recuperar un perfil guardado, selecciónalo en la lista. Los datos se descartan al cerrar.

[El modelo](wpf/WpfApp9/Tratamiento.cs) acepta temperaturas de 0 a 1500 °C y duraciones de 20 a 10000 por fase. El ejercicio permite elegir la unidad de tiempo siempre que se mantenga la misma para todas las fases. [La ventana](wpf/WpfApp9/MainWindow.xaml.cs) incluye la temperatura inicial en la escala y contempla perfiles constantes.

## Arduino

Abre cada archivo en su propia carpeta con Arduino IDE. Antes de cargarlo revisa la asignación de pines y la referencia analógica de tu placa. Los dos ejercicios con monitor serie usan 9600 baudios.

| Sketch | Qué observar |
|---|---|
| [Teclado 4×4 y LCD](arduino/keypad_lcd/keypad_lcd.ino) | Las filas 7–4 usan `INPUT_PULLUP`. Las columnas 3–0 se activan una a una y el LCD 16×2 muestra la tecla. Usa la biblioteca LiquidCrystal. Los pines 0 y 1 pueden coincidir con RX/TX. |
| [Lectura de A0](arduino/sensor_temperatura/sensor_temperatura.ino) | Muestra la lectura del ADC y una estimación cada dos segundos. El ejemplo supone 10 bits, referencia de 5 V, 0,5 V a 0 °C y pendiente de 10 mV/°C. Ajusta estos parámetros al sensor real. |
| [Clase Contador](arduino/clase_contador/clase_contador.ino) | Dos objetos parten de 10 y 100. Tras cinco ciclos sus valores son 15 y 115. |

### Apuntes de referencia

Los archivos de [puerto serie](arduino/serial/ejemplos_serial.txt), [control de flujo](arduino/control/ejemplos_control.txt) y [funciones y primos](arduino/primos/ejemplos_primos.txt) conservan varios programas consecutivos. Contienen borradores con errores, incluidos el ejercicio de Fibonacci y la secuencia de LED. Se mantienen como material de lectura.

## Pruebas desde la raíz del repositorio

Con G++ y C++17 se pueden simular el teclado, los contadores, la pantalla y la entrada analógica sin conectar una placa.

```bash
g++ -std=c++17 -Itests/arduino tests/arduino/prueba.cpp -o prueba
./prueba
```

Para ejecutar la [prueba del modelo térmico](tests/modelo/Program.cs) con SDK .NET 8, sin abrir la ventana, usa el siguiente comando.

```bash
dotnet run --project tests/modelo/Modelo.csproj
```

La prueba de escritorio de Arduino se ejecutó con G++. Quedan por verificar el modelo con .NET, la aplicación WPF en Windows y los sketches en una placa física.

## Procedencia

La carpeta [referencias](referencias/) conserva los textos de partida convertidos a UTF-8. [MEJORAS.txt](wpf/WpfApp9/MEJORAS.txt) contiene variantes históricas de los manejadores, excluidas de la compilación.

El historial separa la organización del material académico de la revisión posterior con ayuda de IA. La revisión añadió el arranque de WPF, corrigió el guardado y la escala, actualizó los sketches y añadió pruebas. Los parámetros de conversión de A0 son ilustrativos. La imagen del perfil representa el ejemplo numérico.

[Licencia MIT](LICENSE)
