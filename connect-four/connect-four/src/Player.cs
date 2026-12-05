namespace connect_four.src;

public class Player
{
    private readonly DiscColor _color;
    private readonly string _name;

    public Player(string name, DiscColor discColor)
    {
        _name = name;
        _color = discColor;
    }

    public string GetName() => _name;

    public DiscColor GetColor() => _color;
}