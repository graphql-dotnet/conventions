using System.Collections.Generic;

namespace GraphQL.Conventions.Attributes
{
    public interface IAttribute
    {
        public AttributeApplicationPhase Phase { get; }

        public int ApplicationOrder { get; }

        public List<IAttribute> AssociatedAttributes { get; }
    }
}
