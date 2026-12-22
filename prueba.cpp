#include <cassert>
#include <cmath>
#include <iostream>
#include <sstream>
#include "LiquidCrystal.h"

constexpr int HIGH=1, LOW=0, INPUT_PULLUP=2, OUTPUT=3, A0=14;
int nivel[20], modo[20], tecla=-1, adc=0;
void delay(unsigned long) {}
void pinMode(int p,int m) { modo[p]=m; }
void digitalWrite(int p,int v) { nivel[p]=v; }
int digitalRead(int p) {
    assert(p>=4 && p<=7 && modo[p]==INPUT_PULLUP);
    if(tecla>=0 && 7-p==tecla/4 && nivel[3-tecla%4]==LOW) return LOW;
    return HIGH;
}
int analogRead(int pin) { assert(pin==A0); return adc; }
struct Puerto {
    std::ostringstream texto;
    void begin(int n) { assert(n==9600); }
    template<class T> void print(T v) { texto << v; }
    template<class T> void println(T v) { texto << v << '\n'; }
} Serial;

namespace teclado {
#include "../../arduino/keypad_lcd/keypad_lcd.ino"
}
namespace sensor {
#include "../../arduino/sensor_temperatura/sensor_temperatura.ino"
}
namespace contador {
#include "../../arduino/clase_contador/clase_contador.ino"
}

int main() {
    teclado::setup();
    assert(teclado::scanKeyboard()==0);
    for(tecla=0; tecla<16; ++tecla) {
        teclado::loop();
        char esperada="123A456B789C*0#D"[tecla];
        assert(teclado::lcd.texto==std::string("Tecla: ")+esperada);
        for(int p=0; p<4; ++p) assert(nivel[p]==HIGH);
    }
    contador::setup();
    for(unsigned long i=1;i<=5;++i) {
        contador::loop();
        assert(contador::C1.GetCont()==10+i && contador::C2.GetCont()==100+3*i);
    }
    sensor::setup();
    for(int lectura : {0, 154, 512, 1023}) {
        Serial.texto.str("");
        adc=lectura;
        sensor::loop();
        std::string mensaje=Serial.texto.str();
        assert(mensaje.find("ADC="+std::to_string(adc)+" ")==0);
        const double obtenido=std::stod(mensaje.substr(mensaje.rfind('=')+1));
        assert(std::abs(obtenido-(adc*500.0/1024-50.0))<0.001);
    }
    std::cout << "OK: reposo, 16 teclas, 5 ciclos de contadores y 4 casos ADC.\n";
}
