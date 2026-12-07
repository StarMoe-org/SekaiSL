using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DefaultMusicSelectDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton sekaiButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton originalButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject checkMark;

		private DefaultMusicType defaultMusic;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
			base.Open();
			sekaiButton.onClick.RemoveAllListeners();
			sekaiButton.onClick.AddListener(OnClickSekaiButton);
			originalButton.onClick.RemoveAllListeners();
			originalButton.onClick.AddListener(OnClickOriginalButton);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			currentState = DialogState.PlayCloseAnimation;
			CloseAnimation();
			SaveLocalStrage();
		}

		private void SaveLocalStrage()
		{
			ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.DefaultMusicVer = (int)defaultMusic;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}

		private void OnClickSekaiButton()
		{
			global::Sekai.UI.CustomButton customButton = sekaiButton;
			defaultMusic = DefaultMusicType.sekai;
			SetCheckMark(customButton.transform);
			
		}

		private void OnClickOriginalButton()
		{
			global::Sekai.UI.CustomButton customButton = originalButton;
			defaultMusic = DefaultMusicType.original_music;
			SetCheckMark(customButton.transform);
			
		}

		private void SetCheckMark(global::UnityEngine.Transform parent)
		{
			global::UnityEngine.Vector3 localPosition = checkMark.transform.localPosition;
			checkMark.transform.SetParent(parent);
			checkMark.transform.localPosition = localPosition;
			checkMark.transform.localScale = global::UnityEngine.Vector3.one;
		}
	}
}
