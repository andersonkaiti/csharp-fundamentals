Stopwatch.Main();

class Stopwatch
{
  public static void Main()
  {
    Start();
  }

  public static void Start()
  {
    short time = 10;
    short currentTime = 0;

    while (currentTime != time)
    {
      Console.Clear();
      currentTime++;
      Console.WriteLine(currentTime);
      Thread.Sleep(1000);
    }
  }
}
