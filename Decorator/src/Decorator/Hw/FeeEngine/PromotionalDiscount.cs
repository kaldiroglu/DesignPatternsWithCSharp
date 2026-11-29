namespace dev.kaldiroglu.Decorator.Hw.FeeEngine;

using System.Globalization;

/// <summary>
/// A percentage off. Two percentages commute, so before rounding its position changes
/// nothing. Every adjustment rounds to two places, so the two orders can still differ by one
/// kuruş: on a basket of 0.05 one order gives 0.06 and the other 0.05.
/// </summary>
public sealed class PromotionalDiscount : Adjustment
{
    private readonly decimal _rate;

    public PromotionalDiscount(ICharge component, string percent) : base(component) =>
        _rate = decimal.Parse(percent, CultureInfo.InvariantCulture) / 100m;

    protected override decimal Adjust(decimal @base) => @base - @base * _rate;
}
