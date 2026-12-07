using System;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class DropdownScrollTemplate : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.UI.ScrollRect sr;

		public void Awake()
		{
			sr = gameObject.GetComponent<global::UnityEngine.UI.ScrollRect>();
		}

		public void Start()
		{
			global::UnityEngine.UI.Dropdown componentInParent = GetComponentInParent<global::UnityEngine.UI.Dropdown>();
			if (componentInParent != null)
			{
				global::UnityEngine.RectTransform component = transform.Find("Viewport").GetComponent<global::UnityEngine.RectTransform>();
				global::UnityEngine.RectTransform component2 = transform.Find("Viewport/Content").GetComponent<global::UnityEngine.RectTransform>();
				global::UnityEngine.RectTransform component3 = transform.Find("Viewport/Content/Item").GetComponent<global::UnityEngine.RectTransform>();
				global::UnityEngine.Rect rect = component2.rect;
				global::UnityEngine.Rect rect2 = component.rect;
				global::UnityEngine.Rect rect3 = component3.rect;
				global::UnityEngine.UI.ScrollRect scrollRect = sr;
				int value = componentInParent.value;
				float verticalNormalizedPosition;
				if (!(rect3.height * (float)value / (rect.height - rect2.height) < 0f))
				{
					float num = rect3.height * (float)value / (rect.height - rect2.height);
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					verticalNormalizedPosition = 1f - ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					verticalNormalizedPosition = 1f;
				}
				scrollRect.verticalNormalizedPosition = verticalNormalizedPosition;
			}
		}
	}
}
