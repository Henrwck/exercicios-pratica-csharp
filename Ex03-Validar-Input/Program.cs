bool validNumber = false;

do
{
    int number = 0;

    Console.WriteLine("Digite um número inteiro de 5 a 10");
    string? readResult = Console.ReadLine();
    validNumber = int.TryParse(readResult, out number);

    if (validNumber == false)
    {
        Console.WriteLine("Você não digitou um número inteiro. Tente novamente.");
        continue;
    }
    else if (number < 5 || number > 10) 
    {
        Console.WriteLine($"Você digitou {number}. Precisa digitar um número de 5 a 10");
        validNumber = false;
    }
    else
    {
        Console.WriteLine($"Você digitou {number}. Está correto!");
    }

} while (validNumber == false);