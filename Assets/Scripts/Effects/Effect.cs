using System.Collections.Generic;

public class Effect
{
    public int SpellSpeed { get; set; }
    public List<IEffectAction> EffectActions { get; set; } = new();

    // 当前只设计一个效果
    public IEffectAction First => EffectActions.Count > 0 ? EffectActions[0] : null;
    public bool CheckCanActivate(GameState state, Card src)
    {
        bool pass = true;
        foreach (var action in EffectActions)
        {
            if (action.IsActivated) return false;
            if (action.Conditions == null) continue;

            foreach (var con in action.Conditions)
            {
                pass = pass && con.Check(state, src);
            }

        }
        return pass;
    }

    internal void TurnStart()
    {
        foreach (var effect in EffectActions)
        {
            effect.SetActivated(false);
        }
    }
}