
Console.WriteLine("Simulador de Aprovação de Crédito");

Console.Write("Informe o valor do empréstimo que deseja solicitar: ");
double valor = Convert.ToDouble(Console.ReadLine());

Console.Write("Informe a quantidade de parcelas desejada: ");
int parcelas = int.Parse(Console.ReadLine()!);

Console.Write("Informe sua renda mensal: ");
double renda = Convert.ToDouble(Console.ReadLine());

double autorizacao = 0.3 * renda;

Console.WriteLine($"Para conseguir a aprovação, suas parcelas não podem ultrapassar 30% da renda mensal.\nLimite máximo permitido: R$ {autorizacao:N2}");

Thread.Sleep(1000);

if (parcelas <= autorizacao)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Parabéns! Sua solicitação de empréstimo foi aprovada!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Infelizmente, sua solicitação foi recusada. O valor das parcelas excede o limite permitido.");
}

Console.ResetColor();
Console.WriteLine("Agradecemos por utilizar nosso simulador de crédito!");
