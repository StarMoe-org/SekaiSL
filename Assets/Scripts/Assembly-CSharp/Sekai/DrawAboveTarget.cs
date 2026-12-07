using UnityEngine;

namespace Sekai
{
	public class DrawAboveTarget : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform targetTransform;

		private global::UnityEngine.Transform defaultParent;

		private int defaultSiblingIndex;

		private global::UnityEngine.Vector2 cachedAnchoredPosition;

		private global::UnityEngine.Vector2 cachedOffsetMin;

		private global::UnityEngine.Vector2 cachedOffsetMax;

		private bool needRestore;

		private global::UnityEngine.Transform TargetTransform
		{
			get
			{
				return targetTransform;
			}
			set
			{
				targetTransform = value;
			}
		}

		private void Awake()
		{
			defaultParent = base.transform.parent;
			defaultSiblingIndex = base.transform.GetSiblingIndex();
			global::UnityEngine.Transform transform = base.transform;
			if (transform is not null && transform is global::UnityEngine.RectTransform { anchoredPosition: var anchoredPosition } rectTransform)
			{
				cachedAnchoredPosition = anchoredPosition;
				cachedOffsetMin = rectTransform.offsetMin;
				cachedOffsetMax = rectTransform.offsetMax;
			}
		}

		private void FixedUpdate()
		{
			if ((bool)targetTransform && needRestore)
			{
				global::UnityEngine.Transform transform = base.transform;
				if (transform is not null && transform is global::UnityEngine.RectTransform rectTransform)
				{
					base.transform.SetParent(defaultParent);
					base.transform.SetSiblingIndex(defaultSiblingIndex);
					rectTransform.anchoredPosition = cachedAnchoredPosition;
					rectTransform.offsetMin = cachedOffsetMin;
					rectTransform.offsetMax = cachedOffsetMax;
					needRestore = false;
				}
			}
		}

		private void LateUpdate()
		{
			if (targetTransform != null)
			{
				transform.SetParent(targetTransform.parent);
				transform.SetSiblingIndex(targetTransform.GetSiblingIndex() + 1);
				needRestore = true;
			}
		}
	}
}
