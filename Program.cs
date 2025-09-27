Console.WriteLine(" --- Milhas para KM ---");
Console.Write("Informe o valor em milhas: ");
// 1- Declarando a string, atriuindo e convertendo o double 
string entrada = Console.ReadLine()!;
double Milhas = Convert.ToDouble(entrada);

// 2- Declarando e convertendo diretamente o double (opção ao 1)
// double _Milhas = Convert.ToDouble(Console.ReadLine()!);

double resultado = Milhas * 1.609;

Console.WriteLine($"{Milhas} milhas em km --> {resultado}");


