namespace GraphQL.Conventions.Attributes.MetaData.Utilities
{
    public interface INameNormalizer
    {
        public string AsTypeName(string name);

        public string AsFieldName(string name);

        public string AsArgumentName(string name);

        public string AsEnumMemberName(string name);
    }
}
