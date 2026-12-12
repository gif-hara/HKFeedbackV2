using System.Threading;
using Cysharp.Threading.Tasks;

namespace HKFeedbackV2
{
    public static class Extensions
    {
        public static async UniTask InvokeAsync(this IAction[] feedbacks, IContainer container, CancellationToken cancellationToken)
        {
            foreach (var feedback in feedbacks)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await feedback.InvokeAsync(container, cancellationToken);
            }
        }

        public static void Invoke(this IAction[] feedbacks, IContainer container, CancellationToken cancellationToken)
        {
            InvokeAsync(feedbacks, container, cancellationToken).Forget();
        }
    }
}
