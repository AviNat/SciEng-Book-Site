int button = 7; // create variable with name button and number 10
int led = 11; // create variable with name led and value 11
int value;
 void setup() 
{
     Serial.begin(9600); 
     pinMode(button, INPUT); // set button pin to input
     pinMode(led, OUTPUT); // set led pin to output 
} 

 void loop() 

{   value=digitalRead(button);
    Serial.println(value);
    if(value == HIGH)  // if we press the button
    {
      digitalWrite(led, HIGH); // turn on led
      delay(500);
      digitalWrite(led, LOW); //turn led off
      delay(500);  
    }
    else
    digitalWrite(led, LOW); //turn led off
}
