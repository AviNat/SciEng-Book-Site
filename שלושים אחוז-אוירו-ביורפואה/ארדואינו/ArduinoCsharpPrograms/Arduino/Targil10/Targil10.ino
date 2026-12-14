int Answer;
void setup() { 
   pinMode(A0,INPUT); 
   pinMode(A1,INPUT);
   Serial.begin(9600);
 } 
void loop(){ 
  if (Serial.available())  {
    Answer=-1;
    Serial.println(0); 
    delay(100);
    do {
      Answer=Serial.read(); 
      delay(100);
    }
    while (Answer!='A');
    Serial.println(analogRead(A0)); 
    delay(100);
    Serial.println(1);
    delay(100);
    do {
     Answer=Serial.read(); 
     delay(100);
   }
   while (Answer!='B');
   Serial.println(analogRead(A1)); 
   delay(100);
  }
}
