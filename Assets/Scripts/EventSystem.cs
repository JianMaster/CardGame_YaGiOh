using System;
using System.Collections.Generic;

public enum EventDefine
{
    Damage,
    ChangeOperator,
    MoveCard,
}
public static class EventSystem
{
    static Dictionary<EventDefine, Action<object>> _eventDic;
    static event Action<object> MoveCard;
    static event Action<object> ChangeOperator;
    static EventSystem()
    {
        _eventDic = new()
        {
            {EventDefine.MoveCard, MoveCard},
            {EventDefine.ChangeOperator, ChangeOperator},
        };
    }
    public static void Trigger(EventDefine e, object info)
    {
        if (_eventDic.TryGetValue(e, out var action))
        {
            action?.Invoke(info);
        }
    }

    public static void RegisterEvent(EventDefine e, Action<object> method)
    {
        _eventDic[e] += method;
    }

    public static void UnregisterEvent(EventDefine e, Action<object> method)
    {
        _eventDic[e] -= method;
    }
}