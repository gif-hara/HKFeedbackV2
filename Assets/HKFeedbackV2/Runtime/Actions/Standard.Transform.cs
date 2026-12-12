using UnityEngine;

namespace HKFeedbackV2
{
    public static partial class Standard
    {
        public static partial class Transform
        {
            [FeedbackAction]
            public static void RegisterTransform(IContainer container, RegisterElement<UnityEngine.Transform>[] elements)
            {
                RegisterTargets(container, elements);
            }

            [FeedbackAction]
            public static void SetPosition(UnityEngine.Transform transform, Vector3 position)
            {
                transform.position = position;
            }

            [FeedbackAction]
            public static void SetLocalPosition(UnityEngine.Transform transform, Vector3 localPosition)
            {
                transform.localPosition = localPosition;
            }

            [FeedbackAction]
            public static void SetRotation(UnityEngine.Transform transform, Quaternion rotation)
            {
                transform.rotation = rotation;
            }

            [FeedbackAction]
            public static void SetLocalRotation(UnityEngine.Transform transform, Quaternion rotation)
            {
                transform.localRotation = rotation;
            }

            [FeedbackAction]
            public static void SetLocalScale(UnityEngine.Transform transform, Vector3 localScale)
            {
                transform.localScale = localScale;
            }

            [FeedbackAction]
            public static void SetPositionAndRotation(UnityEngine.Transform transform, Vector3 position, Quaternion rotation)
            {
                transform.SetPositionAndRotation(position, rotation);
            }

            [FeedbackAction]
            public static void SetLocalPositionAndRotation(UnityEngine.Transform transform, Vector3 localPosition, Quaternion localRotation)
            {
                transform.SetLocalPositionAndRotation(localPosition, localRotation);
            }

            [FeedbackAction]
            public static void Translate(
                UnityEngine.Transform transform,
                Vector3 translation,
                Space space = Space.Self)
            {
                transform.Translate(translation, space);
            }

            [FeedbackAction]
            public static void Rotate(
                UnityEngine.Transform transform,
                Vector3 eulerAngles,
                Space space = Space.Self)
            {
                transform.Rotate(eulerAngles, space);
            }

            [FeedbackAction]
            public static void SetParent(UnityEngine.Transform transform, UnityEngine.Transform parent, bool worldPositionStays = true)
            {
                transform.SetParent(parent, worldPositionStays);
            }

            [FeedbackAction]
            public static void SyncTo(UnityEngine.Transform transform, UnityEngine.Transform target, bool syncPosition = true, bool syncRotation = true, bool syncScale = true)
            {
                if (syncPosition)
                {
                    transform.position = target.position;
                }
                if (syncRotation)
                {
                    transform.rotation = target.rotation;
                }
                if (syncScale)
                {
                    transform.localScale = target.localScale;
                }
            }

            [FeedbackAction]
            public static void SyncFrom(UnityEngine.Transform transform, UnityEngine.Transform target, bool syncPosition = true, bool syncRotation = true, bool syncScale = true)
            {
                if (syncPosition)
                {
                    target.position = transform.position;
                }
                if (syncRotation)
                {
                    target.rotation = transform.rotation;
                }
                if (syncScale)
                {
                    target.localScale = transform.localScale;
                }
            }
        }
    }
}
