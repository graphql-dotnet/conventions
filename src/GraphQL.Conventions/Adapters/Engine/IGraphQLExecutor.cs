using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GraphQL.Execution;
using GraphQL.Validation;
using GraphQL.Validation.Complexity;

// ReSharper disable once CheckNamespace
namespace GraphQL.Conventions
{
    public interface IGraphQLExecutor<TResult>
    {
        public IGraphQLExecutor<TResult> WithRequest(string requestBody);

        public IGraphQLExecutor<TResult> WithQueryString(string queryString);

        public IGraphQLExecutor<TResult> WithOperationName(string operationName);

        public IGraphQLExecutor<TResult> WithVariables(Inputs inputs);

        public IGraphQLExecutor<TResult> WithVariables(Dictionary<string, object> inputs);

        public IGraphQLExecutor<TResult> WithRootObject(object rootValue);

        public IGraphQLExecutor<TResult> WithUserContext(IUserContext userContext);

        public IGraphQLExecutor<TResult> WithCancellationToken(CancellationToken token);

        public IGraphQLExecutor<TResult> WithDependencyInjector(IDependencyInjector injector);

        public IGraphQLExecutor<TResult> WithValidationRules(IEnumerable<IValidationRule> rules);

        [Obsolete("Please use the WithComplexityOptions method instead.")]
        public IGraphQLExecutor<TResult> WithComplexityConfiguration(LegacyComplexityConfiguration complexityConfiguration);

        public IGraphQLExecutor<TResult> WithComplexityOptions(ComplexityOptions complexityOptions);

        public IGraphQLExecutor<TResult> WithListeners(params IDocumentExecutionListener[] listeners);

        public IGraphQLExecutor<TResult> EnableValidation(bool enableValidation = true);

        public IGraphQLExecutor<TResult> DisableValidation();

        public IGraphQLExecutor<TResult> EnableProfiling(bool enableProfiling = true);

        public IGraphQLExecutor<TResult> DisableProfiling();

        public Task<TResult> ExecuteAsync();

        public Task<IValidationResult> ValidateAsync();
    }
}
