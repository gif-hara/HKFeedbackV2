using System;

namespace HKFeedbackV2
{
    [AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
    public sealed class FeedbackDefaultResolverAttribute : Attribute
    {
        public Type ResolverType { get; }

        public FeedbackDefaultResolverAttribute(Type resolverType)
        {
            ResolverType = resolverType;
        }
    }
}
