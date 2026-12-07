using System;

namespace Sekai
{
	public class MusicVideoPoseDialog : CommonMultiButtonDialog
	{
		private global::System.Action onCloseExternal;

		public void SetOnCloseExternal(global::System.Action action)
		{
			global::System.Delegate obj = global::System.Delegate.Combine(onCloseExternal, action);
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				onCloseExternal = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onCloseExternal = null;
			}
		}

		protected override void OnCloseExternal()
		{
			onCloseExternal?.Invoke();
			base.OnCloseExternal();
		}

		protected override void OnHardwareBackKeyProcess()
		{
		}
	}
}
