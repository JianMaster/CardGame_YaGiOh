using System.Collections.Generic;

public class Effect {
    public int SpellSpeed { get; set; }
    public List<IEffectAction> Actions { get; set; } = new();
    public IEffectAction First => Actions.Count > 0 ? Actions[0] : null;
}