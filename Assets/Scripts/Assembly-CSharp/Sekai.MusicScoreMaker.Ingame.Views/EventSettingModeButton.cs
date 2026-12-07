using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class EventSettingModeButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType _eventType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selectedIndicator;

		private void Awake()
		{
			SetupEventDispatcher();
			UpdateSelectedState();
		}

		private void OnDestroy()
		{
			DisposeEventDispatcher();
		}

		private void Setup()
		{
			SetupEventDispatcher();
			UpdateSelectedState();
		}

		private void Dispose()
		{
			DisposeEventDispatcher();
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(OnUpdateButtonSelectionState);
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(OnUpdateButtonSelectionState);
		}

		private void OnUpdateButtonSelectionState(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent obj)
		{
			UpdateSelectedState();
		}

		private void UpdateSelectedState()
		{
			if (!(_selectedIndicator == null))
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? musicScoreEventType = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedEventSettingModeTypeEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType?>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedEventSettingModeTypeEvent());
				global::UnityEngine.GameObject selectedIndicator = _selectedIndicator;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType = _eventType;
				selectedIndicator.SetActive(musicScoreEventType.HasValue && eventType == musicScoreEventType.GetValueOrDefault());
			}
		}
	}
}
