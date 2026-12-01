using System.Collections.Generic;
using System.Threading;
using GraphQL.Conventions.Types.Descriptors;

// ReSharper disable once CheckNamespace
namespace GraphQL.Conventions
{
    public interface IResolutionContext
    {
        public object Source { get; }

        public object GetArgument(string name, object defaultValue = null);

        public object GetArgument(GraphArgumentInfo argument);

        public void SetArgument(string name, object value);

        public object RootValue { get; }

        public IUserContext UserContext { get; }

        public IDependencyInjector DependencyInjector { get; }

        public GraphFieldInfo FieldInfo { get; }

        public CancellationToken CancellationToken { get; }

        public IEnumerable<string> Path { get; }

        public IResolveFieldContext FieldContext { get; }
    }
}
