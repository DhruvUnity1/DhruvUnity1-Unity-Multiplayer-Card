public class CardInstance
{
    public CardData Data;
    public PlayerRuntime Owner;

    public CardInstance(CardData d, PlayerRuntime owner)
    {
        Data = d;
        Owner = owner;
    }
}