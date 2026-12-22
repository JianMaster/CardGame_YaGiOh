public interface IPlayerSelector
{
    Player Select(EffectContext ctx);
    Player CheckSelect(GameState state);
}