using System.Runtime.InteropServices;

[DllImport("MathLibrary.dll", CallingConvention = CallingConvention.Cdecl)]
static extern double Add(double a, double b);

[DllImport("MathLibrary.dll", CallingConvention = CallingConvention.Cdecl)]
static extern double Subtract(double a, double b);

[DllImport("MathLibrary.dll", CallingConvention = CallingConvention.Cdecl)]
static extern double Multiply(double a, double b);

[DllImport("MathLibrary.dll", CallingConvention = CallingConvention.Cdecl)]
static extern double Divide(double a, double b);

Console.WriteLine("DLL Add");
double sum = Add(5, 3);
Console.WriteLine($"5 + 3 = {sum}");

Console.WriteLine("DLL substruct");
double difference = Subtract(5, 3);
Console.WriteLine($"5 - 3 = {difference}");

Console.WriteLine("DLL multiply");
double product = Multiply(5, 3);
Console.WriteLine($"5 * 3 = {product}");

Console.WriteLine("DLL divide");
double quotient = Divide(5, 3);
Console.WriteLine($"5 / 3 = {quotient}");

Console.ReadLine();