int Sensor=0;
int AnalogA0;
int AnalogA1;
void setup() { 
   pinMode(A0,INPUT); 
   pinMode(A1,INPUT);
   Serial.begin(9600);
 } 
void loop(){ 
  //if (Serial.available())  {
    if (Sensor==0){
      AnalogA0=analogRead(A0)*10;//Adding Zero to the analog value
      Sensor=1;
      Serial.println(AnalogA0); 
     }
    else {
      AnalogA1=analogRead(A1)*10+1;//Adding One to the analog value
      Sensor=0;
      Serial.println(AnalogA1); 
     }
    delay(10);
 // }
}
