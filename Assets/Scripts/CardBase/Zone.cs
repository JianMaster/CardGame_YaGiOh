using System;

public struct Zone : IEquatable<Zone>
{
    public static readonly Zone Default = new() { id = 1, type = ZoneType.None, slot = -1 };
    public int id;
    public ZoneType type;
    public int slot;

    public bool Equals(Zone other)
    {
        return id == other.id && type == other.type && slot == other.slot;
    }

    public override bool Equals(object obj)
    {
        return obj is Zone zone && Equals(zone);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(id, type, slot);
    }

    public static bool operator ==(Zone a, Zone b)
    {
        return a.Equals(b);
    }

    public static bool operator !=(Zone a, Zone b)
    {
        return !a.Equals(b);
    }

    public bool IsValid()
    {
        return type != ZoneType.None;
    }
}
