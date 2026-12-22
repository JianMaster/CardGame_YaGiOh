using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardSelector
{
    Task<IReadOnlyList<Card>> Select(EffectContext ctx);
}