using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;
using uPalette.Generated;

namespace Sekai
{
	public class MusicAchievementsTab : global::UnityEngine.MonoBehaviour
	{
		public global::System.Action<global::Sekai.MusicDifficulty> OnClickCallBack;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic activeImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage corverdImage;

		[global::UnityEngine.SerializeField]
		public global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		public global::Sekai.UI.CustomTextMesh buttonText;

		private bool isOpen;

		private MusicDifficulty difficulty;

		public MusicDifficulty Difficulty
		{
			get
			{
				return difficulty;
			}
			set
			{
				difficulty = value;
			}
		}

		public void Setup(MasterMusicDifficultyModel musicDifficultyModel, bool isOpenValue = false)
		{
			if (musicDifficultyModel != null)
			{
				activeImage.enabled = isOpenValue;
				corverdImage.gameObject.SetActive(!isOpenValue);
				global::Sekai.UI.CustomButton customButton = button;
				isOpen = isOpenValue;
				customButton.onClick.AddListener(ButtonClick);
			}
			else
			{
				button.enabled = false;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Open()
		{
			activeImage.enabled = true;
			corverdImage.gameObject.SetActive(value: false);
			buttonText.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.text_wh);
			isOpen = true;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Close()
		{
			activeImage.enabled = false;
			corverdImage.gameObject.SetActive(value: true);
			buttonText.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.text_dbl);
			isOpen = false;
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		private void ButtonClick()
		{
			global::CP.SystemUtility.SafeCallback(OnClickCallBack, difficulty);
			bool flag = isOpen;
			buttonText.color = PaletteUtility.GetColor(flag ? global::uPalette.Generated.ColorEntry.text_wh : global::uPalette.Generated.ColorEntry.text_dbl);
			if (!isOpen)
			{
				Open();
			}
		}
	}
}
