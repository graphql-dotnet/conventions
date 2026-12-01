using System;
using System.Reflection;
using GraphQL.Conventions.Types.Descriptors;

namespace GraphQL.Conventions.Types.Resolution
{
    public interface ITypeResolver
    {
        public GraphSchemaInfo DeriveSchema(TypeInfo typeInfo);

        public GraphTypeInfo DeriveType(TypeInfo typeInfo);

        public GraphEntityInfo ApplyAttributes(GraphEntityInfo entityInfo);

        public void RegisterType(TypeInfo typeInfo, TypeRegistration typeRegistration);

        public void RegisterType<TType>(TypeRegistration typeRegistration);

        public void RegisterScalarType<TType>(string typeName);

        public TypeRegistration LookupType(TypeInfo typeInfo);

        public void RegisterAttributesInAssembly(Type assemblyType);

        public void IgnoreTypesFromNamespacesStartingWith(params string[] namespacesToIgnore);

        public void IgnoreTypes(Func<Type, MemberInfo, bool> ignoreTypeCallback);

        public void AddExtensions(Type typeExtensions);

        public GraphSchemaInfo ActiveSchema { get; set; }
    }
}
