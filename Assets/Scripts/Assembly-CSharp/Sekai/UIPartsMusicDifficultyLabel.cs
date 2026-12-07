using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsMusicDifficultyLabel : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsMusicDifficulty _musicDifficulty;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _difficultyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _customMusicScoreIcon;

		public void Setup(MusicDifficulty difficulty, bool showIcon = false)
		{
			_difficultyText.SetText(difficulty.ToString().ToUpper());
			_musicDifficulty.Setup(difficulty);
			if (_customMusicScoreIcon != null)
			{
				_customMusicScoreIcon.gameObject.SetActive(showIcon);
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
