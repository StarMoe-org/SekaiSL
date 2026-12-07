using System.Text;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsMusicDifficultyClearStatus : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _clearStatusRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _clearStatusImage;

		public void Setup(MasterMusicAll musicAll, UserMusicResult musicResult)
		{
			SetClearStatusImage(musicResult.MusicDifficulty, musicAll.ExistDifficulty(musicResult.MusicDifficulty), (MusicClearStatus)musicResult.ClearStatus);
		}

		public void Setup(MasterMusicAll musicAll, MusicDifficulty musicDifficulty, MusicClearStatus clearStatus)
		{
			SetClearStatusImage(musicDifficulty, musicAll.ExistDifficulty(musicDifficulty), clearStatus);
		}

		public void Setup(MusicDifficulty musicDifficulty, MusicClearStatus clearStatus)
		{
			SetClearStatusImage(musicDifficulty, existsDifficulty: true, clearStatus);
		}

		internal void SetClearStatusImage(MusicDifficulty musicDifficulty, bool existsDifficulty, MusicClearStatus clearStatus)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder("icon_");
			if (musicDifficulty.IsAppend())
			{
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append("append_");
			}
			global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append((!existsDifficulty || (uint)(clearStatus + -1) > 3u) ? "disable" : ((clearStatus + -1) switch
			{
				MusicClearStatus.FullCombo => "allPerfect", 
				MusicClearStatus.Clear => "fullCombo", 
				MusicClearStatus.NotClear => "clear", 
				_ => "notClear", 
			}));
			_clearStatusImage.SpriteName = stringBuilder.ToString();
		}

		public void Show()
		{
			_clearStatusRoot.gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			_clearStatusRoot.gameObject.SetActive(value: false);
		}
	}
}
