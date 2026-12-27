Calculator.Menu();

class Calculator
{
  public static double LerNumero(string message)
  {
    while (true)
    {
      Console.Write(message);

      if (double.TryParse(Console.ReadLine(), out double value))
      {
        return value;
      }

      Console.WriteLine("Entrada inválida. Digite um número.");
    }
  }

  public static void Menu()
  {
    Console.Clear();

    Console.WriteLine("O que deseja fazer?");
    Console.WriteLine("1 - Soma");
    Console.WriteLine("2 - Subtração");
    Console.WriteLine("3 - Divisão");
    Console.WriteLine("4 - Multiplicação");
    Console.WriteLine("5 - Sair");

    Console.WriteLine("-----------------");
    Console.WriteLine("Selecione uma opção: ");
    short response = short.TryParse(Console.ReadLine(), out short answer) ? answer : (short)0;

    switch (response)
    {
      case 1: Soma(); break;
      case 2: Subtracao(); break;
      case 3: Divisao(); break;
      case 4: Multiplicacao(); break;
      case 5: Environment.Exit(0); break;
      default: Menu(); break;
    }
  }

  public static void Soma()
  {
    Console.Clear();

    double valueOne = LerNumero("Primeiro valor: ");

    double valueTwo = LerNumero("Segundo valor: ");

    Console.WriteLine($"\nO resultado da soma é {valueOne + valueTwo}");

    Console.ReadKey();
    Menu();
  }

  public static void Subtracao()
  {
    Console.Clear();

    double valueOne = LerNumero("Primeiro valor: ");

    double valueTwo = LerNumero("Segundo valor: ");

    Console.WriteLine($"\nO resultado da substração é {valueOne + valueTwo}");

    Console.ReadKey();
    Menu();
  }

  public static void Divisao()
  {
    Console.Clear();

    double valueOne = LerNumero("Primeiro valor: ");

    double valueTwo = LerNumero("Segundo valor: ");

    Console.WriteLine($"\nO resultado da divisão é {valueOne / valueTwo}");

    Console.ReadKey();
    Menu();
  }

  public static void Multiplicacao()
  {
    Console.Clear();

    double valueOne = LerNumero("Primeiro valor: ");

    double valueTwo = LerNumero("Segundo valor: ");

    Console.WriteLine($"\nO resultado da multiplicação é {valueOne * valueTwo}");

    Console.ReadKey();
    Menu();
  }
}
