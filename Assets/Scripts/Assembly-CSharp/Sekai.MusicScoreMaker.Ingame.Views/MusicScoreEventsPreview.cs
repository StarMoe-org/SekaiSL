using System;
using System.Collections.Generic;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreEventsPreview : global::UnityEngine.MonoBehaviour
	{
		private const float DefaultBpm = 120f;

		private const string DefaultTimeSignatureText = "4/4";

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("musicEventBalloonPreviewPrefab")]
		private MusicEventBalloonPreview _musicEventBalloonPreviewPrefab;

		private global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview> _balloonDict = new global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview>();

		private global::System.Collections.Generic.Dictionary<long, global::UnityEngine.RectTransform> _balloonRectCache = new global::System.Collections.Generic.Dictionary<long, global::UnityEngine.RectTransform>();

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview> _eventIdToBalloonMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview>();

		private global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview, long> _balloonToTicksMap = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview, long>();

		private global::System.Collections.Generic.Dictionary<long, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>> _ticksGroupsCache = new global::System.Collections.Generic.Dictionary<long, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>>();

		private global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType, (int id, string value)> _eventDataMapCache = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType, (int, string)>();

		private global::System.Collections.Generic.Dictionary<float, string> _eventValueStringCache = new global::System.Collections.Generic.Dictionary<float, string>();

		private global::System.Collections.Generic.HashSet<long> _existingTicksSetCache = new global::System.Collections.Generic.HashSet<long>();

		private global::System.Collections.Generic.List<long> _ticksToRemoveCache = new global::System.Collections.Generic.List<long>();

		private MusicEventBalloonPreview _focusTicksBalloon;

		private global::UnityEngine.RectTransform _focusTicksBalloonRectTransform;

		private bool _focusTicksBalloonPositionCacheValid;

		private long _cachedFocusTicksForBalloonPosition;

		private long _cachedStartTicksForBalloonPosition;

		private long _cachedEndTicksForBalloonPosition;

		private global::UnityEngine.Vector2 _cachedParentSizeForBalloonPosition;

		private global::UnityEngine.RectTransform _rectTransform;

		public global::UnityEngine.RectTransform RectTransform => _rectTransform;

		public global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview> BalloonDict => _balloonDict;

		public void Setup()
		{
			if (_rectTransform is null)
			{
				_rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			}
			CreateFocusTicksBalloon();
		}

		public void Dispose()
		{
			foreach (MusicEventBalloonPreview value in _balloonDict.Values)
			{
				if (value != null)
				{
					value.Dispose();
					UnityEngine.Object.Destroy(value.gameObject);
				}
			}
			_balloonDict.Clear();
			_balloonRectCache.Clear();
			_eventIdToBalloonMap.Clear();
			_balloonToTicksMap.Clear();
			if (_focusTicksBalloon != null)
			{
				_focusTicksBalloon.Dispose();
				UnityEngine.Object.Destroy(_focusTicksBalloon.gameObject);
				_focusTicksBalloon = null;
				_focusTicksBalloonRectTransform = null;
			}
		}

		public void UpdateView(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks)
		{
			if (MusicScoreMakerData != null)
			{
				if (MusicScoreMakerData.MusicScoreEventDataList == null)
				{
					HideFocusTicksBalloon();
					return;
				}
				ClearReverseLookupMaps();
				long focusTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks();
				global::System.Collections.Generic.Dictionary<long, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>> dictionary = GroupEventsByTicksAndGetFocusEventValues(MusicScoreMakerData.MusicScoreEventDataList, focusTicks, out var bpm, out var timeSignatureText);
				global::UnityEngine.Vector2 parentSize = GetParentSize();
				_existingTicksSetCache.Clear();
				foreach (global::System.Collections.Generic.KeyValuePair<long, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>> item in dictionary)
				{
					if (item.Value.Count >= 1)
					{
						bool flag = _existingTicksSetCache.Add(item.Key);
					}
				}
				_ticksToRemoveCache.Clear();
				foreach (global::System.Collections.Generic.KeyValuePair<long, global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview> item2 in _balloonDict)
				{
					if (item2.Value == null)
					{
						_ticksToRemoveCache.Add(item2.Key);
					}
					else if (!_existingTicksSetCache.Contains(item2.Key))
					{
						UnityEngine.Object.Destroy(item2.Value.gameObject);
						_ticksToRemoveCache.Add(item2.Key);
					}
				}
				foreach (long item3 in _ticksToRemoveCache)
				{
					bool flag2 = _balloonDict.Remove(item3);
					bool flag3 = _balloonRectCache.Remove(item3);
				}
				foreach (global::System.Collections.Generic.KeyValuePair<long, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>> item4 in dictionary)
				{
					if (item4.Value.Count != 0)
					{
						MusicEventBalloonPreview value;
						if (item4.Key >= startTicks && item4.Key <= endTicks)
						{
							UpdateBalloonForTicks(item4.Key, item4.Value, startTicks, endTicks, parentSize, MusicScoreMakerData);
						}
						else if (_balloonDict.TryGetValue(item4.Key, out value) && value != null)
						{
							value.gameObject.SetActive(value: false);
						}
					}
				}
				UpdateFocusTicksBalloon(focusTicks, bpm, timeSignatureText, startTicks, endTicks, parentSize);
			}
			else
			{
				HideFocusTicksBalloon();
			}
		}

		private void UpdateFocusTicksBalloon(long focusTicks, float focusBpm, string focusTimeSignatureText, long startTicks, long endTicks, global::UnityEngine.Vector2 parentSize)
		{
			if (focusTicks >= startTicks && focusTicks <= endTicks)
			{
				if (!(_focusTicksBalloon == null))
				{
					_focusTicksBalloon.gameObject.SetActive(value: true);
					_focusTicksBalloon.SetEventActive(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM, active: true, -1, GetCachedFloatString(focusBpm));
					_focusTicksBalloon.SetEventActive(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed, active: false);
					_focusTicksBalloon.SetEventActive(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature, active: true, -1, focusTimeSignatureText);
					UpdateFocusTicksBalloonPosition(focusTicks, startTicks, endTicks, parentSize);
				}
			}
			else
			{
				HideFocusTicksBalloon();
			}
		}

		private void CreateFocusTicksBalloon()
		{
			if (_focusTicksBalloon == null)
			{
				_focusTicksBalloon = UnityEngine.Object.Instantiate(_musicEventBalloonPreviewPrefab, transform);
				_focusTicksBalloon.name = "FocusTicksBalloonPreview";
				_focusTicksBalloon.Setup();
				_focusTicksBalloonRectTransform = _focusTicksBalloon.GetComponent<global::UnityEngine.RectTransform>();
				MusicEventBalloonPreview focusTicksBalloon = _focusTicksBalloon;
				_focusTicksBalloonPositionCacheValid = false;
				focusTicksBalloon.transform.SetAsLastSibling();
			}
			if (_focusTicksBalloonRectTransform == null)
			{
				_focusTicksBalloonRectTransform = _focusTicksBalloon.GetComponent<global::UnityEngine.RectTransform>();
			}
			_focusTicksBalloon.gameObject.SetActive(value: false);
		}

		private void UpdateFocusTicksBalloonPosition(long focusTicks, long startTicks, long endTicks, global::UnityEngine.Vector2 parentSize)
		{
			if (_focusTicksBalloonRectTransform == null)
			{
				return;
			}
			if (_focusTicksBalloonPositionCacheValid && _cachedFocusTicksForBalloonPosition == focusTicks && _cachedStartTicksForBalloonPosition == startTicks && _cachedEndTicksForBalloonPosition == endTicks)
			{
				float x = _cachedParentSizeForBalloonPosition.x;
				float y = _cachedParentSizeForBalloonPosition.y;
				if ((x - parentSize.x) * (x - parentSize.x) + (y - parentSize.y) * (y - parentSize.y) < 9.9999994E-11f)
				{
					return;
				}
			}
			float currentMusicScoreScale = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreScale();
			float showFocusTicksRate = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
			float num = (((double)currentMusicScoreScale * 1920.0 > 0.0) ? ((float)(((double)currentMusicScoreScale * 1920.0 * (double)showFocusTicksRate - (double)focusTicks + (double)focusTicks) / ((double)currentMusicScoreScale * 1920.0))) : 0f);
			global::UnityEngine.Vector2 anchoredPosition = _focusTicksBalloonRectTransform.anchoredPosition;
			_focusTicksBalloonRectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = parentSize.y * num + parentSize.y * -0.5f
			};
			_cachedFocusTicksForBalloonPosition = focusTicks;
			_cachedStartTicksForBalloonPosition = startTicks;
			_cachedEndTicksForBalloonPosition = endTicks;
			_focusTicksBalloonPositionCacheValid = true;
			_cachedParentSizeForBalloonPosition = parentSize;
		}

		private void HideFocusTicksBalloon()
		{
			if (!(_focusTicksBalloon == null))
			{
				if (_focusTicksBalloon.gameObject.activeSelf)
				{
					_focusTicksBalloon.gameObject.SetActive(value: false);
				}
				_focusTicksBalloonPositionCacheValid = false;
			}
		}

		private global::System.Collections.Generic.Dictionary<long, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>> GroupEventsByTicksAndGetFocusEventValues(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventDataList, long focusTicks, out float bpm, out string timeSignatureText)
		{
			bpm = 120f;
			timeSignatureText = "4/4";
			global::System.Collections.Generic.Dictionary<long, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>> ticksGroupsCache = _ticksGroupsCache;
			if (eventDataList != null)
			{
				foreach (global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> value2 in ticksGroupsCache.Values)
				{
					int count = value2.Count;
					value2.Clear();
				}
				int count2 = eventDataList.Count;
				if (count2 >= 1)
				{
					int num = 0;
					long num2 = long.MinValue;
					long num3 = long.MinValue;
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = eventDataList[num];
						long num4;
						if (musicScoreEventData != null)
						{
							global::System.Collections.Generic.Dictionary<long, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>> ticksGroupsCache2 = _ticksGroupsCache;
							num4 = musicScoreEventData.ticks;
							global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list;
							if (ticksGroupsCache2.TryGetValue(num4, out var value))
							{
								list = value;
							}
							else
							{
								list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
								_ticksGroupsCache[num4] = list;
							}
							list.Add(musicScoreEventData);
							if (num4 <= focusTicks)
							{
								global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType = musicScoreEventData.eventType;
								if (eventType != global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
								{
									if (eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM && num4 >= num2)
									{
										bpm = ExtractFloatFromChangeValue(musicScoreEventData.changeValue, 120f);
										goto IL_02d8;
									}
								}
								else if (num4 >= num3)
								{
									timeSignatureText = ExtractTimeSignatureText(musicScoreEventData.changeValue);
									num3 = num4;
								}
							}
						}
						num4 = num2;
						IL_02d8:
						if (count2 == num + 1)
						{
							break;
						}
						num++;
						num2 = num4;
					}
					ticksGroupsCache = _ticksGroupsCache;
				}
				else
				{
					ticksGroupsCache = _ticksGroupsCache;
				}
			}
			return ticksGroupsCache;
		}

		private static float ExtractFloatFromChangeValue(object changeValue, float fallback)
		{
			if (changeValue == null)
			{
				return fallback;
			}
			if (!(changeValue is float))
			{
				if (!(changeValue is double))
				{
					return fallback;
				}
				return (float)(double)changeValue;
			}
			return (float)changeValue;
		}

		private static string ExtractTimeSignatureText(object changeValue)
		{
			string text;
			if (changeValue != null)
			{
				if (changeValue is string)
				{
					text = changeValue as string;
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
				}
				float timeSignature;
				if (!(changeValue is float))
				{
					if (!(changeValue is double))
					{
						text = "4/4";
						return text;
					}
					timeSignature = (float)(double)changeValue;
				}
				else
				{
					timeSignature = (float)changeValue;
				}
				return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FormatTimeSignatureText(timeSignature);
			}
			text = "4/4";
			return text;
		}

		private string GetCachedFloatString(float floatValue)
		{
			string text;
			if (_eventValueStringCache.TryGetValue(floatValue, out var value))
			{
				text = value;
			}
			else
			{
				float key = floatValue;
				text = key.ToString();
				_eventValueStringCache[key] = text;
			}
			return text;
		}

		private void ClearReverseLookupMaps()
		{
			_eventIdToBalloonMap.Clear();
			_balloonToTicksMap.Clear();
		}

		private global::UnityEngine.Vector2 GetParentSize()
		{
			global::UnityEngine.Rect rect = _rectTransform.rect;
			return new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			};
		}

		private void UpdateBalloonForTicks(long ticks, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> events, long startTicks, long endTicks, global::UnityEngine.Vector2 parentSize, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData)
		{
			MusicEventBalloonPreview orCreateBalloon = GetOrCreateBalloon(ticks);
			orCreateBalloon.gameObject.SetActive(value: true);
			_balloonToTicksMap[orCreateBalloon] = ticks;
			UpdateBalloonPosition(orCreateBalloon, ticks, startTicks, endTicks, parentSize);
			UpdateBalloonEvents(orCreateBalloon, events, MusicScoreMakerData, ticks);
		}

		private MusicEventBalloonPreview GetOrCreateBalloon(long ticks)
		{
			MusicEventBalloonPreview musicEventBalloonPreview;
			if (_balloonDict.TryGetValue(ticks, out var value) && !(value == null))
			{
				musicEventBalloonPreview = value;
			}
			else
			{
				musicEventBalloonPreview = UnityEngine.Object.Instantiate(_musicEventBalloonPreviewPrefab, transform);
				musicEventBalloonPreview.Setup();
				_balloonDict[ticks] = musicEventBalloonPreview;
				global::UnityEngine.RectTransform component = musicEventBalloonPreview.GetComponent<global::UnityEngine.RectTransform>();
				_balloonRectCache[ticks] = component;
			}
			return musicEventBalloonPreview;
		}

		private void UpdateBalloonPosition(MusicEventBalloonPreview musicEventBalloon, long ticks, long startTicks, long endTicks, global::UnityEngine.Vector2 parentSize)
		{
			global::UnityEngine.RectTransform rectTransform;
			if (_balloonRectCache.TryGetValue(ticks, out var value))
			{
				rectTransform = value;
			}
			else
			{
				rectTransform = musicEventBalloon.GetComponent<global::UnityEngine.RectTransform>();
				_balloonRectCache[ticks] = rectTransform;
			}
			if (rectTransform != null)
			{
				float y = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(startTicks, endTicks, parentSize, global::UnityEngine.Vector2.zero, ticks);
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x,
					y = y
				};
			}
		}

		private void UpdateBalloonEvents(MusicEventBalloonPreview musicEventBalloon, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> events, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, long ticks)
		{
			_eventDataMapCache.Clear();
			int count = events.Count;
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = events[num];
					string musicScoreEventDisplayValue = GetMusicScoreEventDisplayValue(musicScoreEventData, MusicScoreMakerData);
					global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType, (int, string)> eventDataMapCache = _eventDataMapCache;
					int id = musicScoreEventData.id;
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType = musicScoreEventData.eventType;
					(int, string) tuple = default;
					eventDataMapCache[eventType] = (id, musicScoreEventDisplayValue);
					_eventIdToBalloonMap[musicScoreEventData.id] = musicEventBalloon;
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
			}
			UpdateEventActiveState(musicEventBalloon, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM, _eventDataMapCache);
			UpdateEventActiveState(musicEventBalloon, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed, _eventDataMapCache);
			UpdateEventActiveState(musicEventBalloon, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature, _eventDataMapCache);
			UpdateTimeSignatureErrorState(musicEventBalloon, events, MusicScoreMakerData, 0L);
		}

		private void UpdateTimeSignatureErrorState(MusicEventBalloonPreview musicEventBalloon, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> events, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, long ticks)
		{
			bool timeSignatureErrorActive;
			if (MusicScoreMakerData != null)
			{
				if (MusicScoreMakerData.InvalidPlacements == null)
				{
					timeSignatureErrorActive = false;
				}
				else if (events.Count < 1)
				{
					timeSignatureErrorActive = false;
				}
				else
				{
					int num = 0;
					while (true)
					{
						if (events[num].eventType != global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
						{
							if (num + 1 < events.Count)
							{
								num++;
								continue;
							}
							timeSignatureErrorActive = false;
							break;
						}
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = events[num];
						if (musicScoreEventData == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements = MusicScoreMakerData.InvalidPlacements;
						int count = invalidPlacements.Count;
						if (count < 1)
						{
							timeSignatureErrorActive = count > 0;
							break;
						}
						int id = musicScoreEventData.id;
						timeSignatureErrorActive = count > 0;
						int num2 = 0;
						while (true)
						{
							global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo invalidPlacementInfo = invalidPlacements[num2];
							if (invalidPlacementInfo.Type == global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.TimeSignatureOffset)
							{
								global::System.Collections.Generic.List<int> ids = invalidPlacementInfo.Ids;
								if (ids != null && ids.Count >= 1 && ids[0] == id)
								{
									break;
								}
							}
							int count2 = invalidPlacements.Count;
							if (num2 + 1 >= count2)
							{
								timeSignatureErrorActive = num2 + 1 < count2;
								break;
							}
							int num3 = num2 + 1;
							timeSignatureErrorActive = num2 + 1 < count2;
							num2 = num3;
						}
						break;
					}
				}
			}
			else
			{
				timeSignatureErrorActive = false;
			}
			musicEventBalloon.SetTimeSignatureErrorActive(timeSignatureErrorActive);
		}

		private void UpdateEventActiveState(MusicEventBalloonPreview musicEventBalloon, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType, global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType, (int id, string value)> eventDataMap)
		{
			string showValue;
			int id;
			bool active;
			if (eventDataMap.TryGetValue(eventType, out (int, string) value))
			{
				int item = value.Item1;
				showValue = value.Item2;
				id = item;
				active = true;
			}
			else
			{
				showValue = "";
				id = -1;
				active = false;
			}
			musicEventBalloon.SetEventActive(eventType, active, id, showValue);
		}

		private string GetMusicScoreEventDisplayValue(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData eventData, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData)
		{
			string text;
			if (eventData != null)
			{
				if (MusicScoreMakerData == null)
				{
					text = string.Empty;
				}
				else
				{
					object changeValue = eventData.changeValue;
					if (changeValue == null)
					{
						text = string.Empty;
					}
					else
					{
						if (eventData.eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
						{
							text = changeValue as string;
							if (text != null)
							{
								return text;
							}
						}
						if (!(changeValue is float))
						{
							if (!(changeValue is double))
							{
								text = changeValue.ToString();
							}
							else
							{
								double num = (double)changeValue;
								if (_eventValueStringCache.TryGetValue((float)num, out var value))
								{
									text = value;
								}
								else
								{
									float key = (float)num;
									text = key.ToString();
									_eventValueStringCache[key] = text;
								}
							}
						}
						else
						{
							float key2 = (float)changeValue;
							if (_eventValueStringCache.TryGetValue(key2, out var value2))
							{
								text = value2;
							}
							else
							{
								text = key2.ToString();
								_eventValueStringCache[key2] = text;
							}
						}
					}
				}
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}

		public void Refresh()
		{
			foreach (MusicEventBalloonPreview value in _balloonDict.Values)
			{
				if (value != null)
				{
					value.Dispose();
					UnityEngine.Object.Destroy(value.gameObject);
				}
			}
			_balloonDict.Clear();
			_balloonRectCache.Clear();
			_eventIdToBalloonMap.Clear();
			_balloonToTicksMap.Clear();
			_ticksGroupsCache.Clear();
			_eventDataMapCache.Clear();
			_eventValueStringCache.Clear();
		}

		public global::UnityEngine.RectTransform GetBalloonInstanceRectTransform()
		{
			global::System.Collections.Generic.Dictionary<long, global::UnityEngine.RectTransform> balloonRectCache = _balloonRectCache;
			global::UnityEngine.RectTransform rectTransform;
			if (balloonRectCache != null && balloonRectCache.Count >= 1)
			{
				global::System.Collections.Generic.Dictionary<long, global::UnityEngine.RectTransform>.ValueCollection.Enumerator enumerator = _balloonRectCache.Values.GetEnumerator();
				while (true)
				{
					bool flag;
					try
					{
						if (enumerator.MoveNext())
						{
							flag = enumerator.Current != null;
							goto IL_00e1;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_00e1:
					if (!flag)
					{
						continue;
					}
					((global::System.Collections.Generic.Dictionary<long, global::UnityEngine.RectTransform>.ValueCollection.Enumerator)enumerator).Dispose();
					rectTransform = enumerator.Current;
					return rectTransform;
				}
			}
			global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview> balloonDict = _balloonDict;
			if (balloonDict != null && balloonDict.Count >= 1)
			{
				using global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview>.Enumerator enumerator2 = _balloonDict.GetEnumerator();
				while (true)
				{
					if (!enumerator2.MoveNext())
					{
						rectTransform = null;
						break;
					}
					global::System.Collections.Generic.KeyValuePair<long, global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview> current = enumerator2.Current;
					if (current.Value != null)
					{
						rectTransform = current.Value.GetComponent<global::UnityEngine.RectTransform>();
						if (rectTransform != null)
						{
							_balloonRectCache[current.Key] = rectTransform;
							break;
						}
					}
				}
			}
			else
			{
				rectTransform = null;
			}
			return rectTransform;
		}

		public global::UnityEngine.RectTransform FindBalloonRectTransformFromId(int eventDataID)
		{
			global::UnityEngine.RectTransform rectTransform;
			if (_eventIdToBalloonMap.TryGetValue(eventDataID, out var value))
			{
				long value2;
				global::UnityEngine.RectTransform value3;
				if (value == null)
				{
					rectTransform = null;
				}
				else if (!_balloonToTicksMap.TryGetValue(value, out value2))
				{
					rectTransform = null;
				}
				else if (_balloonRectCache.TryGetValue(value2, out value3))
				{
					rectTransform = value3;
				}
				else
				{
					rectTransform = value.GetComponent<global::UnityEngine.RectTransform>();
					if (!(rectTransform != null))
					{
						return rectTransform;
					}
					_balloonRectCache[value2] = rectTransform;
				}
			}
			else
			{
				rectTransform = null;
			}
			return rectTransform;
		}
	}
}
