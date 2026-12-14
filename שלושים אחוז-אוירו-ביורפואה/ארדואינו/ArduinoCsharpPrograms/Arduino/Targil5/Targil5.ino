void setup() {
  pinMode(11, OUTPUT);
}

void loop() {
  analogWrite(11, 10);
  delay(1000);
  analogWrite(11, 40);
  delay(1000);
  analogWrite(11, 70);
  delay(1000);
  analogWrite(11, 100);
  delay(1000);
  analogWrite(11, 150);
  delay(1000);
  analogWrite(11, 250);
  delay(1000);
}
