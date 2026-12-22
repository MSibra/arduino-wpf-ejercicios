// Ejemplo de ADC de 10 bits. Configura los parámetros según el sensor y la placa.
const float referenciaV = 5.0f;
const float niveles = 1024.0f;
const float voltiosACero = 0.5f;
const float voltiosPorGrado = 0.01f;

void setup() {
  Serial.begin(9600);
}

void loop() {
  const int lectura = analogRead(A0);
  const float voltios = lectura * referenciaV / niveles;
  const float temperatura = (voltios - voltiosACero) / voltiosPorGrado;
  Serial.print("ADC=");
  Serial.print(lectura);
  Serial.print("  Temperatura estimada (C)=");
  Serial.println(temperatura);
  delay(2000);
}
