using JetBrains.Annotations;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DeckTotalPowerView : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public bool IsTotalPowerLimited { get; }

			public string TotalPowerText { get; }

			public ViewData(bool isTotalPowerLimited, string totalPowerText)
			{
				TotalPowerText = totalPowerText;
				IsTotalPowerLimited = isTotalPowerLimited;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _withoutEventLimitRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _withoutEventLimitText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _withEventLimitRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _withEventLimitText;

		public void Setup([global::JetBrains.Annotations.NotNullAttribute] ViewData viewData)
		{
			global::UnityEngine.RectTransform withoutEventLimitRoot = _withoutEventLimitRoot;
			bool isTotalPowerLimited = viewData.IsTotalPowerLimited;
			withoutEventLimitRoot.gameObject.SetActive(!isTotalPowerLimited);
			_withEventLimitRoot.gameObject.SetActive(isTotalPowerLimited);
			string totalPowerText = viewData.TotalPowerText;
			global::Sekai.UI.CustomTextMesh customTextMesh;
			if (isTotalPowerLimited)
			{
				_withEventLimitText.SetText(totalPowerText);
				customTextMesh = _withoutEventLimitText;
			}
			else
			{
				_withoutEventLimitText.SetText(totalPowerText);
				customTextMesh = _withEventLimitText;
			}
			customTextMesh.SetText(string.Empty);
		}

		public void SetEmpty()
		{
			_withoutEventLimitText.SetText(string.Empty);
			_withEventLimitText.SetText(string.Empty);
			_withoutEventLimitRoot.gameObject.SetActive(value: false);
			_withEventLimitRoot.gameObject.SetActive(value: false);
		}
	}
}
