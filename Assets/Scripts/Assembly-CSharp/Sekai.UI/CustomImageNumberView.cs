using System;
using UnityEngine;

namespace Sekai.UI
{
	public class CustomImageNumberView : NumberViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color surplusColor = default;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] numberSprites;

		private CustomImage[] numberImages;

		public override void Setup()
		{
			numberImages = transform.GetComponentsInChildren<CustomImage>(includeInactive: true);
			CustomImage[] array = numberImages;
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				int num3 = array.Length;
				if (num + -4 >= num3)
				{
					break;
				}
				if ((uint)(num + -4) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)(num2 + -4L)].color = color;
				CustomImage[] array2 = numberImages;
				if ((uint)(num + -4) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Sprite[] array3 = numberSprites;
				if (array3.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CustomImage customImage = array2[(nint)(num2 + -4L)];
				if (customImage is null)
				{
					throw new global::System.NullReferenceException();
				}
				customImage.sprite = array3[0];
				array = numberImages;
				num++;
				num2++;
			}
			UpdateNumber(0L);
		}

		public override void UpdateNumber(int number)
		{
			UpdateNumber(number);
		}

		public void UpdateNumber(long number)
		{
			CustomImage[] array = numberImages;
			int num = array.Length;
			if (number != 0L)
			{
				if (num + -1 < 0)
				{
					return;
				}
				int num2 = num + -1;
				long num3 = number;
				long num4 = (uint)(num + -1);
				while (true)
				{
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Sprite[] array2 = numberSprites;
					int num5 = array2.Length;
					if ((uint)((num3 % 10L) & 0xFFFFFFFFL) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					CustomImage customImage = array[(nint)num4];
					if (customImage is null)
					{
						throw new global::System.NullReferenceException();
					}
					customImage.sprite = array2[(nint)(num3 % 10L)];
					CustomImage customImage2 = numberImages[(nint)num4];
					global::UnityEngine.Color color = surplusColor;
					global::UnityEngine.Color color2 = this.color;
					customImage2.color = ((num3 != 0L) ? color2 : color);
					int num6;
					bool active;
					if (num3 != 0L)
					{
						num6 = 1;
						active = true;
					}
					else
					{
						float a = surplusColor.a;
						uint num7 = ((!(a <= 0f)) ? 1u : 0u) & 1u;
						active = !(a <= 0f);
						num6 = (int)num7;
					}
					if (num6 != (numberImages[(nint)num4].gameObject.activeSelf ? 1 : 0))
					{
						numberImages[(nint)num4].gameObject.SetActive(active);
					}
					if (num2 + -1 < 0)
					{
						return;
					}
					array = numberImages;
					if (array == null)
					{
						break;
					}
					int num8 = num2 + -1;
					long num9 = num3 / 10L;
					num4 = (uint)(num2 + -1);
					num3 = num9;
					num2 = num8;
				}
				throw new global::System.NullReferenceException();
			}
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Sprite[] array3 = numberSprites;
			if (array3.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			CustomImage customImage3 = array[0];
			if (customImage3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			customImage3.sprite = array3[0];
			numberImages[0].color = this.color;
			if (!numberImages[0].gameObject.activeSelf)
			{
				numberImages[0].gameObject.SetActive(value: true);
			}
			CustomImage[] array4 = numberImages;
			int num10 = 5;
			long num11 = 5L;
			while (true)
			{
				int num12 = array4.Length;
				if (num10 + -4 >= num12)
				{
					return;
				}
				if ((uint)(num10 + -4) >= (uint)num12)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Sprite[] array5 = numberSprites;
				if (array5.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CustomImage customImage4 = array4[(nint)(num11 + -4L)];
				if (customImage4 is null)
				{
					throw new global::System.NullReferenceException();
				}
				customImage4.sprite = array5[0];
				CustomImage[] array6 = numberImages;
				if ((uint)(num10 + -4) >= (uint)array6.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array6[(nint)(num11 + -4L)].color = surplusColor;
				CustomImage[] array7 = numberImages;
				if ((uint)(num10 + -4) >= (uint)array7.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CustomImage customImage5 = array7[(nint)(num11 + -4L)];
				float a2 = surplusColor.a;
				if (!(a2 <= 0f) != customImage5.gameObject.activeSelf)
				{
					CustomImage[] array8 = numberImages;
					if ((uint)(num10 + -4) >= (uint)array8.Length)
					{
						break;
					}
					array8[(nint)(num11 + -4L)].gameObject.SetActive(!(a2 <= 0f));
				}
				array4 = numberImages;
				num10++;
				num11++;
			}
			throw new global::System.IndexOutOfRangeException();
		}
	}
}
