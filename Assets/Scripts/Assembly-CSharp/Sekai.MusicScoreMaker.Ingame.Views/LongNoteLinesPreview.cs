using System;
using System.Collections.Generic;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class LongNoteLinesPreview : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		private class SpriteType
		{
			public global::UnityEngine.Sprite sprite;

			public LongNoteType type;
		}

		private enum LongNoteType
		{
			@long,
			longCritical,
			guide,
			guideCritical
		}

		[global::UnityEngine.SerializeField]
		private LongNoteLinePreview _longNoteLinePreviewPrefab;

		[global::UnityEngine.SerializeField]
		private SpriteType[] _spriteTypes;

		private global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteType, global::Sekai.Live.NoteCategory), global::UnityEngine.Sprite> _spriteCache;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinePreview> _activeLines = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinePreview>();

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinePreview> _linePool = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinePreview>();

		private const int DefaultLinePoolCount = 10;

		private int _initialLinePoolCount = 10;

		private global::UnityEngine.RectTransform _cachedParentRectTransform;

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> _tempConnectedNotes = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();

		private global::System.Collections.Generic.HashSet<int> _activeLineIds = new global::System.Collections.Generic.HashSet<int>();

		private global::System.Collections.Generic.HashSet<int> _prevActiveLineIds = new global::System.Collections.Generic.HashSet<int>();

		private global::System.Collections.Generic.List<int> _lineIdsToHide = new global::System.Collections.Generic.List<int>();

		public void Setup(int linePoolCount = 10)
		{
			_initialLinePoolCount = linePoolCount;
			InitializeLinePool();
			InitializeSpriteCache();
			EnsureDrawOrderBehindNotes();
		}

		private void OnEnable()
		{
			_cachedParentRectTransform = transform.parent.GetComponentInParent<global::UnityEngine.RectTransform>();
		}

		private void InitializeLinePool()
		{
			if (_linePool.Count > 0 || _activeLines.Count > 0 || _initialLinePoolCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				LongNoteLinePreview item = CreateNewLineInstance();
				_linePool.Add(item);
				if (num + 1 >= _initialLinePoolCount)
				{
					break;
				}
				num++;
			}
		}

		public void EnsureDrawOrderBehindNotes()
		{
			global::UnityEngine.RectTransform component = GetComponent<global::UnityEngine.RectTransform>();
			if (component != null && component.GetSiblingIndex() != 0)
			{
				component.SetAsFirstSibling();
			}
		}

		private void InitializeSpriteCache()
		{
			_spriteCache = new global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteType, global::Sekai.Live.NoteCategory), global::UnityEngine.Sprite>();
			AddSpriteToCache(global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteCategory.Long, LongNoteType.@long);
			AddSpriteToCache(global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteCategory.FrictionLong, LongNoteType.@long);
			AddSpriteToCache(global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteCategory.FrictionHideLong, LongNoteType.@long);
			AddSpriteToCache(global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteCategory.Guide, LongNoteType.guide);
			AddSpriteToCache(global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteCategory.GuideEnd, LongNoteType.guide);
			AddSpriteToCache(global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteCategory.GuideHidden, LongNoteType.guide);
			AddSpriteToCache(global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteCategory.Long, LongNoteType.longCritical);
			AddSpriteToCache(global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteCategory.FrictionLong, LongNoteType.longCritical);
			AddSpriteToCache(global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteCategory.FrictionHideLong, LongNoteType.longCritical);
			AddSpriteToCache(global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteCategory.Guide, LongNoteType.guideCritical);
			AddSpriteToCache(global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteCategory.GuideEnd, LongNoteType.guideCritical);
			AddSpriteToCache(global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteCategory.GuideHidden, LongNoteType.guideCritical);
		}

		private void AddSpriteToCache(global::Sekai.Live.NoteType noteType, global::Sekai.Live.NoteCategory noteCategory, LongNoteType longNoteType)
		{
			SpriteType[] spriteTypes = _spriteTypes;
			int num = spriteTypes.Length;
			global::UnityEngine.Sprite value;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					SpriteType spriteType = spriteTypes[(nint)num2];
					if (spriteType.type != longNoteType)
					{
						if (num3 + 1 < num)
						{
							num2 = (uint)(num3 + 1);
							num3++;
							continue;
						}
						value = null;
						break;
					}
					value = spriteType.sprite;
					break;
				}
			}
			else
			{
				value = null;
			}
			global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteType, global::Sekai.Live.NoteCategory), global::UnityEngine.Sprite> spriteCache = _spriteCache;
			(global::Sekai.Live.NoteType, global::Sekai.Live.NoteCategory) tuple = default;
			spriteCache[(noteType, noteCategory)] = value;
		}

		public void HideAllLines()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinePreview> activeLine in _activeLines)
			{
				activeLine.Value.SetActive(flag: false);
				activeLine.Value.ResetForPool();
				_linePool.Add(activeLine.Value);
			}
			_activeLines.Clear();
			_activeLineIds.Clear();
			_prevActiveLineIds.Clear();
		}

		private static int UpperBoundIndexByTicks(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList, long endTicks)
		{
			int num = noteList.Count;
			if (num >= 1)
			{
				int num2 = 0;
				long ticks;
				while (true)
				{
					ticks = noteList[(int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1].ticks;
					if (((ticks <= endTicks) ? (((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1) + 1) : num2) >= ((ticks <= endTicks) ? num : ((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1)))
					{
						break;
					}
					int num3 = ((ticks <= endTicks) ? (((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1) + 1) : num2);
					num = ((ticks <= endTicks) ? num : ((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1));
					num2 = num3;
				}
				return (ticks <= endTicks) ? (((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1) + 1) : num2;
			}
			return 0;
		}

		public void UpdateView(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> musicScoreNotes, long startTicks, long endTicks, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData)
		{
			_activeLineIds.Clear();
			if (musicScoreNotes != null)
			{
				if (musicScoreNotes.Count == 0)
				{
					HidePreviouslyActiveLines();
					_prevActiveLineIds.Clear();
					return;
				}
				if (_cachedParentRectTransform == null)
				{
					HidePreviouslyActiveLines();
					_prevActiveLineIds.Clear();
					return;
				}
				global::UnityEngine.Rect rect = _cachedParentRectTransform.rect;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = MusicScoreMakerData.GetNoteIdCacheOrRebuild();
				int num = UpperBoundIndexByTicks(musicScoreNotes, endTicks);
				if (num >= 1)
				{
					int num2 = 0;
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = musicScoreNotes[num2];
						if (!musicScoreNoteBase.isSkip && musicScoreNoteBase.previousConnectionId == -1 && musicScoreNoteBase.nextConnectionId != -1)
						{
							musicScoreNoteBase.FindConnectedNotes(noteIdCacheOrRebuild, _tempConnectedNotes, isSkip: true);
							global::UnityEngine.Sprite sprite = GetSpriteForMusicScoreNote(musicScoreNoteBase.type, musicScoreNoteBase.category);
							global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> tempConnectedNotes = _tempConnectedNotes;
							int count = tempConnectedNotes.Count;
							if (count + -1 >= 1)
							{
								int num3 = 0;
								while (true)
								{
									AddOrUpdateLineForMusicScoreNote(tempConnectedNotes[num3], _tempConnectedNotes[num3 + 1], startTicks, endTicks, sprite, MusicScoreMakerData, new global::UnityEngine.Vector2
									{
										x = rect.width,
										y = rect.height
									}, num3, count + -1);
									if (num3 + 1 == count + -1)
									{
										break;
									}
									tempConnectedNotes = _tempConnectedNotes;
									num3++;
								}
							}
						}
						if (num2 + 1 == num)
						{
							break;
						}
						num2++;
					}
				}
				HidePreviouslyActiveLines();
				global::System.Collections.Generic.HashSet<int> prevActiveLineIds = _prevActiveLineIds;
				_prevActiveLineIds = _activeLineIds;
				_activeLineIds = prevActiveLineIds;
			}
			else
			{
				HidePreviouslyActiveLines();
				_prevActiveLineIds.Clear();
			}
		}

		private void HidePreviouslyActiveLines()
		{
			_lineIdsToHide.Clear();
			foreach (int prevActiveLineId in _prevActiveLineIds)
			{
				if (!_activeLineIds.Contains(prevActiveLineId))
				{
					_lineIdsToHide.Add(prevActiveLineId);
				}
			}
			global::System.Collections.Generic.List<int> lineIdsToHide = _lineIdsToHide;
			for (int num = 0; num < lineIdsToHide.Count; num++)
			{
				int key = lineIdsToHide[num];
				if (_activeLines.TryGetValue(key, out var value))
				{
					value.SetActive(flag: false);
					value.ResetForPool();
					bool flag = _activeLines.Remove(key);
					_linePool.Add(value);
				}
				lineIdsToHide = _lineIdsToHide;
			}
		}

		private global::UnityEngine.Sprite GetSpriteForMusicScoreNote(global::Sekai.Live.NoteType noteType, global::Sekai.Live.NoteCategory noteCategory)
		{
			global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteType, global::Sekai.Live.NoteCategory), global::UnityEngine.Sprite> spriteCache = _spriteCache;
			(global::Sekai.Live.NoteType, global::Sekai.Live.NoteCategory) tuple = default;
			global::UnityEngine.Sprite value;
			return (!spriteCache.TryGetValue((noteType, noteCategory), out value)) ? null : value;
		}

		private void AddOrUpdateLineForMusicScoreNote(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase nextNote, long startTicks, long endTicks, global::UnityEngine.Sprite sprite, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, global::UnityEngine.Vector2 parentSize, int index, int indexMax)
		{
			int num = ((note.ticks < endTicks) ? (((nextNote.ticks > startTicks) ? 1 : 0) & 1) : 0);
			bool isSelected;
			if (!MusicScoreMakerData.SelectedNoteTargetIdSet.Contains(note.id))
			{
				if (MusicScoreMakerData.SelectedNoteTargetIdSet.Contains(nextNote.id))
				{
					isSelected = true;
				}
				else
				{
					if (num == 0)
					{
						return;
					}
					isSelected = false;
				}
			}
			else
			{
				isSelected = true;
			}
			(global::UnityEngine.Vector2, global::UnityEngine.Vector2) tuple = CalcPreviewEdgePositionsForMusicScoreNote(note, startTicks, endTicks, parentSize, MusicScoreMakerData);
			(global::UnityEngine.Vector2, global::UnityEngine.Vector2) tuple2 = CalcPreviewEdgePositionsForMusicScoreNote(nextNote, startTicks, endTicks, parentSize, MusicScoreMakerData);
			int id = nextNote.id;
			global::Sekai.Live.NoteLineType noteLineType = note.noteLineType;
			LongNoteLinePreview orCreateLine = GetOrCreateLine(note.id);
			if (orCreateLine is null)
			{
				throw new global::System.NullReferenceException();
			}
			orCreateLine.UpdateView(new LongNoteLinePreview.ViewData
			{
				ParentId = id,
				StartLeft = tuple.Item1,
				StartRight = tuple.Item2,
				EndLeft = tuple2.Item1,
				EndRight = tuple2.Item2,
				LineType = noteLineType,
				Sprite = sprite,
				Index = index,
				IndexMax = indexMax
			}, isSelected);
			bool flag = _activeLineIds.Add(note.id);
		}

		private (global::UnityEngine.Vector2 left, global::UnityEngine.Vector2 right) CalcPreviewEdgePositionsForMusicScoreNote(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note, long startTicks, long endTicks, global::UnityEngine.Vector2 parentSizeDelta, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData)
		{
			long ticks = note.ticks;
			int laneCount = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCount;
			int laneStart = note.laneStart;
			int laneEnd = note.laneEnd;
			global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNoteOperation(MusicScoreMakerData, ref ticks, ref laneStart, ref laneEnd, note);
			float num = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNormalizedPositionFromTicks(startTicks, endTicks, ticks);
			(global::UnityEngine.Vector2, global::UnityEngine.Vector2) result = default;
			result = (new global::UnityEngine.Vector2
			{
				x = parentSizeDelta.x / (float)laneCount * (float)laneStart - parentSizeDelta.x * 0.5f,
				y = parentSizeDelta.y * num - parentSizeDelta.y * 0.5f
			}, new global::UnityEngine.Vector2
			{
				x = parentSizeDelta.x / (float)laneCount * (float)(laneEnd + 1) - parentSizeDelta.x * 0.5f,
				y = parentSizeDelta.y * num - parentSizeDelta.y * 0.5f
			});
			return result;
		}

		private LongNoteLinePreview GetOrCreateLine(int id)
		{
			LongNoteLinePreview longNoteLinePreview;
			if (_activeLines.TryGetValue(id, out var value))
			{
				longNoteLinePreview = value;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinePreview> linePool = _linePool;
				int count = linePool.Count;
				if (count >= 1)
				{
					longNoteLinePreview = linePool[count + -1];
					_linePool.RemoveAt(count + -1);
				}
				else
				{
					longNoteLinePreview = CreateNewLineInstance();
				}
				_activeLines[id] = longNoteLinePreview;
			}
			return longNoteLinePreview;
		}

		private LongNoteLinePreview CreateNewLineInstance()
		{
			LongNoteLinePreview longNoteLinePreview = UnityEngine.Object.Instantiate(_longNoteLinePreviewPrefab, transform);
			longNoteLinePreview.Setup();
			return longNoteLinePreview;
		}

		public int FindRayHitNoteLine(global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			foreach (LongNoteLinePreview value in _activeLines.Values)
			{
				if (!value.IsPointerOver(pointerEventData))
				{
					continue;
				}
				return value.NoteId;
			}
			return int.MinValue;
		}
	}
}
