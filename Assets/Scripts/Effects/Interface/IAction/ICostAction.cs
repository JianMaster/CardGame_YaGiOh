using System.Threading.Tasks;

public interface ICostAction
{
    Task PayCost(EffectContext ctx);
}