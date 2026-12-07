using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsMusicDifficultyPlayLevel : UIPartsMusicDifficulty
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _defaultPlayLevelText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _appendPlayLevelText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _difficultyText;

		public void Setup(MasterMusicDifficultyModel musicDifficultyModel)
		{
			Setup(musicDifficultyModel.MusicDifficulty, musicDifficultyModel.PlayLevel);
		}

		public void Setup(MusicDifficulty musicDifficulty, int playLevel)
		{
			Setup(musicDifficulty);
			global::Sekai.UI.CustomTextMesh customTextMesh;
			if (musicDifficulty.IsAppend())
			{
				_appendPlayLevelText.SetText(((int)playLevel).ToString());
				_appendPlayLevelText.SetActive(value: true);
				customTextMesh = _defaultPlayLevelText;
			}
			else
			{
				_defaultPlayLevelText.SetText(((int)playLevel).ToString());
				_defaultPlayLevelText.SetActive(value: true);
				customTextMesh = _appendPlayLevelText;
			}
			customTextMesh.SetActive(value: false);
			if (_difficultyText != null)
			{
				_difficultyText.SetText(musicDifficulty.ToString().ToUpper());
			}
		}

		public override void Show()
		{
			base.Show();
			if ((bool)_difficultyText)
			{
				_difficultyText.Show();
			}
		}

		public override void Hide()
		{
			base.Hide();
			if ((bool)_difficultyText)
			{
				_difficultyText.Hide();
			}
		}
	}
}
