using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;





using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class PrivateRoomCreateDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText roomIdText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText descriptionText;

		public global::System.Action OnJoinReservedRoomAction;

		private int privateRoomNumber;

		private Common1ButtonDialog connectingDialog;

		private global::System.Collections.Generic.List<global::Sekai.MasterMultiLiveLobby> roomList;

		

		

		private MasterMultiLiveLobby lobbyMaster;

		

		private void OnCancelConnectDialog()
		{
			
			CloseConnectingDialog();
			Close();
		}

		private void CloseConnectingDialog()
		{
			if (connectingDialog != null)
			{
				connectingDialog.Close();
				connectingDialog = null;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		protected override void OnClickOK()
		{
			
			ShowConnectingDialog();
		}

		private void ShowConnectingDialog()
		{
			connectingDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "MSG_MATCHING_CONNECTING", "MSG_MATCHING_CREATE_ROOM", "WORD_CANCEL", OnCancelConnectDialog);
		}

		protected override void OnClickCancel()
		{
			
			
			base.OnClickCancel();
		}

		private void OnJoinRoom()
		{
			CloseConnectingDialog();
			base.OnClickOK();
			OnJoinReservedRoomAction?.Invoke();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCopy()
		{
			RoomIDCopyCompleteSubWindowDialog roomIDCopyCompleteSubWindowDialog = RoomIDCopyCompleteSubWindowDialog.Create();
			global::UnityEngine.GUIUtility.systemCopyBuffer = roomIdText.text;
			roomIDCopyCompleteSubWindowDialog.Setup(roomIdText.text);
		}

		

		private void OnSuccessReserveRoom()
		{
			if (!global::CP.GameObjectUtility.IsNull(connectingDialog))
			{
				connectingDialog.Close();
			}
			if (!(this == null))
			{
				
				
				base.Open();
			}
		}

		

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			try
			{
				if (gameObject != null)
				{
					base.Close();
				}
			}
			catch (global::System.Exception)
			{
			}
		}
	}
}
