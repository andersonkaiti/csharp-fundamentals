Stopwatch.Main();

class Stopwatch
{
  public static void Main()
  {
    Menu();
  }

  public static void Menu()
  {
    Console.Clear();
    Console.WriteLine("S = Segundo => 10s = 10 segundos");
    Console.WriteLine("M = Minuto => 1m = 1 minuto");
    Console.WriteLine("0 = Sair");
    Console.WriteLine("Quanto tempo deseja contar?");

    string data = Console.ReadLine()?.ToLower() ?? string.Empty;

    if (data.Length < 1)
    {
      Menu();
    }

    char type = char.Parse(data.Substring(data.Length - 1, 1));
    bool isValid = int.TryParse(data[..^1], out int time);

    if (!isValid || type is not ('s' or 'm'))
    {
      Menu();
    }

    if (time == 0)
    {
      Environment.Exit(0);
    }

    int multiplier = type == 'm' ? 60 : 1;

    PreStart(time * multiplier);
  }

  static void PreStart(int time)
  {
    Console.Clear();
    Console.WriteLine("Ready...");
    Thread.Sleep(1000);
    Console.WriteLine("Set...");
    Thread.Sleep(1000);
    Console.WriteLine("Go...");
    Thread.Sleep(2500);

    Start(time);
  }

  public static void Start(int time = 10)
  {
    int currentTime = 0;

    while (currentTime != time)
    {
      Console.Clear();
      currentTime++;
      Console.WriteLine(currentTime);
      Thread.Sleep(1000);
    }

    Console.Clear();
    Console.WriteLine("Stopwatch finalizado!");
    Thread.Sleep(2500);
    Menu();
  }
}
