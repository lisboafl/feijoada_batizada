
int a, b, c;

Console.WriteLine("Digite o valor do lado A:");
a = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite o valor do lado B:");
b = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite o valor do lado C:");
c = Convert.ToInt32(Console.ReadLine());

if (a == b && b == c)
{
    Console.WriteLine("Os lados formam um triângulo equilátero.");
}
else if (a == b || b == c || a == c)
{
    Console.WriteLine("Os lados formam um triângulo isósceles.");
}
else
{
    Console.WriteLine("Os lados formam um triângulo escaleno.");
}
//
