using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UISoftMask
{
	internal static class GraphicConnectorExtension
	{
		public static void SetVerticesDirtyEx(this global::UnityEngine.UI.Graphic graphic)
		{
			GraphicConnector.FindConnector(graphic).SetVerticesDirty(graphic);
		}

		public static void SetMaterialDirtyEx(this global::UnityEngine.UI.Graphic graphic)
		{
			GraphicConnector.FindConnector(graphic).SetMaterialDirty(graphic);
		}

		public static T GetComponentInParentEx<T>(this global::UnityEngine.Component component, bool includeInactive = false) where T : global::UnityEngine.MonoBehaviour
		{
			if (!component)
			{
				return null;
			}
			global::UnityEngine.Transform transform = component.transform;
			while ((bool)transform)
			{
				T component2 = transform.GetComponent<T>();
				if ((bool)component2)
				{
					if (includeInactive)
					{
						return component2;
					}
					if (component2.isActiveAndEnabled)
					{
						return component2;
					}
				}
				transform = transform.parent;
			}
			return null;
		}
	}
}
