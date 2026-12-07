using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Extensions
{
	public static class GraphicExtensions
	{
		private const string DISABLE_NAME = "DisableGraphic";

		public static void ShowDisable<T>(this T self, bool isOn, bool rebuildIfExists = false, bool forceEnable = false) where T : global::UnityEngine.UI.Graphic
		{
			T[] array = (from x in self.GetComponentsInChildren<T>(includeInactive: true)
				where string.Equals(x.gameObject.name, "DisableGraphic")
				select x).ToArray();
			if (array.Length >= 2)
			{
				long num = 1L;
				int num2 = 1;
				while (true)
				{
					T val = array[(nint)num];
					global::UnityEngine.Object.Destroy(val.gameObject);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			T val2 = array.FirstOrDefault();
			if (val2 != null && rebuildIfExists)
			{
				global::UnityEngine.Object.Destroy(val2.gameObject);
				val2 = null;
			}
			if (val2 == null)
			{
				val2 = ComponentExtensions.CopyTo(target: new global::UnityEngine.GameObject("DisableGraphic"), self: self);
				global::UnityEngine.Color cOLOR_DISABLE_ALPHA_ = global::Sekai.ColorUtility.COLOR_DISABLE_ALPHA_50;
				val2.color = cOLOR_DISABLE_ALPHA_;
				if (forceEnable)
				{
					val2.enabled = true;
				}
				global::UnityEngine.RectTransform rectTransform = val2.rectTransform;
				rectTransform.SetParent(self.gameObject.transform);
				rectTransform.Stretch();
				rectTransform.localScale = global::UnityEngine.Vector3.one;
			}
			val2.gameObject.SetActive(isOn);
		}

		public static void SetOpacity(this global::UnityEngine.UI.Graphic graphic, float alpha)
		{
			global::UnityEngine.Color color = graphic.color;
			graphic.color = new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b,
				a = alpha
			};
		}

		public static void SetColorKeepAlpha(this global::UnityEngine.UI.Graphic graphic, global::UnityEngine.Color color)
		{
			global::UnityEngine.Color color2 = graphic.color;
			graphic.color = new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b,
				a = color2.a
			};
		}
	}
}
