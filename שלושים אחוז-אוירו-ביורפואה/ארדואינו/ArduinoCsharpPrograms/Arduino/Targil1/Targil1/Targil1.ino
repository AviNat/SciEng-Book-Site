int pin13=13;
void setup() { // function that runs once
  pinMode(pin13, OUTPUT); // set pin 13 (led) to output
}
  void loop() { // function that runs infinitely
  digitalWrite(pin13, HIGH); // turn pin 13 on
  delay(1000); // wait 2 seconds
  digitalWrite(pin13, LOW); // turn pin 13 off
  delay(1000); // wait 2 seconds
}
