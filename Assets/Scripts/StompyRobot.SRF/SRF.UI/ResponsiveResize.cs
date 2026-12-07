using System;
using UnityEngine;
using UnityEngine.UI;

namespace SRF.UI
{
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.RectTransform))]
	[global::UnityEngine.AddComponentMenu("SRF/UI/Responsive (Resize)")]
	public class ResponsiveResize : ResponsiveBase
	{
		[global::System.SerializableAttribute]
		public struct Element
		{
			[global::System.SerializableAttribute]
			public struct SizeDefinition
			{
				[global::UnityEngine.TooltipAttribute("Width to apply when over the threshold width")]
				public float ElementWidth;

				[global::UnityEngine.TooltipAttribute("Threshold over which this width will take effect")]
				public float ThresholdWidth;
			}

			public SizeDefinition[] SizeDefinitions;

			public global::UnityEngine.RectTransform Target;
		}

		public Element[] Elements = new Element[0];

		protected override void Refresh()
		{
			global::UnityEngine.Rect rect = RectTransform.rect;
			Element[] elements = Elements;
			for (long num = 0L; num < elements.Length; num++)
			{
				Element.SizeDefinition[] sizeDefinitions = elements[(nint)num].SizeDefinitions;
				global::UnityEngine.RectTransform target = elements[(nint)num].Target;
				if (!(target == null))
				{
					int num2 = sizeDefinitions.Length;
					float num12;
					if ((long)((ulong)(uint)num2 << 32) >= 1L)
					{
						long num3 = (uint)num2;
						int num4 = 0;
						long num5 = num2;
						float num6 = float.MinValue;
						float num7 = -1f;
						float elementWidth;
						float thresholdWidth;
						while (true)
						{
							if (num3 == 0L)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							elementWidth = sizeDefinitions[num4].ElementWidth;
							thresholdWidth = sizeDefinitions[num4].ThresholdWidth;
							if (num5 + -1L == 0L)
							{
								break;
							}
							long num8 = num3 + -1L;
							int num9 = num4 + 1;
							long num10 = num5 + -1L;
							float num11 = ((!(thresholdWidth <= rect.width) || !(thresholdWidth > num6)) ? num6 : thresholdWidth);
							num7 = ((!(thresholdWidth <= rect.width) || !(thresholdWidth > num6)) ? num7 : elementWidth);
							num6 = num11;
							num5 = num10;
							num4 = num9;
							num3 = num8;
						}
						num12 = ((!(thresholdWidth <= rect.width) || !(thresholdWidth > num6)) ? num7 : elementWidth);
					}
					else
					{
						num12 = -1f;
					}
					if (num12 > 0f)
					{
						target.SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Horizontal, num12);
						global::UnityEngine.UI.LayoutElement component = target.GetComponent<global::UnityEngine.UI.LayoutElement>();
						if (component != null)
						{
							component.preferredWidth = num12;
						}
					}
				}
				elements = Elements;
			}
		}
	}
}
