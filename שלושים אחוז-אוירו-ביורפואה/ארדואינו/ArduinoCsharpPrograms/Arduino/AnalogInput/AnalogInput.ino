
void setup() { 
   pinMode(A0,INPUT); 
   pinMode(A1,INPUT);
   Serial.begin(9600);
 } 
void loop()
{ 
    Serial.println('A0'); 
    delay(100);
    Serial.println(analogRead(A0)); 
    delay(100);
    Serial.println('A1'); 
    delay(100);
    Serial.println(analogRead(A1)); 
    delay(100);
 }
