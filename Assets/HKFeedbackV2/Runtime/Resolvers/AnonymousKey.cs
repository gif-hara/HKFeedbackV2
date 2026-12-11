using System;

namespace HKFeedbackV2.Resolvers
{
    [Serializable]
    public sealed class AnonymousKey : IResolver<ContainerKey>
    {
        public ContainerKey Resolve(IContainer container)
        {
            return ContainerKey.Anonymous;
        }

        public AnonymousKey()
        {
        }
    }
}
