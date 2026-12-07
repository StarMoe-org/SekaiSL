using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class OptionVolumeSetting : global::UnityEngine.MonoBehaviour
	{
		private enum SoundType
		{
			None,
			SE,
			Voice,
			InGameSE,
			InGameVoice
		}

		private const int VOLUME_MIN = 0;

		private const int VOLUME_MAX = 100;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect scrollRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost liveBgmUIPartsSelectCost;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost liveSeUIPartsSelectCost;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost liveVoiceUIPartsSelectCost;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost systemBgmUIPartsSelectCost;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost systemSeUIPartsSelectCost;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost systemVoiceUIPartsSelectCost;

		private ApplicationLocalSettings settings;

		private uint? playingSEId;

		private uint? playingVoiceId;

		private global::CP.DelayCall delayEvent;

		public void Setup(ApplicationLocalSettings settings)
		{
			this.settings = settings;
			scrollRect.content.anchoredPosition = global::UnityEngine.Vector2.zero;
			if (settings.LiveVolume == null)
			{
				settings.LiveVolume = settings.SetupLiveVolume();
			}
			if (settings.SystemVolume == null)
			{
				settings.SystemVolume = settings.SetupSystemVolume();
			}
			SetupObject(liveBgmUIPartsSelectCost, settings.LiveVolume.Bgm);
			SetupObject(liveSeUIPartsSelectCost, settings.LiveVolume.Se, "SE_VOLCHANGE_SE_INGAME", SoundType.InGameSE);
			SetupObject(liveVoiceUIPartsSelectCost, settings.LiveVolume.Voice, "SE_VOLCHANGE_VOX_INGAME", SoundType.InGameVoice);
			SetupObject(systemBgmUIPartsSelectCost, settings.SystemVolume.Bgm);
			SetupObject(systemSeUIPartsSelectCost, settings.SystemVolume.Se, "SE_VOLCHANGE_SE_UI", SoundType.SE);
			SetupObject(systemVoiceUIPartsSelectCost, settings.SystemVolume.Voice, "SE_VOLCHANGE_VOX_SCENARIO", SoundType.Voice);
		}

		private void SetupObject(global::Sekai.UI.UIPartsSelectCost selectCost, float value, string sound = null, SoundType soundType = SoundType.None)
		{
			global::System.Action<int> onChangeSelectedItem = (int x) =>
			{
				OptionVolumeSetting optionVolumeSetting = this;
				global::CP.DelayCall delayCall = optionVolumeSetting.delayEvent;
				if (delayCall != null)
				{
					delayCall.Kill();
					delayEvent = null;
					optionVolumeSetting = this;
				}
				optionVolumeSetting.delayEvent = new global::CP.DelayCall(0.15f, () =>
				{
					if (sound != null)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoiceAll();
						SoundType soundType2 = soundType;
						if ((uint)(soundType2 + -1) <= 3u)
						{
							switch (soundType2 + -1)
							{
							case SoundType.InGameSE:
							{
								SoundManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
								instance2.PlayVoiceFixedVolume(sound, (float)x * 0.01f);
								break;
							}
							case SoundType.Voice:
							{
								SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
								instance.SamplePlaySE(sound, (float)x * 0.01f);
								break;
							}
							case SoundType.SE:
								global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(sound);
								break;
							default:
								global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(sound);
								break;
							}
						}
					}
				});
				delayEvent.Start();
				UpdateVolume();
			};
			int selectedNum;
			if (value * 100f == float.PositiveInfinity)
			{
				selectedNum = int.MinValue;
			}
			else
			{
				float num = value * 100f;
				selectedNum = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			selectCost.Setup(new global::Sekai.UI.UIPartsSelectCost.ViewData(selectedNum, 0, 100, onChangeSelectedItem, isPlaySliderSe: false));
		}

		private void UpdateVolume()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.SetupVolume(1f, (float)systemBgmUIPartsSelectCost.SliderValue * 0.01f, (float)systemSeUIPartsSelectCost.SliderValue * 0.01f, (float)systemVoiceUIPartsSelectCost.SliderValue * 0.01f);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.BGMPlayer.UpdateAll();
		}

		public void UpdateLoacalData()
		{
			ApplicationLocalSettings applicationLocalSettings = settings;
			if (applicationLocalSettings != null)
			{
				global::Sekai.UI.UIPartsSelectCost uIPartsSelectCost = liveBgmUIPartsSelectCost;
				applicationLocalSettings.LiveVolume.Bgm = (float)uIPartsSelectCost.SliderValue * 0.01f;
				ApplicationLocalSettings applicationLocalSettings2 = settings;
				global::Sekai.UI.UIPartsSelectCost uIPartsSelectCost2 = liveSeUIPartsSelectCost;
				applicationLocalSettings2.LiveVolume.Se = (float)uIPartsSelectCost2.SliderValue * 0.01f;
				ApplicationLocalSettings applicationLocalSettings3 = settings;
				global::Sekai.UI.UIPartsSelectCost uIPartsSelectCost3 = liveVoiceUIPartsSelectCost;
				applicationLocalSettings3.LiveVolume.Voice = (float)uIPartsSelectCost3.SliderValue * 0.01f;
				ApplicationLocalSettings applicationLocalSettings4 = settings;
				global::Sekai.UI.UIPartsSelectCost uIPartsSelectCost4 = systemBgmUIPartsSelectCost;
				applicationLocalSettings4.SystemVolume.Bgm = (float)uIPartsSelectCost4.SliderValue * 0.01f;
				ApplicationLocalSettings applicationLocalSettings5 = settings;
				global::Sekai.UI.UIPartsSelectCost uIPartsSelectCost5 = systemSeUIPartsSelectCost;
				applicationLocalSettings5.SystemVolume.Se = (float)uIPartsSelectCost5.SliderValue * 0.01f;
				ApplicationLocalSettings applicationLocalSettings6 = settings;
				global::Sekai.UI.UIPartsSelectCost uIPartsSelectCost6 = systemVoiceUIPartsSelectCost;
				applicationLocalSettings6.SystemVolume.Voice = (float)uIPartsSelectCost6.SliderValue * 0.01f;
			}
		}

		private float GetObjectValue(global::Sekai.UI.CustomSlider slider)
		{
			return slider.normalizedValue;
		}
	}
}
