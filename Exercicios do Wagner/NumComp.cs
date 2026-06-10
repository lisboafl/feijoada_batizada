int num1, num2;

Console.WriteLine("Digite o primeiro número:");
num1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite o segundo número:");
num2 = Convert.ToInt32(Console.ReadLine());

if (num1 > num2)
{
    Console.WriteLine("O primeiro número é maior.");
}
else if (num2 > num1)
{
    Console.WriteLine("O segundo número é maior.");
}
else
{
    Console.WriteLine("Os números são iguais.");
}