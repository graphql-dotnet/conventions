using System.Reflection;
using GraphQL.Conventions.Types.Descriptors;

namespace GraphQL.Conventions.Attributes.MetaData.Utilities
{
    public interface IMappableTarget
    {
        public void MapArgument(GraphArgumentInfo entity, ParameterInfo parameterInfo);

        public void MapField(GraphFieldInfo entity, MemberInfo memberInfo);

        public void MapEnumMember(GraphFieldInfo entity, FieldInfo fieldInfo);

        public void MapType(GraphTypeInfo entity, TypeInfo typeInfo);
    }
}
