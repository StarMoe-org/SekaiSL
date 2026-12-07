using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class Another3dmvCutInDetailDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader jacketTextureLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh jacketNameText;

		public void Setup(MasterAnother3dmvCutIn masterAnother3dmvCutIn)
		{
			MasterMusicAllModel masterMusicAllModel = new MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterAnother3dmvCutIn.musicId));
			(string, string) jacketResourceInfo = MusicUtility.GetJacketResourceInfo(masterMusicAllModel);
			jacketTextureLoader.LoadAsync(ctx: this.GetCancellationTokenOnDestroy(), assetBundleName: jacketResourceInfo.Item1, targetFile: jacketResourceInfo.Item2).Forget();
			global::Sekai.UI.CustomTextMesh customTextMesh = jacketNameText;
			object[] array = new object[1];
			string title = masterMusicAllModel.MasterMusicAll.music.title;
			if (title != null)
			{
				array[0] = title;
				customTextMesh.text = WordingManager.GetFormat("WORD_ANOTHER_3DMV_CUTIN_DETAIL_DIALOG_MUSIC", array);
			}
			else
			{
				array[0] = title;
				customTextMesh.text = WordingManager.GetFormat("WORD_ANOTHER_3DMV_CUTIN_DETAIL_DIALOG_MUSIC", array);
			}
		}
	}
}
