using UnityEngine;

namespace Sekai.UI
{
	public class CustomTextNumberView : NumberViewBase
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
		private int digit;

		[global::UnityEngine.SerializeField]
		private CustomText numberText;

		public string Format { get; set; } = string.Empty;

		public override void Setup()
		{
			UpdateNumber(0);
		}

		public override void UpdateNumber(int number)
		{
			int num3;
			if (number != 0)
			{
				int num = number;
				int num2 = 0;
				while ((uint)(num + 9) > 18u)
				{
					num = (int)(((long)((ulong)(num * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(num * 1717986919L) >> 63);
					num2++;
				}
				num3 = num2 + 1;
			}
			else
			{
				num3 = 1;
			}
			string text2;
			if (!(surplusColor.a <= 0f))
			{
				int num4 = digit;
				string text = ((num4 < num3 || num4 - num3 == 0) ? string.Empty : string.Format("{0:D" + ((num4 >= num3) ? (num4 - num3) : 0) + "}", 0));
				object[] array = new object[4]
				{
					global::Sekai.ColorUtility.ToColorCode(surplusColor),
					text,
					global::Sekai.ColorUtility.ToColorCode(color),
					null
				};
				object obj = number;
				if (obj != null)
				{
					array[3] = obj;
					text2 = string.Format("<color={0}>{1}</color><color={2}>{3}</color>", array);
				}
				else
				{
					array[3] = obj;
					text2 = string.Format("<color={0}>{1}</color><color={2}>{3}</color>", array);
				}
			}
			else
			{
				text2 = ((int)number).ToString();
			}
			bool flag = Format == string.Empty;
			CustomText customText = numberText;
			if (flag)
			{
				customText.text = text2;
			}
			else
			{
				customText.text = string.Format(Format, text2);
			}
		}
	}
}
