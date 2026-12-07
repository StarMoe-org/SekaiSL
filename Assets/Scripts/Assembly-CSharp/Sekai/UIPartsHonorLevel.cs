using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsHonorLevel : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> images;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Sprite> sprites;

		public bool Active
		{
			get
			{
				return gameObject.activeSelf;
			}
			set
			{
				gameObject.SetActive(value);
			}
		}

		public global::UnityEngine.Color Color
		{
			get
			{
				global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> list = images;
				if (list.Count >= 1)
				{
					return list[0].color;
				}
				return new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
			}
			set
			{
				foreach (global::Sekai.UI.CustomImage image in images)
				{
					image.color = value;
				}
			}
		}

		public void SetValue(int level)
		{
			int num = level + -1;
			num -= ((int)(((long)((ulong)(num * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(num * 1717986919L) >> 63)) * 10;
			global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> list5;
			int num23;
			if ((uint)num >> 31 << 31 == 0)
			{
				int num2 = 0;
				int num14;
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> list = images;
					int count = list.Count;
					int num3 = num2;
					int num4 = count;
					int num5 = num2;
					int num6 = count;
					int num7 = num5;
					if (!list[num3 - num4 * num6 switch
					{
						0 => 0, 
						-1 => -num7, 
						_ => num7 / num6, 
					}].gameObject.activeSelf)
					{
						global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> list2 = images;
						int num8 = num2;
						int num9 = count;
						int num10 = num2;
						int num11 = count;
						int num12 = num10;
						list2[num8 - num9 * num11 switch
						{
							0 => 0, 
							-1 => -num12, 
							_ => num12 / num11, 
						}].gameObject.SetActive(value: true);
					}
					int num13 = level + -1;
					num14 = num13 - ((int)(((long)((ulong)(num13 * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(num13 * 1717986919L) >> 63)) * 10 + 1;
					global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> list3 = images;
					int num15 = num2;
					int num16 = count;
					int num17 = num2;
					int num18 = count;
					int num19 = num17;
					global::Sekai.UI.CustomImage customImage = list3[num15 - num16 * num18 switch
					{
						0 => 0, 
						-1 => -num19, 
						_ => num19 / num18, 
					}];
					global::System.Collections.Generic.List<global::UnityEngine.Sprite> list4 = sprites;
					int num20 = num2;
					int num21 = count;
					int num22 = num20;
					customImage.sprite = list4[num21 switch
					{
						0 => 0, 
						-1 => -num22, 
						_ => num22 / num21, 
					}];
					if (num14 == num2 + 1)
					{
						break;
					}
					num2++;
				}
				list5 = images;
				num23 = num14;
			}
			else
			{
				num++;
				list5 = images;
				num23 = num;
			}
			while (num23 < list5.Count)
			{
				if (list5[num23].gameObject.activeSelf)
				{
					images[num23].gameObject.SetActive(value: false);
				}
				list5 = images;
				num23++;
			}
		}
	}
}
