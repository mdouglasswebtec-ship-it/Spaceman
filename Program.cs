namespace Spaceman;

public class Program
{
	public static void Main(string[] args)
	{
		Game game = new Game();
		game.Greet();

		while (!game.DidWin() && !game.DidLose())
		{
			game.Display();
			game.Ask();
		}

		game.Display();

		if (game.DidWin())
		{
			Console.WriteLine("You saved the person and stopped the abduction!");
		}
		else
		{
			Console.WriteLine($"The UFO completed the abduction. The codeword was: {game.Codeword}");
		}
	}
}
