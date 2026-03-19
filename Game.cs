namespace Spaceman;

public class Game
{
    public string Codeword { get; private set; }
    public string CurrentWord { get; private set; }
    public int MaxGuesses { get; private set; }
    public int WrongGuesses { get; private set; }
    public string[] Codewords { get; private set; }
    public Ufo Ufo { get; private set; }
    public List<string> GuessedLetters { get; private set; }

    public Game()
    {
        Codewords = new string[]
        {
            "galaxy",
            "tractor",
            "nebula",
            "satellite",
            "planet",
            "asteroid",
            "cosmos",
            "gravity"
        };

        Codeword = Codewords[Random.Shared.Next(Codewords.Length)];
        MaxGuesses = 5;
        WrongGuesses = 0;
        CurrentWord = new string('_', Codeword.Length);
        Ufo = new Ufo();
        GuessedLetters = new List<string>();
    }

    public void Greet()
    {
        Console.WriteLine("Spaceman");
        Console.WriteLine("Save the person from abduction by guessing the codeword one letter at a time.");
        Console.WriteLine("You can make 5 wrong guesses before the UFO completes the abduction.");
        Console.WriteLine();
    }

    public bool DidWin()
    {
        return Codeword.Equals(CurrentWord);
    }

    public bool DidLose()
    {
        return WrongGuesses >= MaxGuesses;
    }

    public void Display()
    {
        Console.WriteLine(Ufo.Stringify());
        Console.WriteLine($"Codeword: {CurrentWord}");
        Console.WriteLine($"Wrong guesses remaining: {MaxGuesses - WrongGuesses}");
        Console.WriteLine();
    }

    public void Ask()
    {
        Console.Write("Guess a letter: ");
        string? input = Console.ReadLine();

        if (input == null)
        {
            WrongGuesses = MaxGuesses;
            return;
        }

        if (input.Length != 1 || !char.IsLetter(input[0]))
        {
            Console.WriteLine("Please input a single letter.");
            Console.WriteLine();
            return;
        }

        string guess = input.ToLower();

        if (GuessedLetters.Contains(guess))
        {
            Console.WriteLine($"You already guessed '{guess}'. Try a different letter.");
            Console.WriteLine();
            return;
        }

        GuessedLetters.Add(guess);

        if (Codeword.Contains(guess))
        {
            Console.WriteLine("Correct! The codeword contains that letter.");

            for (int i = 0; i < Codeword.Length; i++)
            {
                if (Codeword[i].ToString().Equals(guess))
                {
                    CurrentWord = CurrentWord.Remove(i, 1).Insert(i, guess);
                }
            }
        }
        else
        {
            Console.WriteLine("Incorrect! The tractor beam grows stronger.");
            WrongGuesses += 1;
            Ufo.AddPart();
        }

        Console.WriteLine();
    }
}