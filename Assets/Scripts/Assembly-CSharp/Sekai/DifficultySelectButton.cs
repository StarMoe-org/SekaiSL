using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DifficultySelectButton : DifficultySelectButtonBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage difficultyImage;

		private string DifficultyImageOnSpriteName => "btn_difficulty_" + Difficulty.ToString() + "_on";

		private string DifficultyImageOffSpriteName => "btn_difficulty_" + Difficulty.ToString() + "_off";

		protected override void OnSetupView(bool isEnabledSelectedDisplay)
		{
			SetupDifficultyImage(isEnabledSelectedDisplay);
		}

		public override void SetupEmpty(bool isSelected, global::System.Action<global::Sekai.MusicDifficulty, bool> onClickMethod, bool isSelectable = true)
		{
			base.SetupEmpty(isSelected, onClickMethod, isSelectable);
			SetupDifficultyImage(isSelected);
		}

		private void SetupDifficultyImage(bool isSelected)
		{
			difficultyImage.SpriteName = ((!isSelected) ? DifficultyImageOffSpriteName : DifficultyImageOnSpriteName);
			difficultyImage.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
		}

		public override void Disable()
		{
			base.Disable();
			difficultyImage.SpriteName = DifficultyImageOffSpriteName;
		}
	}
}
