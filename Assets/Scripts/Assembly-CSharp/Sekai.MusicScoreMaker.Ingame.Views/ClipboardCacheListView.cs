using System.Collections.Generic;
using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class ClipboardCacheListView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _listParent;

		[global::UnityEngine.SerializeField]
		private ClipboardCacheListItem _listItemPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Toggle _flipHorizontalToggle;

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.ClipboardCacheListItem> _listItems = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.ClipboardCacheListItem>();

		private bool _isInitialized;

		private bool _isFlipHorizontal;

		private SubWindowSlideAnimationController _parentSubWindowController;

		private void OnDestroy()
		{
			Dispose();
		}

		public void Initialize()
		{
			if (!_isInitialized)
			{
				gameObject.SetActive(value: false);
				if (_flipHorizontalToggle != null)
				{
					_flipHorizontalToggle.SetIsOnWithoutNotify(value: false);
					_flipHorizontalToggle.onValueChanged.AddListener(OnFlipHorizontalToggleChanged);
				}
				_parentSubWindowController = GetComponentInParent<SubWindowSlideAnimationController>(includeInactive: true);
				SetupEventDispatcher();
				_isInitialized = true;
			}
		}

		private void Dispose()
		{
			if (_flipHorizontalToggle != null)
			{
				_flipHorizontalToggle.onValueChanged.RemoveAllListeners();
			}
			if (_isInitialized)
			{
				DisposeEventDispatcher();
				_isInitialized = false;
			}
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent>(OnShowClipboardCacheList);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent>(OnShowNoteChangeButtons);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ClearClipboardCacheEvent>(OnClearClipboardCache);
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent>(OnShowClipboardCacheList);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent>(OnShowNoteChangeButtons);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ClearClipboardCacheEvent>(OnClearClipboardCache);
		}

		private void OnShowClipboardCacheList(global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent eventData)
		{
			_isFlipHorizontal = false;
			if (_flipHorizontalToggle != null)
			{
				_flipHorizontalToggle.SetIsOnWithoutNotify(value: false);
			}
			gameObject.SetActive(value: true);
			RefreshList();
		}

		private void OnShowNoteChangeButtons(global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent eventData)
		{
			if (gameObject.activeSelf)
			{
				gameObject.SetActive(value: false);
			}
		}

		private void OnClearClipboardCache(global::Sekai.MusicScoreMaker.Ingame.Events.ClearClipboardCacheEvent eventData)
		{
			RefreshList();
			if (gameObject.activeSelf)
			{
				Hide();
			}
		}

		private void RefreshList()
		{
			foreach (ClipboardCacheListItem listItem in _listItems)
			{
				if (listItem != null)
				{
					global::UnityEngine.Object.Destroy(listItem.gameObject);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.ClipboardCacheListItem> listItems = _listItems;
			int count = listItems.Count;
			listItems.Clear();
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> allCaches = global::Sekai.MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Instance.GetAllCaches();
			if (allCaches.Count == 0)
			{
				return;
			}
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData item in allCaches)
			{
				ClipboardCacheListItem clipboardCacheListItem = global::UnityEngine.Object.Instantiate(_listItemPrefab, _listParent);
				clipboardCacheListItem.Setup(item, OnPasteClicked);
				clipboardCacheListItem.SetFlipHorizontal(_isFlipHorizontal);
				_listItems.Add(clipboardCacheListItem);
			}
		}

		private void OnFlipHorizontalToggleChanged(bool isOn)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.ClipboardCacheListItem> listItems = _listItems;
			_isFlipHorizontal = isOn;
			foreach (ClipboardCacheListItem item in listItems)
			{
				if (item != null)
				{
					item.SetFlipHorizontal(_isFlipHorizontal);
				}
			}
		}

		private void OnPasteClicked(global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData cache, bool isFlipHorizontal)
		{
			if (cache != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.PasteFromClipboardCacheEvent pasteFromClipboardCacheEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.PasteFromClipboardCacheEvent();
				pasteFromClipboardCacheEvent.CacheId = cache.Id;
				pasteFromClipboardCacheEvent.IsFlipHorizontal = isFlipHorizontal;
				instance.Publish(pasteFromClipboardCacheEvent);
				HideForPaste();
			}
		}

		private void HideForPaste()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
			if (_parentSubWindowController != null)
			{
				gameObject.SetActive(value: false);
				_parentSubWindowController.CloseAnimationSilently();
			}
			else
			{
				Hide();
			}
		}

		private void Hide()
		{
			gameObject.SetActive(value: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.HideClipboardCacheSubWindowEvent());
		}
	}
}
