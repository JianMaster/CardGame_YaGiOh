using System;

public readonly struct Zone : IEquatable<Zone>
{
    public static readonly Zone Default = new(1, ZoneType.None, -1);
    public readonly int id;
    public readonly ZoneType type;
    public readonly int slot;

    public Zone(int id, ZoneType type, int slot)
    {
        this.id = id;
        this.type = type;
        this.slot = slot;
    }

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
