using System;

public enum EventDefine
{
    Damage,
    ChangeOperator,
}
public static class EventSystem
{
    public static event Action<ChangeOperatorEvent> ChangeOperator;
    public static event Action NextTurn;
    public static event Action<DamageEvent> OnDamageEvent;
    public static void Trigger(EventDefine e, object info)
    {
        switch (e)
        {
            case EventDefine.Damage:
                OnDamageEvent?.Invoke((DamageEvent)info);
                break;
            case EventDefine.ChangeOperator:
                ChangeOperator?.Invoke((ChangeOperatorEvent)info);
                break;
        }
    }
}