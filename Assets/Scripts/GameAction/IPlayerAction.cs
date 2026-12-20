using System;
using System.Collections.Generic;
using UnityEngine;

public interface IPlayerAction
{
    void Init(ActionContext ctx);
    ActionType Type { get; }
    bool NeedChoose { get; }
    bool CheckRule(Card card, Player player, GameState state);
    ZoneType GetTargetType();
    void Execute();
}
