Calculator.Multiplicacao();

class Calculator
{
  public static void Soma()
  {
    Console.Clear();

    Console.Write("Primeiro valor: ");
    double valueOne = double.TryParse(Console.ReadLine(), out double one) ? one : 0;

    Console.Write("Segundo valor: ");
    double valueTwo = double.TryParse(Console.ReadLine(), out double two) ? two : 0;

    Console.WriteLine($"\nO resultado da soma é {valueOne + valueTwo}");
  }

  public static void Subtracao()
  {
    Console.Clear();

    Console.Write("Primeiro valor: ");
    double valueOne = double.TryParse(Console.ReadLine(), out double one) ? one : 0;

    Console.Write("Segundo valor: ");
    double valueTwo = double.TryParse(Console.ReadLine(), out double two) ? two : 0;

    Console.WriteLine($"\nO resultado da substração é {valueOne + valueTwo}");
  }

  public static void Divisao()
  {
    Console.Clear();

    Console.Write("Primeiro valor: ");
    double valueOne = double.TryParse(Console.ReadLine(), out double one) ? one : 0;

    Console.Write("Segundo valor: ");
    double valueTwo = double.TryParse(Console.ReadLine(), out double two) ? two : 0;

    Console.WriteLine($"\nO resultado da divisão é {valueOne / valueTwo}");
  }

  public static void Multiplicacao()
  {
    Console.Clear();

    Console.Write("Primeiro valor: ");
    double valueOne = double.TryParse(Console.ReadLine(), out double one) ? one : 0;

    Console.Write("Segundo valor: ");
    double valueTwo = double.TryParse(Console.ReadLine(), out double two) ? two : 0;

    Console.WriteLine($"\nO resultado da multiplicação é {valueOne * valueTwo}");
  }
}
