using System;
using CP;
using CP.Extensions;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class InviteCodeInputDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh customInputField;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh placeHolder;

		private bool isExecutingAPI;

		private int campaignId;

		private global::System.Action<global::Sekai.APICore<global::Sekai.UserFriendInvitationCampaignRequest, global::Sekai.UserFriendInvitationCampaignRegisterResponse>> onCallBack;

		private global::System.Action onCancelFriendInviteConfirm;

		public void Setup(int id, global::System.Action<global::Sekai.APICore<global::Sekai.UserFriendInvitationCampaignRequest, global::Sekai.UserFriendInvitationCampaignRegisterResponse>> callBack, string initText = null)
		{
			Initialize(initText);
			string value = WordingManager.Get("MSG_FRIEND_INVITE_INPUT_FIELD");
			placeHolder.SetText(value);
			isExecutingAPI = false;
			campaignId = id;
			onCallBack = callBack;
			onCancelFriendInviteConfirm = () =>
			{
				InviteCodeInputDialog inviteCodeInputDialog = ScreenManager.Instance.InstantiateDialog<InviteCodeInputDialog>(DialogType.InviteCodeInputDialog, DisplayLayerType.Layer_Dialog);
				inviteCodeInputDialog.Setup(campaignId, onCallBack, customInputField.text);
				inviteCodeInputDialog.Open();
			};
		}

		private void Initialize(string initText = null)
		{
			Initialize(DialogSize.Manual, true);
			global::Sekai.UI.CustomInputFieldTextMesh customInputFieldTextMesh = customInputField;
			currentState = DialogState.Initialized;
			customInputFieldTextMesh.onEndEdit.RemoveAllListeners();
			customInputField.onEndEdit.AddListener((string text) =>
			{
				positiveButton.enabled = text.Length > 0;
			});
			bool flag = initText.IsNullOrEmpty();
			if (!flag)
			{
				customInputField.text = initText;
			}
			positiveButton.enabled = !flag;
			positiveButton.RemoveAllAndAddListener(OnClickOK);
			negativeButton.RemoveAllAndAddListener(OnClickCancel);
		}

		protected override void OnClickOK()
		{
			global::Sekai.UI.CustomInputFieldTextMesh customInputFieldTextMesh = customInputField;
			if (customInputFieldTextMesh.text.Length < customInputFieldTextMesh.characterLimit)
			{
				ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("MSG_FRIEND_INVITE_ERROR_INPUT_MIN"));
			}
			else if (!isExecutingAPI)
			{
				ExecuteAPI();
			}
		}

		private void ExecuteAPI()
		{
			string text = customInputField.text;
			if (text.Length <= 0)
			{
				text = placeHolder.text;
			}
			isExecutingAPI = true;
			
			
		}

		private void OnFinishVerifyApi(APICore<UserFriendInvitationCampaignRequest, UserFriendInvitationCampaignResponse> apiCore)
		{
			isExecutingAPI = false;
			string key;
			switch (apiCore.Result.State)
			{
			case APIState.SuccessComplete:
			{
				
				UserFriendInvitationCampaignRequest request = apiCore.Request;
				UserFriendInvitationCampaignResponse response = apiCore.Response;
				
				Close();
				return;
			}
			default:
				key = "MSG_FRIEND_INVITE_REGISTER_FAILURE";
				break;
			case APIState.HttpClientError:
			{
				MasterFriendInvitationCampaign masterFriendInvitationCampaignInSession = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFriendInvitationCampaignInSession();
				key = ((masterFriendInvitationCampaignInSession == null) ? "MSG_FRIEND_INVITE_REGISTER_OUT_OF_TERM" : ((masterFriendInvitationCampaignInSession.id == campaignId) ? ((!TimeUtility.IsWithinCurrentTime(masterFriendInvitationCampaignInSession.startAt, masterFriendInvitationCampaignInSession.progressEndAt)) ? "MSG_FRIEND_INVITE_REGISTER_OUT_OF_TERM" : "MSG_FRIEND_INVITE_REGISTER_CODE_ERROR") : "MSG_FRIEND_INVITE_REGISTER_OUT_OF_TERM"));
				break;
			}
			}
			ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get(key));
		}
	}
}
