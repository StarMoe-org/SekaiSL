using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsCommonEventBonusValue : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CustomTextMesh _pointBonusRateText;

		public void Setup(decimal? pointBonusRate)
		{
			decimal num = decimal.Floor(pointBonusRate.GetValueOrDefault());
			CustomTextMesh pointBonusRateText = _pointBonusRateText;
			object[] array = new object[1];
			object obj = num;
			if (obj != null)
			{
				array[0] = obj;
				pointBonusRateText.text = global::Sekai.WordingManager.GetFormat("WORD_PERCENT_VALUE", array);
			}
			else
			{
				array[0] = obj;
				pointBonusRateText.text = global::Sekai.WordingManager.GetFormat("WORD_PERCENT_VALUE", array);
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
