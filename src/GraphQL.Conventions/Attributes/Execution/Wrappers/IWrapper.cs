using GraphQL.Conventions.Types.Descriptors;

namespace GraphQL.Conventions.Attributes.Execution.Wrappers
{
    public interface IWrapper
    {
        public object Wrap(GraphEntityInfo entity, GraphTypeInfo type, object value, bool isSpecified);
    }
}
