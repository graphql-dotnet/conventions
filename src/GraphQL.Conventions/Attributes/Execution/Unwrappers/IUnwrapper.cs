namespace GraphQL.Conventions.Attributes.Execution.Unwrappers
{
    public interface IUnwrapper
    {
        public object Unwrap(object value);
    }
}
