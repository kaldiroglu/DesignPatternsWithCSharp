using Xunit;

using dev.kaldiroglu.Adapter.Electricity.Domain.Tr;
using dev.kaldiroglu.Adapter.Electricity.Domain.Us;
using dev.kaldiroglu.Adapter.Electricity.Problem2;

namespace dev.kaldiroglu.Adapter.Tests;

/// <summary>
/// Attempt 2: a subclass of the appliance that also handles the US source. It pairs one
/// appliance class with one foreign standard, so the classes multiply.
/// </summary>
public class Problem2Tests
{
    [Fact(DisplayName = "attempt 2 pairs one appliance class with one foreign standard, so the classes multiply")]
    public void AttemptTwoIsOneClassPerPair()
    {
        var attempt2 = typeof(TurkishHomeApplianceCompatibleWithUSPowerSource);

        // One appliance: the class extends exactly one appliance class.
        Assert.Equal(typeof(TurkishHomeAppliance), attempt2.BaseType);

        // One foreign standard: the class declares exactly one power-source field, the US one.
        var sources = attempt2
            .GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic
                       | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.DeclaredOnly)
            .Select(f => f.FieldType)
            .Where(t => t.Name.EndsWith("PowerSource"))
            .ToList();
        Assert.Equal([typeof(USPowerSource)], sources);

        // So the UK, or a second appliance class, is another class of this kind:
        // one for each pair of an appliance class and a standard.
    }
}
