namespace GraphQL.Conventions.Adapters.Engine.ErrorTransformations
{
    public interface IErrorTransformation
    {
        public ExecutionErrors Transform(ExecutionErrors errors);
    }
}
