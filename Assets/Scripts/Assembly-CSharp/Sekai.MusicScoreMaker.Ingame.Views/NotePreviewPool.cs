using System;
using System.Collections.Generic;
using CP;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class NotePreviewPool
	{
		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> _noteDict;

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> _poolList;

		private const int DefaultPoolCount = 50;

		private readonly int _basePoolCount;

		private NotePreview _notePrefab;

		private int _nextSpawnIndex;

		private global::UnityEngine.Transform _parent;

		private global::UnityEngine.RectTransform _parentRectTransform;

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> _sortedNoteList;

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreviewWithX> _sortList;

		private ParentRectContext _cachedParentRectContext;

		private bool _siblingIndicesDirty;

		private bool _hideNoInGameSprite;

		private float _noteScaleMultiplier = 1f;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> NoteDict => _noteDict;

		public int ShowNoteCount
		{
			get
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview>.ValueCollection.Enumerator enumerator = _noteDict.Values.GetEnumerator();
				int num = 0;
				try
				{
					while (enumerator.MoveNext())
					{
						num = ((enumerator.Current.NoteId != int.MinValue) ? (num + 1) : num);
					}
					return num;
				}
				finally
				{
					enumerator.Dispose();
				}
			}
		}

		public void RefreshParentRectCache()
		{
			if (!(_parentRectTransform == null))
			{
				global::UnityEngine.Rect rect = _parentRectTransform.rect;
				global::UnityEngine.Vector3 position = _parentRectTransform.position;
				_cachedParentRectContext = new ParentRectContext
				{
					Width = rect.width,
					Height = rect.height,
					Position = 
					{
						x = position.x,
						y = position.y
					}
				};
			}
		}

		public void SetHideNoInGameSprite(bool hide)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> noteDict = _noteDict;
			_hideNoInGameSprite = hide;
			foreach (NotePreview value in noteDict.Values)
			{
				if (value != null)
				{
					value.SetHideNoInGameSprite(hide);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> poolList = _poolList;
			for (int num = 0; num < poolList.Count; num++)
			{
				if (poolList[num] != null)
				{
					_poolList[num].SetHideNoInGameSprite(hide);
				}
				poolList = _poolList;
			}
		}

		public void SetNoteScaleMultiplier(float multiplier)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> noteDict = _noteDict;
			_noteScaleMultiplier = multiplier;
			foreach (NotePreview value in noteDict.Values)
			{
				if (value != null)
				{
					value.SetNoteScaleMultiplier(multiplier);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> poolList = _poolList;
			for (int num = 0; num < poolList.Count; num++)
			{
				if (poolList[num] != null)
				{
					_poolList[num].SetNoteScaleMultiplier(multiplier);
				}
				poolList = _poolList;
			}
		}

		public NotePreviewPool(NotePreview notePrefab, global::UnityEngine.Transform parent, int poolCount = 50)
		{
			string message;
			string paramName;
			if (!(notePrefab == null))
			{
				if (!(parent == null))
				{
					_parent = parent;
					_basePoolCount = poolCount;
					if (parent is not null)
					{
						_parentRectTransform = parent as global::UnityEngine.RectTransform;
						global::UnityEngine.RectTransform rectTransform = parent as global::UnityEngine.RectTransform;
					}
					else
					{
						_parentRectTransform = null;
					}
					_notePrefab = notePrefab;
					_noteDict = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview>();
					_poolList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview>(_basePoolCount);
					_sortedNoteList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview>(_basePoolCount);
					_sortList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreviewWithX>(_basePoolCount);
					if (_basePoolCount < 1)
					{
						return;
					}
					int num = 0;
					while (true)
					{
						NotePreview item = CreateNotePreview();
						_poolList.Add(item);
						if (num + 1 >= _basePoolCount)
						{
							break;
						}
						num++;
					}
					return;
				}
				message = "ノーツの親オブジェクトが設定されていません";
				paramName = "parent";
			}
			else
			{
				message = "ノーツのプレハブが設定されていません";
				paramName = "notePrefab";
			}
			throw new global::System.ArgumentNullException(paramName, message);
		}

		public void Release(int noteId)
		{
			if (noteId != int.MinValue && _noteDict.TryGetValue(noteId, out var value))
			{
				value.Release();
				bool flag = _noteDict.Remove(noteId);
				_poolList.Add(value);
			}
		}

		public void Dispose()
		{
			if (_parent != null)
			{
				_parent.gameObject.SetActive(value: false);
			}
			foreach (NotePreview value in _noteDict.Values)
			{
				if (!(value == null))
				{
					value.Dispose();
					global::CP.GameObjectUtility.Destroy(value.gameObject);
				}
			}
			foreach (NotePreview pool in _poolList)
			{
				if (!(pool == null))
				{
					pool.Dispose();
					global::CP.GameObjectUtility.Destroy(pool.gameObject);
				}
			}
			_noteDict.Clear();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> poolList = _poolList;
			int count = poolList.Count;
			poolList.Clear();
			_notePrefab = null;
			_parent = null;
		}

		public void UpdateOrSpawn(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase noteBase, long startTicks, long endTicks, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData)
		{
			UpdateOrSpawn(noteBase, startTicks, endTicks, MusicScoreMakerData, null);
		}

		public void UpdateOrSpawn(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase noteBase, long startTicks, long endTicks, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, float? customMusicScoreScale)
		{
			float currentMusicScoreScale = ((!customMusicScoreScale.HasValue) ? global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreScale() : customMusicScoreScale.GetValueOrDefault());
			if (_noteDict.TryGetValue(noteBase.id, out var value))
			{
				global::UnityEngine.RectTransform parentRectTransform = _parentRectTransform;
				ParentRectContext cachedParentRectContext = _cachedParentRectContext;
				ParentRectContext? parentRectContext = null;
				parentRectContext = cachedParentRectContext;
				value.Show(noteBase, startTicks, endTicks, MusicScoreMakerData, parentRectTransform, currentMusicScoreScale, in parentRectContext);
			}
			else
			{
				Spawn(noteBase, startTicks, endTicks, MusicScoreMakerData, currentMusicScoreScale);
				_siblingIndicesDirty = true;
			}
		}

		private void Spawn(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase noteBase, long startTicks, long endTicks, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, float currentMusicScoreScale)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> poolList = _poolList;
			int count = poolList.Count;
			NotePreview notePreview;
			if (count >= 1)
			{
				notePreview = poolList[count + -1];
				_poolList.RemoveAt(count + -1);
			}
			else
			{
				notePreview = CreateNotePreview();
			}
			_noteDict[noteBase.id] = notePreview;
			ParentRectContext cachedParentRectContext = _cachedParentRectContext;
			global::UnityEngine.RectTransform parentRectTransform = _parentRectTransform;
			ParentRectContext? parentRectContext = null;
			notePreview.Show(noteBase, startTicks, endTicks, MusicScoreMakerData, parentRectTransform, currentMusicScoreScale, new ParentRectContext?(cachedParentRectContext));
		}

		private NotePreview CreateNotePreview()
		{
			NotePreview notePreview = global::CP.GameObjectUtility.Instantiate(_notePrefab, _parent);
			if (notePreview == null)
			{
				global::CP.LogUtility.LogError("_notePrefabの生成に失敗しました");
				notePreview = null;
			}
			else
			{
				notePreview.Setup();
				notePreview.SetHideNoInGameSprite(_hideNoInGameSprite);
				notePreview.SetNoteScaleMultiplier(_noteScaleMultiplier);
			}
			return notePreview;
		}

		public void RefreshSiblingIndices()
		{
			if (_siblingIndicesDirty)
			{
				_siblingIndicesDirty = false;
				UpdateSiblingIndices();
			}
		}

		public void MarkSiblingIndicesDirty()
		{
			_siblingIndicesDirty = true;
		}

		private void UpdateSiblingIndices()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreviewWithX> sortList = _sortList;
			int count = sortList.Count;
			sortList.Clear();
			foreach (NotePreview value in _noteDict.Values)
			{
				if (value.NoteId != int.MinValue)
				{
					global::UnityEngine.Vector3 position = value.transform.position;
					_sortList.Add(new NotePreviewWithX
					{
						note = value,
						x = position.x
					});
				}
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreviewWithX> sortList2 = _sortList;
			int count2 = sortList2.Count;
			if (count2 == 0)
			{
				return;
			}
			sortList2.Sort((NotePreviewWithX a, NotePreviewWithX b) =>
			{
				int num5 = (a.note._noteBase?.ticks ?? long.MaxValue).CompareTo(b.note._noteBase?.ticks ?? long.MaxValue);
				if (num5 == 0)
				{
					num5 = ((float)a.x).CompareTo(b.x);
					if (num5 != 0)
					{
						return num5;
					}
					num5 = a.note.NoteId.CompareTo(b.note.NoteId);
				}
				return num5;
			});
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> sortedNoteList = _sortedNoteList;
			int count3 = sortedNoteList.Count;
			sortedNoteList.Clear();
			if (count2 >= 1)
			{
				int num = 0;
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Views.NotePreviewWithX> sortList3 = _sortList;
					_sortedNoteList.Add(sortList3[num].note);
					if (count2 == num + 1)
					{
						break;
					}
					num++;
				}
			}
			if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.DrawSmallerTickToBack)
			{
				if (count2 < 1)
				{
					return;
				}
				int num2 = 0;
				while (true)
				{
					if (num2 + 1 != _sortedNoteList[num2].transform.GetSiblingIndex())
					{
						_sortedNoteList[num2].transform.SetSiblingIndex(num2 + 1);
					}
					if (count2 == num2 + 1)
					{
						break;
					}
					num2++;
				}
			}
			else
			{
				if (count2 + -1 < 0)
				{
					return;
				}
				int num3 = count2 + -1;
				int num4 = 1;
				while (true)
				{
					if (num4 != _sortedNoteList[num3].transform.GetSiblingIndex())
					{
						_sortedNoteList[num3].transform.SetSiblingIndex(num4);
					}
					if (num3 + -1 < 0)
					{
						break;
					}
					num3 += -1;
					num4++;
				}
			}
		}

		public void ReleaseAll()
		{
			foreach (NotePreview value in _noteDict.Values)
			{
				value.Release();
				_poolList.Add(value);
			}
			_noteDict.Clear();
		}
	}
}
