namespace Spaceman;

public class Ufo
{
    private readonly string[] _parts;
    private int _partCount;

    public Ufo()
    {
        _parts = new string[]
        {
                """
                      .
                  .-"|"-.
                 /       \
                 |       |
                 |       |
                  \     /
                    '---'
                """,
                """
                      .
                  .-"|"-.
                 /  .-.  \
                 | (   ) |
                 |  '-'  |
                  \     /
                    '---'
                """,
                """
                      .
                  .-"|"-.
                 /  .-.  \
                 | (o o) |
                 |  '-'  |
                  \  |  /
                    '---'
                """,
                """
                      .
                  .-"|"-.
                 /  .-.  \
                 | (o o) |
                 |  =-=  |
                  \  |  /
                    '---'
                """,
                """
                      .
                  .-"|"-.
                 /  .-.  \
                 | (o o) |
                 |  =-=  |
                  \_/|\_/
                    '---'
                """,
                """
                      .
                  .-"|"-.
                 /  .-.  \
                 | (x x) |
                 |  =-=  |
                  \_/|\_/
                    '---'
                """
        };

        _partCount = 0;
    }

    public void AddPart()
    {
        if (_partCount < _parts.Length - 1)
        {
            _partCount += 1;
        }
    }

    public string Stringify()
    {
        return _parts[_partCount];
    }
}