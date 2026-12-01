// ReSharper disable once CheckNamespace
namespace GraphQL.Conventions.Relay
{
    [InputType]
    public interface IRelayMutationInputObject
    {
        public string ClientMutationId { get; set; }
    }
}
