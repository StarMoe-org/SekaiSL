using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MainButtonContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton decideButton;

		public global::System.Action OnClickDecide;

		public void Setup(MasterMusicAll musicAll, MusicDifficulty difficulty)
		{
			decideButton.RemoveAllAndAddListener(() =>
			{
				OnClickDecide?.Invoke();
			});
			SetMusicData(musicAll, difficulty);
		}

		public void SetMusicData(MasterMusicAll musicAll, MusicDifficulty difficulty)
		{
			if (musicAll != null)
			{
				bool flag = MusicUtility.HasSpecifiedMusic(musicAll.id);
				decideButton.enabled = flag;
			}
		}

		public void ChangeEnableDecideButton(bool enable)
		{
			decideButton.enabled = enable;
		}
	}
}
