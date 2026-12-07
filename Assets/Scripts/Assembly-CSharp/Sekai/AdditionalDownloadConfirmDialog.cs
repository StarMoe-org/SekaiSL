using System;
using uPalette.Generated;

namespace Sekai
{
	public class AdditionalDownloadConfirmDialog : Common2ButtonDialog
	{
		private bool addBackKeyEvent;

		public void Setup(string size, string messageKey, bool addBackKeyEvent = false)
		{
			messageBodyTextMesh.SetWordingText(messageKey, "<color=" + PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_pk) + ">" + size + "MB</color>");
			this.addBackKeyEvent = addBackKeyEvent;
			if (!addBackKeyEvent)
			{
				return;
			}
			ScreenManager instance = ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Combine(instance.OnExecuteBackKeyProcess, new global::System.Action(OnExecuteBackKeyProcess));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnExecuteBackKeyProcess = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnExecuteBackKeyProcess = null;
			}
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			if (!addBackKeyEvent)
			{
				return;
			}
			ScreenManager instance = ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Remove(instance.OnExecuteBackKeyProcess, new global::System.Action(OnExecuteBackKeyProcess));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnExecuteBackKeyProcess = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnExecuteBackKeyProcess = null;
			}
		}

		protected override void OnClickCancel()
		{
			base.OnClickCancel();
			if (!addBackKeyEvent)
			{
				return;
			}
			ScreenManager instance = ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Remove(instance.OnExecuteBackKeyProcess, new global::System.Action(OnExecuteBackKeyProcess));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnExecuteBackKeyProcess = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnExecuteBackKeyProcess = null;
			}
		}

		private void OnExecuteBackKeyProcess()
		{
			OnClickCancel();
		}
	}
}
