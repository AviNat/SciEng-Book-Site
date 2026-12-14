int pin13;
int pin12;
int pin11;
int Led;

void setup() { // function that runs once
  pinMode(13, OUTPUT); // Red led
  pinMode(12, OUTPUT);//Yellow Led
  pinMode(11, OUTPUT);// GreenLed
}
  void loop() { // function that runs infinitely
   Led=11;
   Blinking();
   Led=12;
   Blinking();
   Led=13;
   Blinking();
  }
void Blinking()
  {
   digitalWrite(Led, HIGH);
   delay(200);
   digitalWrite(Led, LOW);
   delay(200);
   digitalWrite(Led, HIGH);
   delay(200);
   digitalWrite(Led, LOW);
   delay(200);
   digitalWrite(Led, HIGH);
   delay(200);
   digitalWrite(Led, LOW);
  }
