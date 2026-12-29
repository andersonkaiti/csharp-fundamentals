TextEditor.Menu();

class TextEditor
{
  public static void Menu()
  {
    Console.Clear();
    Console.WriteLine("O que você deseja fazer?");
    Console.WriteLine("1 - Abrir arquivo");
    Console.WriteLine("2 - Criar novo arquivo");
    Console.WriteLine("0 - Sair");

    bool isInputValid = short.TryParse(Console.ReadLine(), out short option);

    if (!isInputValid)
    {
      Menu();
    }

    switch (option)
    {
      case 0: Environment.Exit(0); break;
      case 1: Abrir(); break;
      case 2: Editar(); break;
      default: Menu(); break;
    }
  }

  public static void Abrir()
  {
    Console.Clear();
    Console.WriteLine("Qual o caminho do arquivo?");

    var fileName = Console.ReadLine();
    var currentDirectory = Directory.GetCurrentDirectory();
    var path = Path.Combine(currentDirectory, fileName ?? "");

    using (var file = new StreamReader(path))
    {
      string text = file.ReadToEnd();
      Console.WriteLine(text);
    }

    Console.ReadKey();
    Menu();
  }

  public static void Editar()
  {
    Console.Clear();
    Console.WriteLine("Digite seu texto abaixo (ESC para sair)");
    Console.WriteLine("-----------------------");

    string text = "";

    do
    {
      text += Console.ReadLine();
      text += Environment.NewLine;
    } while (Console.ReadKey().Key != ConsoleKey.Escape);

    Salvar(text);
  }

  public static void Salvar(string text)
  {
    Console.Clear();
    Console.WriteLine("Qual o nome do arquivo?");

    var fileName = Console.ReadLine();
    var currentDirectory = Directory.GetCurrentDirectory();
    var path = Path.Combine(currentDirectory, fileName ?? "");

    using (var file = new StreamWriter(path))
    {
      file.Write(text);
    }

    Console.WriteLine($"Arquivo {fileName} salvo com sucesso!");

    Menu();
  }
}
