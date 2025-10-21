/* Você deverá criar um programa chamado Calculadora, dentro do arquivo Program.cs, que siga as seguintes instruções:

Exibir um menu com as opções:   

   1 - Soma
   2 - Subtração
   3 - Multiplicação
   4 - Divisão
   0 - Sair

- O usuário escolhe a operação digitando o número correspondente.
- O sistema solicita dois números.
- A operação escolhida é executada por uma função que: Recebe os dois números como parâmetros.
- Retorna o resultado da operação.- O resultado é exibido no console.
- Após mostrar o resultado, o menu deve ser exibido novamente até o usuário escolher sair (opção 0).
 */

int escolha;
double n1, n2;


do
{
    Console.Clear();
    Console.WriteLine("===== CALCULADORA =====");
    Console.WriteLine("1 - Soma");
    Console.WriteLine("2 - Subtrair");
    Console.WriteLine("3 - Multiblicar");
    Console.WriteLine("4 - Dividir");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção:");
    escolha = int.Parse(Console.ReadLine());
    Console.WriteLine("-------------------------------------------------");


    if (escolha != 0)
    {
        Console.WriteLine("-------------------------------------------------");
        Console.WriteLine("Escolha o primeiro número");
        n1 = double.Parse(Console.ReadLine());
        Console.WriteLine("-------------------------------------------------");
        Console.WriteLine("Escolha o segundo número");
        n2 = double.Parse(Console.ReadLine());

        switch (escolha)
        {
            case 0:
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("Ok. Obrigado por utilizar nossa calculadora.");
                break;
            case 1:
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("Você escolheu somar os numeros");
                Thread.Sleep(1000);
                Console.WriteLine($"O resultado é {som()}");
                break;
            case 2:
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("Você escolheu subtrair os numeros");
                Thread.Sleep(1000);
                Console.WriteLine($"O resultado é {sub()}");
                break;
            case 3:
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("Você escolheu Multiplicação os numeros");
                Thread.Sleep(1000);
                Console.WriteLine($"O resultado é { mult()}");
                break;
            case 4:
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("Você escolheu Divisão os numeros");
                Thread.Sleep(1000);
                Console.WriteLine($"O resultado é {div()}");
                break;
            default:
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("Conta não encontrada. Tente outro número.");
                break;
        }

        //Thread.Sleep(4000);

        //                      OU
        Console.WriteLine("-------------------------------------------------");
        Console.WriteLine("Presone qalquer tecla + <Enter> para continuar...");
        Console.ReadLine(); // Força uma parada, para o usuario ter que escrever para continuar

    }
    else
    {
        Console.WriteLine("-------------------------------------------------");
        Console.WriteLine("Ok. Obrigado por utilizar nossa calculadora.");
    }

} while (escolha != 0);



double som()
{
    return n1 + n2;
}
double sub()
{
    return n1 - n2;
}
double mult()
{
    return n1 * n2;
}
double div()
{
    return n1 / n2;
}