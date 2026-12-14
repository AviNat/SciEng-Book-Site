int pin13;
int pin12;
int pin11;
int x=0;
int num=1;

void setup() { // function that runs once
  pinMode(13, OUTPUT); // set pin 13 (led) to output
  pinMode(12, OUTPUT);
  pinMode(11, OUTPUT);
}
  void loop() { // function that runs infinitely
  pin11=num%2;
  num=num/2;
  pin12=num%2;
  num=num/2;
  pin13=num%2;
  if(pin11==1)digitalWrite(11, HIGH); // turn pin 11 on
    else digitalWrite(11, LOW);
  if(pin12==1)digitalWrite(12, HIGH); // turn pin 12 on
    else digitalWrite(12, LOW);
  if(pin13==1)digitalWrite(13, HIGH); // turn pin 13 on
    else digitalWrite(13, LOW);
  delay(500);
  x++;
  num=x;
  if (num>7)
  {
    digitalWrite(11, LOW);
    digitalWrite(12, LOW);
    digitalWrite(13, LOW);
    delay(2000); // wait 1 seconds
  }
}
