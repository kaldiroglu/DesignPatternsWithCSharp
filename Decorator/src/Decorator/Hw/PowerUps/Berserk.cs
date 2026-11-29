namespace dev.kaldiroglu.Decorator.Hw.PowerUps;

/// <summary>
/// A decorator that <b>ignores what is beneath it</b> and returns a fixed number.
/// <para>
/// It forwards zero times. GoF's Collaborations (p. 178) say that a decorator forwards
/// requests to its component and "may optionally perform additional operations before and
/// after forwarding the request", so a decorator that never forwards is outside what the book
/// describes. It still has the structure of a decorator, and it silently discards every
/// effect beneath it. Worth arguing about in the room.
/// </para>
/// </summary>
public sealed class Berserk : PowerUp
{
    private readonly int _fixedDamage;

    public Berserk(ICombatant component, int fixedDamage) : base(component) =>
        _fixedDamage = fixedDamage;

    public override int Damage() => _fixedDamage;
}
