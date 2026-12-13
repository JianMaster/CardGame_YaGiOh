public enum CardType {
    Monster,
    Spell,
    Trap
}

public enum CardFace {
    FaceUp,
    FaceDown
}

public enum ZoneType {
    None,
    Deck,
    Hand,
    SpellTrap,
    Monster,
    GY,
}

public enum Phase {
    Draw,
    // Stand,
    Main1,
    Battle,
    // Main2,
    End
}

public enum InputType {
    Confirm,
    Cancel,
    Left,
    Right,
    Up,
    Down,
    NextPhase,
}

public enum ActionType {
    // None,
    NormalSummon,
    // SpecialSummon,
    // MonsterSet,
    // MonsetFilp,
    Attack,
    // ChangePosition,
    // SpellTrapSet,
    Activate,
}

public enum EffectType {
    None,
    Healing,
    Damage,
}

public enum MonsterAttribute {
    Light,
    Dark
}
public enum MonsterType {
    Warrior,
    Dragon,
    Spellcaster
}

public enum MonterPosition {
    Attack,
    Defense
}

public enum DamageType {
    Battle,
    Effect,
}

public enum ActionStep {
    None,
    ActionSelect,
    Zone,
    Target,
    Execute,
}