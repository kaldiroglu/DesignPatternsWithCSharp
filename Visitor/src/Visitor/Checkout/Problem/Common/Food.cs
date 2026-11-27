namespace dev.kaldiroglu.Visitor.Checkout.Problem.Common;

public sealed record Food(string Name, int Price) : IItem;
