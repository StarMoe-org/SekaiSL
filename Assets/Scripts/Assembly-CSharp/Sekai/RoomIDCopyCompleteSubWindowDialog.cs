using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class RoomIDCopyCompleteSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh roomId;

		public static RoomIDCopyCompleteSubWindowDialog Create(global::System.Action onClose = null)
		{
			return ScreenManager.Instance.ShowSubWindowDialog<RoomIDCopyCompleteSubWindowDialog>(WordingManager.Get("MSG_COPY_COMPLETE_ROOM_ID"), onClose, allowCloseExternal: true, DialogType.RoomIDCopyCompleteSubWindowDialog);
		}

		public void Setup(string id)
		{
			roomId.SetText(id);
		}
	}
}
