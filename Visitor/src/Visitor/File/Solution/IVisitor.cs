namespace dev.kaldiroglu.Visitor.File.Solution;

public interface IVisitor
{
    bool Visit(TextFile file);

    bool Visit(XMLFile file);
}
