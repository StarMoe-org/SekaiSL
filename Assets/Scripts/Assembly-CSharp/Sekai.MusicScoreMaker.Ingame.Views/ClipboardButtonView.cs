using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class ClipboardButtonView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _badge;

		public void Setup()
		{
			SetupEventDispatcher();
			UpdateButtonState();
			HideBadge();
		}

		public void Dispose()
		{
			DisposeEventDispatcher();
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateClipboardButtonEvent>(OnUpdateClipboardButton);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent>(OnShowClipboardCacheList);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ClearClipboardCacheEvent>(OnClearClipboardCache);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ToggleEditRestrictedEvent>(OnToggleEditRestricted);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(OnUpdateButtonSelectionState);
		}

		internal void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateClipboardButtonEvent>(OnUpdateClipboardButton);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent>(OnShowClipboardCacheList);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ClearClipboardCacheEvent>(OnClearClipboardCache);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ToggleEditRestrictedEvent>(OnToggleEditRestricted);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(OnUpdateButtonSelectionState);
		}

		private void OnUpdateClipboardButton(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateClipboardButtonEvent evt)
		{
			UpdateButtonState();
			ShowBadge();
		}

		private void OnShowClipboardCacheList(global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent evt)
		{
			HideBadge();
		}

		private void OnClearClipboardCache(global::Sekai.MusicScoreMaker.Ingame.Events.ClearClipboardCacheEvent evt)
		{
			UpdateButtonState();
			HideBadge();
		}

		private void UpdateButtonState()
		{
			if (_button == null)
			{
				return;
			}
			global::Sekai.UI.CustomButton button;
			bool flag;
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent()))
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent()))
				{
					button = _button;
					flag = false;
				}
				else
				{
					int count = global::Sekai.MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Instance.GetAllCaches().Count;
					button = _button;
					flag = count > 0;
				}
			}
			else
			{
				button = _button;
				flag = false;
			}
			button.enabled = flag;
		}

		private void OnToggleEditRestricted(global::Sekai.MusicScoreMaker.Ingame.Events.ToggleEditRestrictedEvent evt)
		{
			UpdateButtonState();
		}

		private void OnUpdateButtonSelectionState(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent obj)
		{
			UpdateButtonState();
		}

		private void ShowBadge()
		{
			if (_badge != null)
			{
				_badge.SetActive(value: true);
			}
		}

		private void HideBadge()
		{
			if (_badge != null)
			{
				_badge.SetActive(value: false);
			}
		}
	}
}
