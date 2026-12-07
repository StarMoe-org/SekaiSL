using Sekai.Live;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class LiveNoteSpeedDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsNumericSelector _noteSpeed;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle skipCheck;

		[global::UnityEngine.SerializeField]
		private LiveNotesPreview preview;

		public void Setup()
		{
			LiveSettingData liveSettingData = LiveSettingData.LoadFromStorage();
			_noteSpeed.Setup(liveSettingData.NoteSpeed, 1, 12, global::Sekai.Live.LiveConfig.VariationValues[0], string.Empty, "F2", OnUpdateSpeedValue);
			skipCheck.isOn = false;
			preview.gameObject.SetActive(value: true);
			preview.Setup();
		}

		private void OnUpdateSpeedValue()
		{
			UIPartsNumericSelector noteSpeed = _noteSpeed;
			preview.NoteSpeed = noteSpeed.Value;
		}

		protected override void OnClickOK()
		{
			if (skipCheck.isOn)
			{
				ApplicationLocalSettings applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
				applicationLocalSettings.ShowNoteSpeedDialog = false;
				ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			}
			LiveSettingData liveSettingData = LiveSettingData.LoadFromStorage();
			liveSettingData.NoteSpeed = _noteSpeed.Value;
			LiveSettingData.SaveToStorage(liveSettingData);
			preview.gameObject.SetActive(value: false);
			base.OnClickOK();
		}

		protected override void OnClickCancel()
		{
			base.OnClickCancel();
			preview.gameObject.SetActive(value: false);
		}
	}
}
