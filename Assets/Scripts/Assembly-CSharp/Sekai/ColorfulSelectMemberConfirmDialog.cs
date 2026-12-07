using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ColorfulSelectMemberConfirmDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform thumbnailRoot;

		

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh alertText;

		public void Setup(global::System.Collections.Generic.List<global::Sekai.MasterGachaDetail> gachaDetails, bool isNeedObtainedAlert, bool isShowAlert = true)
		{
			foreach (MasterGachaDetail gachaDetail in gachaDetails)
			{
				
				
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(gachaDetail.cardId) != null)
				{
					
				}
				
			}
			messageBodyTextMesh.SetWordingKey((!isNeedObtainedAlert) ? "MSG_WISH_LIST_SELECT_END_CONFIRM" : "MSG_MEMBER_DUPLICATE_CONFIRM");
			global::UnityEngine.GameObject gameObject = alertText.gameObject;
			if (gameObject is null)
			{
				throw new global::System.NullReferenceException();
			}
			gameObject.SetActive(isNeedObtainedAlert || isShowAlert);
			alertText.SetWordingKey((!isNeedObtainedAlert) ? "MSG_WISH_LIST_SELECT_MEMBER_NOT_CHANGE_ALERT" : "MSG_MEMBER_DUPLICATE_CONFIRM_TIPS");
		}
	}
}
