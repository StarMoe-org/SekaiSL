using System;
using System.Collections.Generic;
using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.MusicScoreMaker.Ingame.Views;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Controllers
{
	public class StandaloneMusicScorePreviewController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview _musicScorePreview;

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData _musicScoreMakerData;

		private long _currentFocusTicks;

		private float _currentMusicScoreScale = 1f;

		private bool _isSetup;

		public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData
		{
			get
			{
				return _musicScoreMakerData;
			}
			set
			{
				_musicScoreMakerData = value;
				RefreshMusicScore();
			}
		}

		public long CurrentFocusTicks
		{
			get
			{
				return _currentFocusTicks;
			}
			set
			{
				if (_currentFocusTicks != value)
				{
					_currentFocusTicks = value;
					UpdateMusicScore();
				}
			}
		}

		public float CurrentMusicScoreScale
		{
			get
			{
				return _currentMusicScoreScale;
			}
			set
			{
				float currentMusicScoreScale = _currentMusicScoreScale;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (!(global::System.Math.Abs(value - currentMusicScoreScale) < ((!(((!(global::System.Math.Abs(currentMusicScoreScale) > global::System.Math.Abs(value))) ? global::System.Math.Abs(value) : global::System.Math.Abs(currentMusicScoreScale)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(currentMusicScoreScale) > global::System.Math.Abs(value))) ? global::System.Math.Abs(value) : global::System.Math.Abs(currentMusicScoreScale)) * 1E-06f))))
				{
					_currentMusicScoreScale = value;
					UpdateMusicScore();
				}
			}
		}

		public global::Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview MusicScorePreview => _musicScorePreview;

		private void Awake()
		{
			if (_musicScorePreview == null)
			{
				_musicScorePreview = GetComponentInChildren<global::Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview>();
			}
		}

		private void OnEnable()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				if (_musicScorePreview != null)
				{
					SetupEventHandlers();
				}
				else
				{
					global::UnityEngine.Debug.LogWarning("[StandaloneMusicScorePreviewController] MusicScorePreviewがnullです。子オブジェクトとして配置してください。");
				}
			}
		}

		private void SetupMusicScorePreview()
		{
			if (_musicScorePreview != null && !_isSetup)
			{
				_musicScorePreview.Setup();
				_musicScorePreview.SetHideNoInGameNotes(hide: true);
				_isSetup = true;
			}
		}

		private void OnDisable()
		{
			if (!global::UnityEngine.Application.isPlaying)
			{
				return;
			}
			if (_musicScorePreview != null)
			{
				if (!_isSetup)
				{
					DisposeEventHandlers();
					return;
				}
				_musicScorePreview.Dispose();
				_isSetup = false;
			}
			DisposeEventHandlers();
		}

		private void SetupEventHandlers()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(GetMusicScoreMakerDataHandler);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent, long>(GetCurrentMusicScoreStartTicksHandler);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent, float>(GetCurrentMusicScoreScaleHandler);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent, long>(GetFocusTicksHandler);
		}

		private void DisposeEventHandlers()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(GetMusicScoreMakerDataHandler);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent, long>(GetCurrentMusicScoreStartTicksHandler);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent, float>(GetCurrentMusicScoreScaleHandler);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent, long>(GetFocusTicksHandler);
		}

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData GetMusicScoreMakerDataHandler(global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent evt)
		{
			return _musicScoreMakerData;
		}

		private long GetCurrentMusicScoreStartTicksHandler(global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent evt)
		{
			return _currentFocusTicks;
		}

		private float GetCurrentMusicScoreScaleHandler(global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent evt)
		{
			return _currentMusicScoreScale;
		}

		private long GetFocusTicksHandler(global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent _)
		{
			return _currentFocusTicks;
		}

		public void UpdateMusicScore()
		{
			if (_musicScoreMakerData != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			}
		}

		public void RefreshMusicScore()
		{
			if (_musicScoreMakerData != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			}
		}

		public void SeekToTicks(long ticks)
		{
			if (_currentFocusTicks != ticks)
			{
				_currentFocusTicks = ticks;
				UpdateMusicScore();
			}
		}

		public void SeekToTime(float timeInSeconds)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _musicScoreMakerData;
			if (musicScoreMakerData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData.MusicScoreEventDataList;
			if (musicScoreEventDataList != null)
			{
				long ticksFromTime = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(timeInSeconds, musicScoreEventDataList);
				if (_currentFocusTicks != ticksFromTime)
				{
					_currentFocusTicks = ticksFromTime;
					UpdateMusicScore();
				}
			}
		}

		public float GetCurrentTime()
		{
			return _musicScoreMakerData?.GetTimeFromTicks(_currentFocusTicks) ?? 0f;
		}

		public void SyncWithMusicPlayback(float currentMusicTimeInSeconds)
		{
			SeekToTime(currentMusicTimeInSeconds);
		}

		public void ScrollByTicks(long deltaTicks)
		{
			if (deltaTicks != 0L)
			{
				_currentFocusTicks += deltaTicks;
				UpdateMusicScore();
			}
		}

		public void ScrollByTime(float deltaTime)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _musicScoreMakerData;
			if (musicScoreMakerData != null && musicScoreMakerData.MusicScoreEventDataList != null)
			{
				SeekToTime(musicScoreMakerData.GetTimeFromTicks(_currentFocusTicks) + deltaTime);
			}
		}

		public void SetScale(float scale)
		{
			CurrentMusicScoreScale = scale;
		}

		public void Initialize(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, long initialTicks = 0L, float initialScale = 1f)
		{
			if (data != null)
			{
				SetupMusicScorePreview();
				_musicScoreMakerData = data;
				_currentFocusTicks = initialTicks;
				_currentMusicScoreScale = initialScale;
				RefreshMusicScore();
			}
			else
			{
				global::CP.LogUtility.LogError("MusicScoreMakerDataがnullです。初期化できません。");
			}
		}

		public void SetActivePreview(bool value)
		{
			_musicScorePreview.gameObject.SetActive(value);
		}
	}
}
