#include <LiquidCrystal.h>

#define PIN_ROW_1 7
#define PIN_ROW_2 6
#define PIN_ROW_3 5
#define PIN_ROW_4 4
#define PIN_COL_1 3
#define PIN_COL_2 2
#define PIN_COL_3 1
#define PIN_COL_4 0
LiquidCrystal lcd(8,9,13,12,11,10);

// Función para leer el valor del teclado
char scanKeyboard(void) {
  static int rowPin[4] = { PIN_ROW_1, PIN_ROW_2, PIN_ROW_3, PIN_ROW_4 };
  static int colPin[4] = { PIN_COL_1, PIN_COL_2, PIN_COL_3, PIN_COL_4 };
  static char lookup[4][4] = {
    { '1', '2', '3', 'A' },
    { '4', '5', '6', 'B' },
    { '7', '8', '9', 'C' },
    { '*', '0', '#', 'D' }
  };
  int row, col;
  int result = '\0';
  for (col = 0; col < 4 && result == '\0'; ++col) {
    digitalWrite(colPin[col], LOW);
    int a = colPin[col];
    for (row = 3; row >= 0; --row) {
    int b = rowPin[row];
      if (digitalRead(rowPin[row]) == LOW) {
        result = lookup[row][col];
        break;
      }
    }
    digitalWrite(colPin[col], HIGH);
  }
  return result;
}

void setup() {
  // Pines del keypad
  pinMode(PIN_ROW_1, INPUT_PULLUP);
  pinMode(PIN_ROW_2, INPUT_PULLUP);
  pinMode(PIN_ROW_3, INPUT_PULLUP);
  pinMode(PIN_ROW_4, INPUT_PULLUP);
  pinMode(PIN_COL_1, OUTPUT);
  digitalWrite(PIN_COL_1, HIGH);
  pinMode(PIN_COL_2, OUTPUT);
  digitalWrite(PIN_COL_2, HIGH);
  pinMode(PIN_COL_3, OUTPUT);
  digitalWrite(PIN_COL_3, HIGH);
  pinMode(PIN_COL_4, OUTPUT);
  digitalWrite(PIN_COL_4, HIGH);
  lcd.begin(16,2); 
}
void loop() {
  char key = scanKeyboard();
  if (key != '\0'){
    lcd.setCursor(0,0);
    lcd.print("HOla");
    }
  delay(100);
}
