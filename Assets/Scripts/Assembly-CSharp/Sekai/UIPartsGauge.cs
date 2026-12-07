using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsGauge : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage fillImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage gaugeImage;

		public float Progress => fillImage.fillAmount;

		public virtual void Setup(int now, int max)
		{
			Setup((float)now, (float)max);
		}

		public virtual void Setup(float now, float max)
		{
			if (max != 0f)
			{
				fillImage.fillAmount = now / max;
			}
		}

		public virtual void Setup(float progress)
		{
			global::Sekai.UI.CustomImage customImage = fillImage;
			float fillAmount;
			if (!(progress < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(progress);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				fillAmount = ((progress == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(progress < num)) ? num : progress))))));
			}
			else
			{
				fillAmount = 0f;
			}
			customImage.fillAmount = fillAmount;
		}

		public virtual void ChangeGaugeColor(global::UnityEngine.Color color)
		{
			if (gaugeImage == null)
			{
				global::UnityEngine.Debug.LogError("gaugeImage is null. can not change gauge color", this);
			}
			else
			{
				gaugeImage.color = color;
			}
		}
	}
}
