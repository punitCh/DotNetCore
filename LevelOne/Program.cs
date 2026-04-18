//Program.cs
using System;

//Variables and Types
string hackerName ="MintRoot";
int skillLevel = 1;
bool isUsingLinux = true;

//String Interpolation(The $ symbol lets us inject variables)
Console.WriteLine($"Welcome{hackerName}. Initializing .NET core protocols...");
Console.WriteLine($"Current Skill Level: {skillLevel}");

//Simple Comtrol Flow
if(isUsingLinux)
{
    Console.WriteLine("System Check: using Linux");

}
else
{
    Console.WriteLine("Standard enviroment detected");

}
//methids
void LevelUp()
{
    skillLevel++;
    Console.WriteLine($"\nSuccess! {hackerName} leveled up to a level {skillLevel}!");

}

//Calling the method

LevelUp();

