namespace HKFeedbackV2
{
    public static partial class Standard
    {
        [FeedbackEvaluator]
        public static bool IsActive(this UnityEngine.GameObject gameObject)
        {
            return gameObject.activeInHierarchy;
        }

        [FeedbackEvaluator]
        public static bool IsActiveSelf(this UnityEngine.GameObject gameObject)
        {
            return gameObject.activeSelf;
        }

        [FeedbackEvaluator]
        public static bool CompareTag(this UnityEngine.GameObject gameObject, string tag)
        {
            return gameObject.CompareTag(tag);
        }
    }
}
