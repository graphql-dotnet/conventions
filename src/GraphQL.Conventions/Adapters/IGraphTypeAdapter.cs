using GraphQL.Conventions.Types.Descriptors;

namespace GraphQL.Conventions.Adapters
{
    public interface IGraphTypeAdapter<TSchemaType, TGraphType>
    {
        public TSchemaType DeriveSchema(GraphSchemaInfo schemaInfo);

        public TGraphType DeriveType(GraphTypeInfo typeInfo);

        public void RegisterScalarType<TType>(string name);
    }
}
