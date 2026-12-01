using System.Threading.Tasks;
using GraphQL.Conventions.Execution;

namespace GraphQL.Conventions.Attributes
{
    public interface IExecutionFilterAttribute : IAttribute
    {
        public Task<object> Execute(IResolutionContext context, FieldResolutionDelegate next);
    }
}
