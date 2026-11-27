using System.Text.RegularExpressions;
using dev.kaldiroglu.Facade.Notification.Problem;
using dev.kaldiroglu.Facade.Notification.Subsystems;
using Xunit;

namespace dev.kaldiroglu.Facade.Notification.Tests;

/// <summary>
/// The design before the facade: <c>OrderService</c> applies the do-not-disturb and
/// 160-character rules itself, and the services apply neither.
/// </summary>
public class ProblemTests
{
    private static OrderService NewOrderService() => new(
        new EmailService("smtp.example.com", 587, "user", "pass"),
        new SmsService("sid", "token", "+900000000"),
        new SlackService("https://hooks.example.com/x"),
        new PushNotificationService("/tmp/firebase.json"),
        new NotificationLogger("/tmp/notify.log"));

    /// <summary>The channels the logger recorded while the action ran, in order.</summary>
    private static List<string> Logged(Action action)
    {
        var original = Console.Out;
        var buffer = new StringWriter();
        Console.SetOut(buffer);
        try
        {
            action();
        }
        finally
        {
            Console.SetOut(original);
        }

        return Regex.Matches(buffer.ToString(), @"\[LOG\].* channel=(\w+) ")
            .Select(m => m.Groups[1].Value)
            .ToList();
    }

    [Fact(DisplayName = "Without the facade the client applies the do-not-disturb and 160-character rules itself")]
    public void TheClientAppliesTheRulesItself()
    {
        var service = NewOrderService();

        // The services apply no rule: the SMS service sends a 161-character body.
        Assert.True(new SmsService("sid", "token", "+900000000").Send("+905550000", new string('x', 161)));

        // Do-not-disturb: the client itself leaves Slack out.
        Assert.Equal(["slack"], Logged(() => service.ConfirmOrder("u-1", null, null, "#ops", null, false, "ORD-1")));
        Assert.Empty(Logged(() => service.ConfirmOrder("u-1", null, null, "#ops", null, true, "ORD-1")));

        // 160 characters: the body is "Your order #<id> has been confirmed.", 32 characters
        // plus the id, so an id of 128 gives 160 and an id of 129 gives 161.
        Assert.Equal(["sms"], Logged(() => service.ConfirmOrder("u-1", null, "+905550000", null, null, false, new string('x', 128))));
        Assert.Empty(Logged(() => service.ConfirmOrder("u-1", null, "+905550000", null, null, false, new string('x', 129))));
    }
}
