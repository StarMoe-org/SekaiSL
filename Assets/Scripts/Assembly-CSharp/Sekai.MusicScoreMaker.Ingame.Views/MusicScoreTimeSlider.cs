using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreTimeSlider : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomSlider _slider;

		private long _cachedMaxTicks = -1L;

		public void Setup()
		{
			SetupPlaySpeedSlider();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent>(UpdateTimelineSliderValueWithoutNotify);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent>(OnPlayMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent>(OnPauseMusic);
		}

		public void Dispose()
		{
			_slider.RemoveAllListeners();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent>(UpdateTimelineSliderValueWithoutNotify);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent>(OnPlayMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent>(OnPauseMusic);
		}

		private void SetupPlaySpeedSlider()
		{
			_slider.wholeNumbers = false;
			long musicScoreTicksMax = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreTicksMax();
			_slider.maxValue = musicScoreTicksMax;
			global::Sekai.UI.CustomSlider slider = _slider;
			if (slider.maxValue < 0f)
			{
				slider.maxValue = 0f;
				slider = _slider;
			}
			slider.minValue = 0f;
			UpdateTimelineSliderValueWithoutNotify();
			_slider.RemoveAllAndAddListener(OnChangeSliderValue);
		}

		private void UpdateTimelineSliderValueWithoutNotify(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent value = null)
		{
			long focusTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks();
			_slider.SetValueWithoutNotify(focusTicks);
		}

		public void UpdateView()
		{
			long musicScoreTicksMax = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreTicksMax();
			long cachedMaxTicks = _cachedMaxTicks;
			if (cachedMaxTicks != musicScoreTicksMax || cachedMaxTicks + 1L == 0L)
			{
				global::Sekai.UI.CustomSlider slider = _slider;
				_cachedMaxTicks = musicScoreTicksMax;
				slider.RemoveAllListeners();
				_slider.maxValue = musicScoreTicksMax;
				global::Sekai.UI.CustomSlider slider2 = _slider;
				if (slider2.maxValue < 1f)
				{
					slider2.maxValue = 1f;
					slider2 = _slider;
				}
				slider2.RemoveAllAndAddListener(OnChangeSliderValue);
			}
		}

		private void OnChangeSliderValue(float value)
		{
			long focusTicks;
			if (value == float.PositiveInfinity)
			{
				focusTicks = long.MinValue;
			}
			else
			{
				focusTicks = ((value != value) ? 0L : ((!(value < 9.223372E+18f)) ? long.MaxValue : ((value > -9.223372E+18f) ? ((long)value) : long.MinValue)));
			}
			global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(focusTicks);
		}

		private void OnPlayMusic(global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent evt)
		{
			_slider.interactable = false;
		}

		private void OnPauseMusic(global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent evt)
		{
			_slider.interactable = true;
		}
	}
}
