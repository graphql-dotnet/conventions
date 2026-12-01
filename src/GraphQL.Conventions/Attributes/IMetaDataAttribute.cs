using GraphQL.Conventions.Types.Descriptors;

namespace GraphQL.Conventions.Attributes
{
    public interface IMetaDataAttribute : IAttribute
    {
        public bool ShouldBeApplied(GraphEntityInfo entity);

        public void DeriveMetaData(GraphEntityInfo entity);
    }
}
