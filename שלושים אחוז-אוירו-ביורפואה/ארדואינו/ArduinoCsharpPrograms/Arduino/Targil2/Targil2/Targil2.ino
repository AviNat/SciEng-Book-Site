int pin13;
int pin12;
int pin11;
int x=0;

void setup() { // function that runs once
  pinMode(13, OUTPUT); // Red led
  pinMode(12, OUTPUT);//Yellow Led
  pinMode(11, OUTPUT);// GreenLed
}
  void loop() { // function that runs infinitely
 digitalWrite(11, HIGH);
 delay(200);
 digitalWrite(11, LOW);
 delay(200);
 digitalWrite(11, HIGH);
 delay(200);
 digitalWrite(11, LOW);
 delay(200);
 digitalWrite(11, HIGH);
 delay(200);
 digitalWrite(11, LOW);
 delay(200);
//--------------------
digitalWrite(12, HIGH);
 delay(200);
 digitalWrite(12, LOW);
 delay(200);
 digitalWrite(12, HIGH);
 delay(200);
 digitalWrite(12, LOW);
 delay(200);
 digitalWrite(12, HIGH);
 delay(200);
 digitalWrite(12, LOW);
 delay(200);
 //--------------------
 digitalWrite(13, HIGH);
 delay(200);
 digitalWrite(13, LOW);
 delay(200);
 digitalWrite(13, HIGH);
 delay(200);
 digitalWrite(13, LOW);
 delay(200);
 digitalWrite(13, HIGH);
 delay(200);
 digitalWrite(13, LOW);
// ----------------------
 digitalWrite(12, LOW);
 digitalWrite(11, LOW);
 delay(200);
}
