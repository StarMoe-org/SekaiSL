using System;
using System.Collections.Generic;
using CP;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class NoteChangeButtonView : global::UnityEngine.MonoBehaviour
	{
		private class ButtonInfo
		{
			public global::UnityEngine.GameObject GameObject;

			public global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation Variation;

			public global::UnityEngine.UI.Text Text;

			public SelectedNoteDataButton SelectedNoteDataButton { get; set; }
		}

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("buttonPrefab")]
		private SelectedNoteDataButton _buttonPrefab;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("buttonParent")]
		private global::UnityEngine.Transform _buttonParent;

		[global::UnityEngine.SerializeField]
		private CriticalFilterToggleView _criticalFilterToggleView;

		private readonly global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView.ButtonInfo>> _cachedButtons = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView.ButtonInfo>>();

		private global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType _currentGroupType;

		private bool _isInitialized;

		private void OnDestroy()
		{
			Dispose();
		}

		public void Initialize()
		{
			if (!_isInitialized)
			{
				gameObject.SetActive(value: true);
				PreGenerateAllButtons();
				SetupEventDispatcher();
				_isInitialized = true;
			}
		}

		private void Dispose()
		{
			if (_isInitialized)
			{
				DisposeEventDispatcher();
				ClearAllButtons();
				_isInitialized = false;
			}
		}

		private void PreGenerateAllButtons()
		{
			if (_buttonPrefab == null || _buttonParent == null)
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType[] array = new global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType[6]
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Single,
				global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.LongStart,
				global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Guide,
				global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.LongEnd,
				global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.CriticalLongEnd,
				global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Connection
			};
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType noteGroupType = array[(nint)num];
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation> availableVariations = global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupUtility.GetAvailableVariations(noteGroupType, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView.ButtonInfo> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView.ButtonInfo>();
				if (availableVariations.Count >= 1)
				{
					int num2 = 0;
					while (true)
					{
						ButtonInfo buttonInfo = CreateButtonInfo(availableVariations[num2], noteGroupType);
						if (buttonInfo != null)
						{
							list.Add(buttonInfo);
							buttonInfo.GameObject.SetActive(value: false);
						}
						if (num2 + 1 >= availableVariations.Count)
						{
							break;
						}
						num2++;
					}
				}
				_cachedButtons[noteGroupType] = list;
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		private ButtonInfo CreateButtonInfo(global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation variation, global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType groupType)
		{
			ButtonInfo buttonInfo;
			if (_buttonPrefab == null)
			{
				buttonInfo = null;
			}
			else
			{
				if (_buttonParent == null)
				{
					return null;
				}
				SelectedNoteDataButton selectedNoteDataButton = UnityEngine.Object.Instantiate(_buttonPrefab, _buttonParent);
				if (selectedNoteDataButton == null)
				{
					return null;
				}
				if (selectedNoteDataButton is null)
				{
					throw new global::System.NullReferenceException();
				}
				selectedNoteDataButton.SetData(noteCategory: variation.Category, noteTypes: variation.Type, noteDirection: variation.Direction, noteLineType: variation.LineType, isSkip: variation.IsSkip, buttonType: SelectedNoteDataButton.ButtonType.Change, groupType: groupType);
				buttonInfo = new ButtonInfo();
				buttonInfo.GameObject = selectedNoteDataButton.gameObject;
				buttonInfo.SelectedNoteDataButton = selectedNoteDataButton;
				buttonInfo.Variation = variation;
			}
			return buttonInfo;
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent>(OnShowNoteChangeButtons);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SwitchCriticalFilterEvent>(OnCriticalFilterChanged);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent>(OnShowClipboardCacheList);
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent>(OnShowNoteChangeButtons);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SwitchCriticalFilterEvent>(OnCriticalFilterChanged);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent>(OnShowClipboardCacheList);
		}

		private void OnShowNoteChangeButtons(global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent eventData)
		{
			SetSelectNote(eventData.SelectedNotes);
			ShowButtonsForGroupType(eventData.GroupType);
		}

		private void SetSelectNote(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] eventDataSelectedNotes)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView.ButtonInfo>> cachedButton in _cachedButtons)
			{
				if (cachedButton.Value.Count < 1)
				{
					continue;
				}
				int num = 0;
				while (true)
				{
					ButtonInfo buttonInfo = cachedButton.Value[num];
					SelectedNoteDataButton selectedNoteDataButton;
					bool selected;
					if (!(buttonInfo?.GameObject == null))
					{
						selectedNoteDataButton = buttonInfo.SelectedNoteDataButton;
						if (!(selectedNoteDataButton == null))
						{
							if (eventDataSelectedNotes != null)
							{
								int num2 = eventDataSelectedNotes.Length;
								if (num2 < 1)
								{
									selected = false;
									goto IL_0251;
								}
								long num3 = 0L;
								uint num4 = (uint)num2;
								while (true)
								{
									global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = eventDataSelectedNotes[(nint)num3];
									if (musicScoreNoteBase != null)
									{
										if (selectedNoteDataButton.IsSameNote(musicScoreNoteBase))
										{
											break;
										}
										num4 = (uint)eventDataSelectedNotes.Length;
									}
									if (num3 + 1L >= (int)num4)
									{
										selected = false;
										goto IL_0251;
									}
									num3++;
								}
								selected = true;
								goto IL_0251;
							}
							selectedNoteDataButton.SetSelected(isSelected: false);
						}
					}
					IL_0278:
					if (num + 1 >= cachedButton.Value.Count)
					{
						break;
					}
					num++;
					continue;
					IL_0251:
					selectedNoteDataButton.SetSelected(selected);
					goto IL_0278;
				}
			}
		}

		private void OnShowClipboardCacheList(global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent eventData)
		{
			HideCurrentButtons();
		}

		private void ShowButtonsForGroupType(global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType groupType)
		{
			if (_currentGroupType == groupType)
			{
				return;
			}
			HideCurrentButtons();
			if (groupType == global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Unknown || !_cachedButtons.TryGetValue(groupType, out var value))
			{
				return;
			}
			if (0 < value.Count)
			{
				int num = 0;
				while (true)
				{
					ButtonInfo buttonInfo = value[num];
					if (buttonInfo?.GameObject != null)
					{
						bool active = ShouldShowButton(buttonInfo.Variation, groupType);
						buttonInfo.GameObject.SetActive(active);
					}
					if (num + 1 < value.Count)
					{
						num++;
						continue;
					}
					break;
				}
				_currentGroupType = groupType;
			}
			else
			{
				_currentGroupType = groupType;
			}
		}

		private void OnCriticalFilterChanged(global::Sekai.MusicScoreMaker.Ingame.Events.SwitchCriticalFilterEvent eventData)
		{
			global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType currentGroupType = _currentGroupType;
			if (currentGroupType == global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Unknown || !_cachedButtons.TryGetValue(currentGroupType, out var value) || 0 >= value.Count)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				ButtonInfo buttonInfo = value[num];
				if (buttonInfo?.GameObject != null)
				{
					bool active = ShouldShowButton(buttonInfo.Variation, _currentGroupType);
					buttonInfo.GameObject.SetActive(active);
				}
				if (num + 1 < value.Count)
				{
					num++;
					continue;
				}
				break;
			}
		}

		private bool ShouldShowButton(global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation variation, global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType groupType)
		{
			if (groupType != global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.CriticalLongEnd)
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent());
				global::Sekai.Live.NoteType type = variation.Type;
				if (flag)
				{
					return type == global::Sekai.Live.NoteType.Critical;
				}
				return type != global::Sekai.Live.NoteType.Critical;
			}
			return variation.Type == global::Sekai.Live.NoteType.Critical;
		}

		private void HideCurrentButtons()
		{
			global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType currentGroupType = _currentGroupType;
			if (currentGroupType == global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Unknown)
			{
				return;
			}
			if (_cachedButtons.TryGetValue(currentGroupType, out var value))
			{
				if (0 < value.Count)
				{
					int num = 0;
					while (true)
					{
						ButtonInfo buttonInfo = value[num];
						if (buttonInfo?.GameObject != null)
						{
							buttonInfo.GameObject.SetActive(value: false);
						}
						if (num + 1 < value.Count)
						{
							num++;
							continue;
						}
						break;
					}
					_currentGroupType = global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Unknown;
				}
				else
				{
					_currentGroupType = global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Unknown;
				}
			}
			else
			{
				_currentGroupType = global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Unknown;
			}
		}

		private void ClearAllButtons()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView.ButtonInfo>> cachedButton in _cachedButtons)
			{
				if (cachedButton.Value.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						ButtonInfo buttonInfo = cachedButton.Value[num];
						if (buttonInfo?.GameObject != null)
						{
							UnityEngine.Object.Destroy(buttonInfo.GameObject);
							buttonInfo.GameObject = null;
						}
						if (num + 1 >= cachedButton.Value.Count)
						{
							break;
						}
						num++;
					}
				}
				cachedButton.Value.Clear();
			}
			_cachedButtons.Clear();
			_currentGroupType = global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Unknown;
		}
	}
}
