using System.Collections.Generic;

public class Effect
{
    public int SpellSpeed { get; set; }
    public IConditionAction[] Conditions { get; set; }
    public ICostAction Cost { get; set; }
    // 发动时选择的对象，为 null 表示不取对象
    public ICardSelector CardSelector { get; set; }
    public bool IsTarget => CardSelector != null;
    public List<IEffectAction> EffectActions { get; set; } = new();

    public bool IsActivated { get; private set; } = false;
    internal void SetActivated(bool activated) => IsActivated = activated;

    public bool CheckCanActivate(GameState state, Card src)
    {
        if (IsActivated) return false;
        if (Conditions == null) return true;

        foreach (var con in Conditions)
        {
            if (!con.Check(state, src)) return false;
        }
        return true;
    }

    internal void TurnStart()
    {
        SetActivated(false);
    }
}
