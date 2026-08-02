using CaixaEletronicoSQLite.Data;
using CaixaEletronicoSQLite.Services;

Database database = new Database();
database.CriarBanco();

Console.WriteLine("Banco Inicializado!");

ContaService service = new ContaService();

int opcao;

do
{
    Console.Clear();

    Console.WriteLine("==================================================");
    Console.WriteLine("                 CAIXA ELETRÔNICO");
    Console.WriteLine("==================================================");
    Console.WriteLine();
    Console.WriteLine("  [1] - Criar Conta");
    Console.WriteLine("  [2] - Depositar");
    Console.WriteLine("  [3] - Sacar");
    Console.WriteLine("  [4] - Consultar Saldo");
    Console.WriteLine("  [5] - Extrato");
    Console.WriteLine("  [6] - Transferir");
    Console.WriteLine();
    Console.WriteLine("  [0] - Sair");
    Console.WriteLine();
    Console.WriteLine("==================================================");

    Console.Write("Escolha uma opção: ");

    while (!int.TryParse(Console.ReadLine(), out opcao))
    {
        Console.Write("Opção inválida. Digite novamente: ");
    }

    switch (opcao)
    {
        case 1:
            service.CriarConta();
            break;

        case 2:
            service.Depositar();
            break;

        case 3:
            service.Sacar();
            break;

        case 4:
            service.ConsultarSaldo();
            break;

        case 5:
            service.Extrato();
            break;

        case 6:
            service.Transferir();
            break;

        case 0:
            Console.WriteLine("Encerrando o sistema...");
            break;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("Pressione qualquer tecla para continuar...");
    Console.ReadKey();

}
while (opcao != 0);

