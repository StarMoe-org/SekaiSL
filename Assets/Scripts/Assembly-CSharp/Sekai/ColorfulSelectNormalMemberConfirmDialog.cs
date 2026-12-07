using System.Collections.Generic;
using CP;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class ColorfulSelectNormalMemberConfirmDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.GridLayoutGroup thumbnailRootLayout;

		[global::UnityEngine.SerializeField]
		private int thumbnailNumMaxCount;

		

		public void Setup(global::System.Collections.Generic.List<global::Sekai.MasterGachaDetail> gachaDetails)
		{
			if (gachaDetails.Count > thumbnailNumMaxCount)
			{
				thumbnailRootLayout.childAlignment = global::UnityEngine.TextAnchor.UpperLeft;
			}
			foreach (MasterGachaDetail gachaDetail in gachaDetails)
			{
				
				
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(gachaDetail.cardId) != null)
				{
					
				}
				
			}
		}
	}
}
