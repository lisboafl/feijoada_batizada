

int idade, anoAtual, anoNascimento;

Console.WriteLine("Digite o ano atual:");
anoAtual = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite o ano de nascimento:");
anoNascimento = Convert.ToInt32(Console.ReadLine());

idade = anoAtual - anoNascimento;

if (idade >= 18)
{
    Console.WriteLine("A pessoa é maior de idade. Pode tirar carteira de motorista.");
}
else
{
    Console.WriteLine("A pessoa não é maior de idade. esperar mais " + (18 - idade) + " anos para tirar carteira de motorista.");
}