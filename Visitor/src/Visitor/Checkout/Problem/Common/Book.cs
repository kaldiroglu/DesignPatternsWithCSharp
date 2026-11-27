namespace dev.kaldiroglu.Visitor.Checkout.Problem.Common;

public sealed record Book(string Name, int Price) : IItem;
