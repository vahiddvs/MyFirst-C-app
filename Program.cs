int patientAge = 30 ;
string parientName = "Vahid seidi";
double bodyTemperature = 40;
bool isDischarged = false;
bool hasInsurance = true;

Console.WriteLine("Patient Name: " + parientName);
Console.WriteLine("Patient Age: " + patientAge);
Console.WriteLine("Body Temperature: " + bodyTemperature);
Console.WriteLine("Is Discharged: " + isDischarged);


if (patientAge >= 18){
    
    Console.WriteLine("Patient is an adult.");
}
else{
    Console.WriteLine("Patient needs parental consent.");
}
if (hasInsurance){
    Console.WriteLine("Patient has insurance.");
}
else{
    Console.WriteLine("Patient does not have insurance.");
}