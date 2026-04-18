using System;
using System.IO.Pipelines;

//Program to find hypotonuse of a triangle

Console.WriteLine("Enter one side of a trianglge");
double a = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter another side of a trianglge");
double b = Convert.ToDouble(Console.ReadLine());

double Hypotonuse = Math.Sqrt(a*a + b*b);
Console.WriteLine($"The hypotonuse of the triangle is {Hypotonuse}");



