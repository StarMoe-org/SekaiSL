using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DifficultyFinalConfirmContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh difficultyNameText;

		[global::UnityEngine.SerializeField]
		private UIPartsMusicDifficultyPlayLevel musicDifficultyPlayLevel;

		public void SetUp(MasterMusicDifficulty masterMusicDifficulty)
		{
			musicDifficultyPlayLevel.Setup(masterMusicDifficulty.MusicDifficulty, masterMusicDifficulty.playLevel);
			string musicDifficulty = masterMusicDifficulty.musicDifficulty;
			difficultyNameText.SetText(musicDifficulty.ToUpper());
			difficultyNameText.color = ColorUtility.GetDifficultyColor(masterMusicDifficulty.MusicDifficulty);
		}
	}
}
