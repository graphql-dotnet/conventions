using System.Reflection;

// ReSharper disable once CheckNamespace
namespace GraphQL.Conventions
{
    public interface IDependencyInjector
    {
        public object Resolve(TypeInfo typeInfo);
    }
}
