#pragma once
#include <string>

// Sustituto de la pantalla para la prueba en PC.
class LiquidCrystal {
public:
    std::string texto;
    LiquidCrystal(int, int, int, int, int, int) {}
    void begin(int, int) {}
    void setCursor(int, int) { texto.clear(); }
    void print(const char* s) { texto += s; }
    void print(char c) { texto += c; }
};
