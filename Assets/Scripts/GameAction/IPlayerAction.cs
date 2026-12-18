using System;
using System.Collections.Generic;
using UnityEngine;

public interface IPlayerAction
{
    ActionType Type { get; }
    bool CheckRule(CardBase card, Player player, GameState state);
    ActionStep GetNextStep(ActionContext ctx);
    IReadOnlyList<Zone> GetZoneOptions(ActionContext ctx);
    IReadOnlyList<CardBase> GetTargetOptions(ActionContext ctx);
    void Execute(ActionContext ctx, DuelAction duelAction);
}
