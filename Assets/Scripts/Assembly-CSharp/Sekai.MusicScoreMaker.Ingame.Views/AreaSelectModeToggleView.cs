using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class AreaSelectModeToggleView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsToggle _toggle;

		private global::Sekai.UI.CustomButton _button;

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent IsMusicPlayingEventCache = new global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent();

		private void Awake()
		{
			Setup();
		}

		private void OnDestroy()
		{
			Dispose();
		}

		private void Setup()
		{
			_button = _toggle.GetComponent<global::Sekai.UI.CustomButton>();
			_toggle.Setup(global::Sekai.UIPartsToggleBase.State.Off);
			_toggle.OnToggleOn = OnToggleOn;
			_toggle.OnToggleOff = OnToggleOff;
			SetupEventDispatcher();
			UpdateInteractable();
		}

		public void Dispose()
		{
			if (_toggle != null)
			{
				_toggle.OnToggleOn = null;
				_toggle.OnToggleOff = null;
			}
			DisposeEventDispatcher();
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(OnUpdateButtonSelectionState);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent>(OnPlayMusicEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent>(OnPauseMusicEvent);
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(OnUpdateButtonSelectionState);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent>(OnPlayMusicEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent>(OnPauseMusicEvent);
		}

		private void OnUpdateButtonSelectionState(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent obj)
		{
			UpdateInteractable();
		}

		private void OnPlayMusicEvent(global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent obj)
		{
			UpdateInteractable();
		}

		private void OnPauseMusicEvent(global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent obj)
		{
			UpdateInteractable();
		}

		private void UpdateInteractable()
		{
			if (_toggle == null)
			{
				return;
			}
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent());
			bool flag2 = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent, bool>(IsMusicPlayingEventCache);
			if (flag || flag2)
			{
				_toggle.Setup();
				if (_button != null)
				{
					_button.interactable = false;
				}
				return;
			}
			if (_button != null)
			{
				_button.interactable = true;
			}
			bool flag3 = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsAreaSelectModeEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsAreaSelectModeEvent());
			_toggle.Setup((!flag3) ? global::Sekai.UIPartsToggleBase.State.Off : global::Sekai.UIPartsToggleBase.State.On);
		}

		private void OnToggleOn()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.SwitchAreaSelectModeEvent());
		}

		private void OnToggleOff()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.SwitchAreaSelectModeEvent());
		}
	}
}
