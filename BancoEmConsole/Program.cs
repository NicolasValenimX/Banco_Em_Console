bool continuar = true;
int saldo = 0;

while (continuar)
{
    Console.WriteLine("Seja Bem-Vindo ao Banco Console");

    Console.WriteLine("\nEscolha uma opção: \n");
    Console.WriteLine("1. Ver Saldo");
    Console.WriteLine("2. Depositar");
    Console.WriteLine("3. Sacar");
    Console.WriteLine("4. Sair");
    int opcao = Convert.ToInt32(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.WriteLine($"Seu saldo é: {saldo}");
            break;
        case 2:
            Console.WriteLine("Digite o valor a ser depositado: ");
            int depositar = Convert.ToInt32(Console.ReadLine());
    
            Console.WriteLine($"Deposito feito com sucesso! Seu saldo é {depositar += saldo}");
            break;
        case 3:
            Console.WriteLine("Digite o valor a ser sacado: ");
            int sacar = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Saque feito com sucesso! Seu saldo atual é: {sacar -= saldo}");
            break;
        case 4:
            Console.WriteLine("Voce deseja sair S/N");
            string sair = Console.ReadLine().ToLower();
            if (sair == "s")
            {
                Console.WriteLine("Saindo...");

                continuar = false;
            }
            else
            {
                Console.WriteLine("Continuando!");
            }
            break;    
    }

}