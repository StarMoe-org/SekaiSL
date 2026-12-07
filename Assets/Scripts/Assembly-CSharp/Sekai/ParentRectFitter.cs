using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class ParentRectFitter : global::UnityEngine.MonoBehaviour
	{
		private void OnEnable()
		{
			FitParent();
		}

		public void FitParent()
		{
			global::UnityEngine.RectTransform component = GetComponent<global::UnityEngine.RectTransform>();
			global::UnityEngine.RectTransform component2 = transform.parent.GetComponent<global::UnityEngine.RectTransform>();
			component.anchorMin = global::UnityEngine.Vector2.zero;
			component.anchorMax = global::UnityEngine.Vector2.one;
			component.offsetMin = global::UnityEngine.Vector2.zero;
			component.offsetMax = global::UnityEngine.Vector2.zero;
			component.SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Horizontal, component2.rect.width);
			component.SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Vertical, component2.rect.height);
		}
	}
}
