int In10;
void setup() { 

    pinMode(10,INPUT); 
    Serial.begin(9600);
    
 } 

void loop() { 
  In10=digitalRead(10);
  Serial.println(In10); //  sending Digital input (0/1);
  delay(10);
  }
