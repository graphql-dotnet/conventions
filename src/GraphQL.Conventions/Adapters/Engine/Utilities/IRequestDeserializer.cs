using System.Collections.Generic;

// ReSharper disable once CheckNamespace
namespace GraphQL.Conventions
{
    public interface IRequestDeserializer
    {
        public QueryInput GetQueryFromRequestBody(string requestBody);

        public Dictionary<string, object> ConvertJsonToDictionary(string json);
    }
}
