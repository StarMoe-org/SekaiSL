using System;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ReconnectSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton cancelButton;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(bool enableCancel = true, global::System.Action onClose = null)
		{
			cancelButton.gameObject.SetActive(value: false);
			cancelButton.transform.parent.gameObject.SetActive(enableCancel);
			global::System.Action action = onClose;
			if (action == null)
			{
				action = Close;
			}
			cancelButton.RemoveAllAndAddListener(action);
			if (enableCancel)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(3000, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy());
				if (cancelButton != null)
				{
					cancelButton.gameObject.SetActive(value: true);
				}
			}
		}
	}
}
