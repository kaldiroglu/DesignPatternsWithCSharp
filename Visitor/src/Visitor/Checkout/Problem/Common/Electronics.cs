namespace dev.kaldiroglu.Visitor.Checkout.Problem.Common;

public sealed record Electronics(string Name, int Price) : IItem;
