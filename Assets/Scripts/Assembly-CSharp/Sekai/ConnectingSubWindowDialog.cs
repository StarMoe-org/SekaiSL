using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ConnectingSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton cancelButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject totalPowerRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh totalPowerText;

		public static ConnectingSubWindowDialog Create(string messageBody = "", global::System.Action onClose = null)
		{
			return ScreenManager.Instance.ShowSubWindowDialog<ConnectingSubWindowDialog>(messageBody, onClose, allowCloseExternal: false, DialogType.ConnectingSubWindowDialog, DisplayLayerType.Layer_Overlay);
		}

		public void Setup(global::System.Action onClickCancel)
		{
			cancelButton.gameObject.SetActive(onClickCancel != null);
			cancelButton.RemoveAllAndAddListener(onClickCancel);
			totalPowerRoot.SetActive(value: false);
		}

		public void Setup(global::System.Action onClickCancel, int totalPower)
		{
			cancelButton.RemoveAllAndAddListener(onClickCancel);
			totalPowerRoot.SetActive(value: true);
			totalPowerText.SetText(((int)totalPower).ToString());
		}
	}
}
