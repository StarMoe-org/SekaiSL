using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ColorfulPassCellContinuousBonusView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh continuousBuyHighTierCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton showRegisterEventButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh showRegisterEventButtonText;

		public void Setup(ColorfulPassCellContinuousBonusViewModel viewModel)
		{
			continuousBuyHighTierCountText.text = viewModel.GetContinuousBuyHighTierCountText();
			if (showRegisterEventButton != null)
			{
				showRegisterEventButton.gameObject.SetActive(value: true);
				showRegisterEventButtonText.SetText(viewModel.GetApplyEventButtonText());
			}
		}

		public void SetOnClickShowRegisterEventButton(global::System.Action action)
		{
			if (showRegisterEventButton != null)
			{
				showRegisterEventButton.RemoveAllAndAddListener(action);
			}
		}
	}
}
