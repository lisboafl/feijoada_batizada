int nota1, nota2, nota3, nota4;
double media;

Console.WriteLine("Digite a primeira nota:");
nota1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite a segunda nota:");
nota2 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite a terceira nota:");
nota3 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite a quarta nota:");
nota4 = Convert.ToInt32(Console.ReadLine());

media = (nota1 + nota2 + nota3 + nota4) / 4.0;

Console.WriteLine("A média das notas é: " + media);