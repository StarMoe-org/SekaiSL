using UnityEngine;

namespace Sekai
{
	public class UIPartsMVIconGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _label3dMvObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _label2dMvObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _labelOriginalMvObj;

		public void Setup(MasterMusicAllModel musicAll)
		{
			bool active = MusicUtility.HasMusicCategoryOf(musicAll, MusicCategory.mv);
			bool active2 = MusicUtility.HasAny2DMV(musicAll);
			bool active3 = MusicUtility.HasMusicCategoryOf(musicAll, MusicCategory.original);
			_label3dMvObj.SetActive(active);
			_label2dMvObj.SetActive(active2);
			_labelOriginalMvObj.SetActive(active3);
		}

		public void Setup(MasterMusicAllModel musicAll, int musicVocalId)
		{
			int id = musicAll.Music.Id;
			bool active = MusicUtility.HasCommonMusicCategory(id, MusicCategory.mv);
			bool active2 = MusicUtility.HasWatchable2DMv(id, musicVocalId);
			bool active3 = MusicUtility.HasCommonMusicCategory(id, MusicCategory.original);
			_label3dMvObj.SetActive(active);
			_label2dMvObj.SetActive(active2);
			_labelOriginalMvObj.SetActive(active3);
		}
	}
}
