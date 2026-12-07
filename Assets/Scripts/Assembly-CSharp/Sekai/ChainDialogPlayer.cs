using System;
using System.Collections.Generic;
using CP;

namespace Sekai
{
	public class ChainDialogPlayer
	{
		public enum PlayStatus
		{
			Ready,
			Initialize,
			Play
		}

		private global::System.Collections.Generic.List<global::Sekai.DialogBase> queue;

		public int DialogCount => queue.Count;

		public global::System.Action OnFinished { get; private set; }

		public global::System.Func<global::Sekai.DialogBase, bool> OnChangeDialog { get; private set; }

		public PlayStatus Status { get; private set; }

		public DialogBase CurrentDialog { get; set; }

		public ChainDialogPlayer()
		{
			Status = PlayStatus.Ready;
			queue = new global::System.Collections.Generic.List<global::Sekai.DialogBase>();
		}

		public void Initialize()
		{
			global::System.Collections.Generic.List<global::Sekai.DialogBase> list = queue;
			int count = list.Count;
			list.Clear();
			Status = PlayStatus.Initialize;
		}

		public void Play(global::System.Func<global::Sekai.DialogBase, bool> onChange, global::System.Action onFinish)
		{
			OnFinished = onFinish;
			OnChangeDialog = onChange;
			DequeueDialogQueue();
			Status = PlayStatus.Play;
		}

		private void EnqueueDialogQueue(DialogBase dialog)
		{
			queue.Add(dialog);
			dialog.OnClose += () =>
			{
				DequeueDialogQueue();
			};
		}

		private void DequeueDialogQueue()
		{
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.DialogBase> list = queue;
				if (list.Count <= 0)
				{
					break;
				}
				DialogBase dialogBase = list[0];
				queue.RemoveAt(0);
				CurrentDialog = dialogBase;
				global::System.Func<global::Sekai.DialogBase, bool> func = OnChangeDialog;
				if (func != null)
				{
					if (!func(CurrentDialog))
					{
						continue;
					}
					dialogBase.OpenFromChain();
					return;
				}
				dialogBase.OpenFromChain();
				return;
			}
			global::System.Action action = OnFinished;
			Status = PlayStatus.Ready;
			global::CP.SystemUtility.SafeCallback(action);
			CurrentDialog = null;
		}

		public T Chain1ButtonDialog<T>(DialogType dialogType, string titleKey, string messageBodyKey, string okButtonLabelKey, global::System.Action onClickOK, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true) where T : Common1ButtonDialog
		{
			T val = ScreenManager.Instance.InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				val.Initialize(titleKey, messageBodyKey, okButtonLabelKey, onClickOK, dialogSize, allowCloseExternal);
				val.IsChain = true;
				EnqueueDialogQueue(val);
			}
			return val;
		}

		public T Chain1ButtonDialog<T>(DialogType dialogType, global::System.Action onClickOK, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true) where T : Common1ButtonDialog
		{
			T val = ScreenManager.Instance.InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				string empty = string.Empty;
				val.Initialize(empty, empty, empty, onClickOK, dialogSize, allowCloseExternal);
				val.IsChain = true;
				EnqueueDialogQueue(val);
			}
			return val;
		}

		public T ChainSubWindowDialog<T>(string messageBody = null, global::System.Action onClose = null, bool allowCloseExternal = true, DialogType dialogType = DialogType.SubWindowDialog, DisplayLayerType layerType = DisplayLayerType.Layer_Dialog) where T : SubWindowDialog
		{
			T val = ScreenManager.Instance.InstantiateDialog<T>(dialogType, layerType);
			if (val == null)
			{
				val = null;
			}
			else
			{
				val.Initialize(messageBody, onClose, allowCloseExternal);
				val.IsChain = true;
				EnqueueDialogQueue(val);
			}
			return val;
		}
	}
}
