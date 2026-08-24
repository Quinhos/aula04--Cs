// 1 - Classificar nota
Console.Write("Digite a nota: ");
int nota = int.Parse(Console.ReadLine());

if (nota >= 7)
{
    Console.WriteLine("Aprovado");
}
else if (nota >= 5)
{
    Console.WriteLine("Recuperação");
}
else
{
    Console.WriteLine("Reprovado");
}


// 2 - Dia da semana usando switch
Console.Write("\nDigite um número de 1 a 7: ");
int dia = int.Parse(Console.ReadLine());

switch (dia)
{
    case 1:
        Console.WriteLine("Domingo");
        break;
    case 2:
        Console.WriteLine("Segunda-feira");
        break;
    case 3:
        Console.WriteLine("Terça-feira");
        break;
    case 4:
        Console.WriteLine("Quarta-feira");
        break;
    case 5:
        Console.WriteLine("Quinta-feira");
        break;
    case 6:
        Console.WriteLine("Sexta-feira");
        break;
    case 7:
        Console.WriteLine("Sábado");
        break;
    default:
        Console.WriteLine("Número inválido");
        break;
}


// 3 - Switch Expression (HTTP)
Console.Write("\nDigite o código HTTP: ");
int codigo = int.Parse(Console.ReadLine());

string mensagem = codigo switch
{
    200 => "OK",
    201 => "Criado",
    400 => "Requisição inválida",
    401 => "Não autorizado",
    404 => "Não encontrado",
    500 => "Erro interno do servidor",
    _ => "Código desconhecido"
};

Console.WriteLine(mensagem);


// 4 - Maior número usando operador ternário
Console.Write("\nPrimeiro número: ");
int n1 = int.Parse(Console.ReadLine());

Console.Write("Segundo número: ");
int n2 = int.Parse(Console.ReadLine());

Console.Write("Terceiro número: ");
int n3 = int.Parse(Console.ReadLine());

int maior = (n1 > n2)
    ? (n1 > n3 ? n1 : n3)
    : (n2 > n3 ? n2 : n3);

Console.WriteLine("Maior número: " + maior);


// 5 - IMC usando if/else
Console.Write("\nDigite o peso (kg): ");
double peso = double.Parse(Console.ReadLine());

Console.Write("Digite a altura (m): ");
double altura = double.Parse(Console.ReadLine());

double imc = peso / (altura * altura);

Console.WriteLine("IMC: " + imc.ToString("F2"));

if (imc < 18.5)
{
    Console.WriteLine("Abaixo do peso");
}
else if (imc < 25)
{
    Console.WriteLine("Peso normal");
}
else if (imc < 30)
{
    Console.WriteLine("Sobrepeso");
}
else if (imc < 35)
{
    Console.WriteLine("Obesidade Grau I");
}
else if (imc < 40)
{
    Console.WriteLine("Obesidade Grau II");
}
else
{
    Console.WriteLine("Obesidade Grau III");
}
