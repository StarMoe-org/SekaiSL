using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class TakingScreenshotSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _cancelButton;

		private global::System.Action _onCancel;

		public void Setup(global::System.Action onCancel)
		{
			_onCancel = onCancel;
			_cancelButton.RemoveAllAndAddListener(OnCancel);
		}

		private void OnCancel()
		{
			_onCancel?.Invoke();
		}
	}
}
