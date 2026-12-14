void setup() {
  pinMode(11, OUTPUT);
}
int x;
void loop() {
  for (x=10;x<=250;x+=30)
  {
    analogWrite(11, x);
    delay(1000);
  }
}
