namespace Core.CardCore
{
    public enum CardType
    {
        None,
        ActionTrigger,
        CardTrigger,
    }

    public enum CardTriggerType
    {
        None,
        Attack,
        Defence,
        Jump,
        Hurt,
        Kill,
    }
}