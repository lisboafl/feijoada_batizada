int num1, num2;
Console.WriteLine("Digite o primeiro número:");
num1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite o segundo número:");
num2 = Convert.ToInt32(Console.ReadLine());

if (num1 % 2 == 0 && num2 % 2 == 0)
{
    Console.WriteLine("Ambos os números são pares.");
}
else if (num1 % 2 != 0 && num2 % 2 != 0)
{
    Console.WriteLine("Ambos os números são ímpares.");
}
else
{
    Console.WriteLine("Um número é par e o outro é ímpar.");
}