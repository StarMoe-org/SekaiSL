using System;
using CP;
using ReSekai.Decompiler;
using Sekai.Extensions;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicControllerView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _playButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _playImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _stopImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh timeText;

		private void Awake()
		{
			Setup();
		}

		private void OnDestroy()
		{
			_playButton.RemoveAllListeners();
			DisposeEventDispatcher();
		}

		private void Setup()
		{
			_playImage.SetActive(active: true);
			_stopImage.SetActive(active: false);
			_playButton.RemoveAllAndAddListener(SetPlayButtonImage);
			UpdateMusicTimeText(0f);
			SetupEventDispatcher();
		}

		private void SetPlayButtonImage()
		{
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.SwitchPlayPauseMusicEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.SwitchPlayPauseMusicEvent());
			_playImage.SetActive(!flag);
			_stopImage.SetActive(flag);
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.CallMusicPlayButtonEvent>(CallMusicPlayButton);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicTimeTextEvent>(UpdateMusicTimeText);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent>(OnPauseMusic);
		}

		public void Dispose()
		{
			_playButton.RemoveAllListeners();
			DisposeEventDispatcher();
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.CallMusicPlayButtonEvent>(CallMusicPlayButton);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicTimeTextEvent>(UpdateMusicTimeText);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent>(OnPauseMusic);
		}

		public void CallMusicPlayButton(global::Sekai.MusicScoreMaker.Ingame.Events.CallMusicPlayButtonEvent value)
		{
			_playButton.onClick.Invoke();
		}

		private void OnPauseMusic(global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent evt)
		{
			_playImage.SetActive(active: true);
			_stopImage.SetActive(active: false);
		}

		private void UpdateMusicTimeText(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicTimeTextEvent evt)
		{
			UpdateMusicTimeText(evt.CurrentTime);
		}

		private void UpdateMusicTimeText(float time)
		{
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(time, 60f);
			float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(time * 1000f, 1000f);
			global::Sekai.UI.CustomTextMesh customTextMesh = timeText;
			int num3;
			if ((float)global::System.Math.Floor(time / 60f) == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Floor(time / 60f);
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			object arg = num3;
			int num5;
			if ((float)global::System.Math.Floor(num) == float.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				float num6 = (float)global::System.Math.Floor(num);
				num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			object arg2 = num5;
			int num7;
			if ((float)global::System.Math.Floor(num2) == float.PositiveInfinity)
			{
				num7 = int.MinValue;
			}
			else
			{
				float num8 = (float)global::System.Math.Floor(num2);
				num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
			}
			customTextMesh.text = $"{arg:00}:{arg2:00}.{num7:000}";
		}
	}
}
