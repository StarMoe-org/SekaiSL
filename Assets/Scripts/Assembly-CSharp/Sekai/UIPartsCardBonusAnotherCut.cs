using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsCardBonusAnotherCut : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemNamePrefix;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh musicTitleText;

		[global::UnityEngine.SerializeField]
		private UIPartsItemThumbnail thumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton infoButton;

		public void Setup(MasterAnother3dmvCutIn masterAnother3dmvCutIn, string fullName, global::System.Action<global::Sekai.MasterAnother3dmvCutIn> onClickAnotherCut)
		{
			infoButton.RemoveAllAndAddListener(() =>
			{
				onClickAnotherCut?.Invoke(masterAnother3dmvCutIn);
			});
			MasterMusicAllModel masterMusicAllModel = new MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterAnother3dmvCutIn.musicId));
			UserResource userResource = new UserResource(masterAnother3dmvCutIn.id, "another_cut_in", 1, 1);
			thumbnail.Setup(userResource);
			string text = masterMusicAllModel.Music.Title;
			int length = text.Length;
			if (length >= 19)
			{
				string text2 = text.Remove(17, length + -17);
				text = text2.Insert(text2.Length, "…");
			}
			itemNamePrefix.text = WordingManager.GetFormat("WORD_BONUS_DETAIL_ANOTHER_CUT_TITLE_PREFIX", fullName);
			global::Sekai.UI.CustomTextMesh customTextMesh = musicTitleText;
			object[] array = new object[1];
			if (text != null)
			{
				array[0] = text;
				customTextMesh.text = WordingManager.GetFormat("WORD_BONUS_DETAIL_ANOTHER_CUT_TITLE", array);
			}
			else
			{
				array[0] = text;
				customTextMesh.text = WordingManager.GetFormat("WORD_BONUS_DETAIL_ANOTHER_CUT_TITLE", array);
			}
		}
	}
}
