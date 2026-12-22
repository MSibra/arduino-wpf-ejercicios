class Contador {
  private:
    unsigned long N = 0;
  public:
    void SetContador(unsigned long n) { N = n; }
    void Incrementar() { ++N; }
    unsigned long GetCont() const { return N; }
};

Contador C1, C2;

void setup() {
  C1.SetContador(10);
  C2.SetContador(100);
  Serial.begin(9600);
}

void loop() {
  C1.Incrementar();
  for (int i = 0; i < 3; ++i) C2.Incrementar();
  Serial.print("C1 = ");
  Serial.println(C1.GetCont());
  Serial.print("C2 = ");
  Serial.println(C2.GetCont());
  delay(1000);
}
