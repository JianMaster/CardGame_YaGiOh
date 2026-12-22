using System.Collections.Generic;

public class Effect
{
    public int SpellSpeed { get; set; }
    public List<IEffectAction> Actions { get; set; } = new();

    // 当前只设计一个效果
    public IEffectAction First => Actions.Count > 0 ? Actions[0] : null;
    public bool CheckRule(GameState state)
    {
        bool pass = true;
        foreach (var action in Actions)
        {
            if (!action.HasCondition)
            {
                break;
            }
            foreach (var con in action.Conditions)
            {
                pass = pass && con.Check(state);
            }

        }
        return pass;
    }
}