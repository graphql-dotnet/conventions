using System.Threading.Tasks;

namespace GraphQL.Conventions.Web
{
    public interface IRequestHandler
    {
        public Task<Response> ProcessRequestAsync(Request request, IUserContext userContext, IDependencyInjector dependencyInjector = null);

        public Task<Response> ValidateAsync(Request request);

        public Task<string> DescribeSchemaAsync(bool returnJson = false, bool includeFieldDescriptions = false, bool includeFieldDeprecationReasons = true);
    }
}
