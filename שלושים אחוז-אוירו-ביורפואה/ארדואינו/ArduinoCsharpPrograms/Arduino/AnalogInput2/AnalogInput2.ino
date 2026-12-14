int Ain1;
void setup() {
    pinMode(11, OUTPUT);// set led pin to output
    pinMode(A1, INPUT); // set analog pin A0 to input
 
 }
 
void loop() {  // take the value from A0 and map it from 0-1023 to 0-255
    Ain1= analogRead(A1);
    if (Ain1==0)digitalWrite(11,HIGH);
    if (Ain1==1023)Blinking();
 }
 void Blinking()
 {
  digitalWrite(11,HIGH);
  delay(500);
  digitalWrite(11,LOW);
  delay(500);
 }
