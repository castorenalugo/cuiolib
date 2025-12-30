using System.Linq.Expressions;

namespace Cuiolib.Common.Utilities;

public record Filter<T>
{
    public readonly HashSet<string> Properties = new();
    public void Add(string propertyName) => Properties.Add(propertyName);

    public bool Has<TProperty>(Expression<Func<T, TProperty>> expression)
    {
        if (expression.Body is not MemberExpression memberExp)
            throw new Exception();

        return Properties.Contains(memberExp.Member.Name);
    }
}
