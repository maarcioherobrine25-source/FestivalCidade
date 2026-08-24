using FestivalCidade;

Console.WriteLine("============ Sistema de Ingresso Express - FestivalCidade ============");
Console.WriteLine();

Ingresso ingresso = new Ingresso();

Console.Write("Nome do Fã: ");
ingresso.NomeFa = Console.ReadLine();

Console.Write("Quantidade de Dias de Show: ");
ingresso.QuantidadeDias = int.Parse(Console.ReadLine());

Console.Write("Cupom de Desconto: ");
ingresso.Cupom = Console.ReadLine();

Console.Write("Pontuação do Clube de Fidelidade: ");
ingresso.PontuacaoClube = int.Parse(Console.ReadLine());

Console.WriteLine("\n------ RESUMO DA COMPRA ------");
Console.WriteLine($"Fã: {ingresso.NomeFa.ToUpper()}");
Console.WriteLine($"Valor Bruto: R$ {ingresso.CalcularValorBruto():N2}");
Console.WriteLine($"Desconto: R$ {ingresso.CalcularDesconto():N2}");
Console.WriteLine($"Valor Final: R$ {ingresso.CalcularValorFinal():N2}");
Console.WriteLine($"Acesso ao Lounge VIP: {ingresso.AcessoLoungeVip()}");