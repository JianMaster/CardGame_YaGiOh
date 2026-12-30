using System.Collections.Generic;

public class Focus
{
    public int X { get; set; }
    public int Y { get; set; }
    public Card Select { get; set; }

    public object Target { get; set; }
    public IReadOnlyList<IPlayerAction> PlayerActions { get; set; }


    public void Reset()
    {
        Y = 0;
        X = -1;
        Select = null;
        Target = null;
        PlayerActions = null;
    }

}