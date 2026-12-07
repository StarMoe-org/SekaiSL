using System;
using UnityEngine;
using UnityEngine.UI;

namespace SRF.UI
{
	[global::UnityEngine.AddComponentMenu("SRF/UI/Copy Preferred Size (Multiple)")]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.RectTransform))]
	[global::UnityEngine.ExecuteInEditMode]
	public class CopyPreferredSizes : global::UnityEngine.UI.LayoutElement
	{
		public enum Operations
		{
			Max,
			Min
		}

		[global::System.SerializableAttribute]
		public class CopySource
		{
			public global::UnityEngine.RectTransform Rect;

			public float PaddingHeight;

			public float PaddingWidth;
		}

		public CopySource[] CopySources;

		public Operations Operation;

		public override float preferredWidth
		{
			get
			{
				CopySource[] copySources = CopySources;
				float num;
				if (copySources == null)
				{
					num = -1f;
				}
				else
				{
					if (copySources.Length == 0)
					{
						return -1f;
					}
					if (!IsActive())
					{
						return -1f;
					}
					CopySource[] copySources2 = CopySources;
					Operations operation = Operation;
					num = ((operation != Operations.Max) ? float.MaxValue : float.MinValue);
					long num2 = 4L;
					int num3 = 4;
					while (true)
					{
						int num4 = copySources2.Length;
						if (num3 + -4 >= num4)
						{
							break;
						}
						if ((uint)(num3 + -4) >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						bool flag = copySources2[(nint)(num2 + -4L)].Rect == null;
						copySources2 = CopySources;
						if (!flag)
						{
							if ((uint)(num3 + -4) >= (uint)copySources2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							float num5 = global::UnityEngine.UI.LayoutUtility.GetPreferredWidth(copySources2[(nint)(num2 + -4L)].Rect);
							copySources2 = CopySources;
							if ((uint)(num3 + -4) >= (uint)copySources2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							float paddingWidth = copySources2[(nint)(num2 + -4L)].PaddingWidth;
							Operations operation2 = Operation;
							num = ((operation2 != Operations.Max || !(num5 + paddingWidth > num)) ? ((!(num5 + paddingWidth < num) || operation2 != Operations.Min) ? num : (num5 + paddingWidth)) : (num5 + paddingWidth));
						}
						num3++;
						num2++;
					}
					Operations operation3 = Operation;
					float num6;
					if (operation3 != Operations.Min)
					{
						if (operation3 != Operations.Max)
						{
							return num;
						}
						num6 = float.MinValue;
					}
					else
					{
						num6 = float.MaxValue;
					}
					if (num == num6)
					{
						return -1f;
					}
				}
				return num;
			}
		}

		public override float preferredHeight
		{
			get
			{
				CopySource[] copySources = CopySources;
				float num;
				if (copySources == null)
				{
					num = -1f;
				}
				else
				{
					if (copySources.Length == 0)
					{
						return -1f;
					}
					if (!IsActive())
					{
						return -1f;
					}
					CopySource[] copySources2 = CopySources;
					Operations operation = Operation;
					num = ((operation != Operations.Max) ? float.MaxValue : float.MinValue);
					long num2 = 4L;
					int num3 = 4;
					while (true)
					{
						int num4 = copySources2.Length;
						if (num3 + -4 >= num4)
						{
							break;
						}
						if ((uint)(num3 + -4) >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						bool flag = copySources2[(nint)(num2 + -4L)].Rect == null;
						copySources2 = CopySources;
						if (!flag)
						{
							if ((uint)(num3 + -4) >= (uint)copySources2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							float num5 = global::UnityEngine.UI.LayoutUtility.GetPreferredHeight(copySources2[(nint)(num2 + -4L)].Rect);
							copySources2 = CopySources;
							if ((uint)(num3 + -4) >= (uint)copySources2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							float paddingHeight = copySources2[(nint)(num2 + -4L)].PaddingHeight;
							Operations operation2 = Operation;
							num = ((operation2 != Operations.Max || !(num5 + paddingHeight > num)) ? ((!(num5 + paddingHeight < num) || operation2 != Operations.Min) ? num : (num5 + paddingHeight)) : (num5 + paddingHeight));
						}
						num3++;
						num2++;
					}
					Operations operation3 = Operation;
					float num6;
					if (operation3 != Operations.Min)
					{
						if (operation3 != Operations.Max)
						{
							return num;
						}
						num6 = float.MinValue;
					}
					else
					{
						num6 = float.MaxValue;
					}
					if (num == num6)
					{
						return -1f;
					}
				}
				return num;
			}
		}

		public override int layoutPriority => 2;
	}
}
