using System;
using System.Collections.Generic;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class InvalidPlacementMarkersView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _prefab;

		[global::UnityEngine.SerializeField]
		private float _height = 6f;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.RectTransform> _instances = new global::System.Collections.Generic.List<global::UnityEngine.RectTransform>(64);

		private global::UnityEngine.RectTransform _container;

		private bool _disposed;

		private global::UnityEngine.Vector2 _cachedPosition;

		private global::UnityEngine.Vector2 _cachedSize;

		private long _lastStartTicks = long.MinValue;

		private long _lastEndTicks = long.MinValue;

		private int _lastInvalidPlacementCount = -1;

		private int _lastVisiblePlacementsHash;

		private void ResetCache()
		{
			_lastStartTicks = long.MinValue;
			_lastEndTicks = long.MinValue;
			_lastInvalidPlacementCount = -1;
			_lastVisiblePlacementsHash = 0;
		}

		private bool ShouldSkipUpdate(long startTicks, long endTicks, int count, int visiblePlacementsHash)
		{
			if (_lastStartTicks == startTicks)
			{
				if (_lastEndTicks != endTicks)
				{
					return false;
				}
				if (_lastInvalidPlacementCount != count)
				{
					return false;
				}
				return _lastVisiblePlacementsHash == visiblePlacementsHash;
			}
			return false;
		}

		private void UpdateCache(long startTicks, long endTicks, int count, int visiblePlacementsHash)
		{
			_lastStartTicks = startTicks;
			_lastEndTicks = endTicks;
			_lastInvalidPlacementCount = count;
			_lastVisiblePlacementsHash = visiblePlacementsHash;
		}

		public void Setup()
		{
			if (_disposed)
			{
				_disposed = false;
			}
			global::UnityEngine.Transform transform = base.transform;
			if (transform is not null)
			{
				_container = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				_container = null;
			}
			bool disposed = _disposed;
			_lastStartTicks = long.MinValue;
			_lastEndTicks = long.MinValue;
			_lastInvalidPlacementCount = -1;
			_lastVisiblePlacementsHash = 0;
			if (!disposed)
			{
				SetActiveRange(0);
				_lastInvalidPlacementCount = -1;
				_lastVisiblePlacementsHash = 0;
				_lastStartTicks = long.MinValue;
				_lastEndTicks = long.MinValue;
			}
		}

		public void Setup(global::UnityEngine.RectTransform container, global::UnityEngine.GameObject prefab, float height)
		{
			_container = container;
			_prefab = prefab;
			bool disposed = _disposed;
			_height = height;
			if (disposed)
			{
				_disposed = false;
			}
			_lastStartTicks = long.MinValue;
			_lastEndTicks = long.MinValue;
			_lastInvalidPlacementCount = -1;
			_lastVisiblePlacementsHash = 0;
			SetActiveRange(0);
			_lastInvalidPlacementCount = -1;
			_lastVisiblePlacementsHash = 0;
			_lastStartTicks = long.MinValue;
			_lastEndTicks = long.MinValue;
		}

		public void UpdateMarkers(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore, long startTicks, long endTicks)
		{
			if (_disposed)
			{
				return;
			}
			bool flag = _prefab == null;
			int num;
			if (musicScore != null)
			{
				if (flag)
				{
					num = 0;
				}
				else
				{
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements = musicScore.InvalidPlacements;
					if (invalidPlacements == null)
					{
						num = 0;
					}
					else
					{
						int count = invalidPlacements.Count;
						int num3;
						if (count >= 1)
						{
							int num2 = 0;
							num3 = 0;
							while (true)
							{
								global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo invalidPlacementInfo = invalidPlacements[num2];
								global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType type = invalidPlacementInfo.Type;
								long ticks = invalidPlacementInfo.Ticks;
								long num4;
								int num5;
								if ((uint)type <= 7u)
								{
									if ((((((uint)(1 << (int)type) >> 1) & 3) << 1) | ((((uint)(1 << (int)type) >> 6) & 3) << 6)) == 0)
									{
										num4 = ticks;
										num5 = 0;
									}
									else
									{
										num4 = invalidPlacementInfo.EndTicks;
										num5 = 1;
									}
								}
								else
								{
									num4 = ticks;
									num5 = 0;
								}
								if (ticks <= endTicks && num4 >= startTicks)
								{
									int overlapLaneStart = invalidPlacementInfo.OverlapLaneStart;
									int num6 = ((((overlapLaneStart & 0x7FFFFFF) + ((((int)(ticks & 0x3FFFFFL) << 5) - (int)(ticks & 0x7FFFFFFL)) & 0x7FFFFFF)) & 0x7FFFFFF) << 5) - (overlapLaneStart + (((int)(ticks & 0x7FFFFFFL) << 5) - (int)(ticks & 0x7FFFFFFFL))) + invalidPlacementInfo.OverlapLaneEnd;
									int num7;
									if (num5 == 0)
									{
										num7 = num6;
									}
									else
									{
										int num8 = (int)invalidPlacementInfo.EndTicks;
										num7 = ((((int)((ulong)invalidPlacementInfo.EndTicks >> 32) & 0x7FFFFFFF) ^ (num8 & 0x7FFFFFFF)) & 0x7FFFFFFF) + num6 * 53;
									}
									num3 = num7 + num3 * 397;
								}
								if (count == num2 + 1)
								{
									break;
								}
								num2++;
							}
						}
						else
						{
							num3 = 0;
						}
						if (_lastStartTicks == startTicks && _lastEndTicks == endTicks && _lastInvalidPlacementCount == count && _lastVisiblePlacementsHash == num3)
						{
							return;
						}
						_lastInvalidPlacementCount = count;
						_lastVisiblePlacementsHash = num3;
						global::UnityEngine.RectTransform container = _container;
						_lastStartTicks = startTicks;
						_lastEndTicks = endTicks;
						global::UnityEngine.Transform container2;
						if (container != null)
						{
							container2 = _container;
						}
						else
						{
							container2 = transform;
							if (!(container2 is global::UnityEngine.RectTransform))
							{
								throw new global::System.NullReferenceException();
							}
						}
						global::UnityEngine.Rect rect = ((global::UnityEngine.RectTransform)container2).rect;
						global::UnityEngine.Vector2 anchoredPosition = ((global::UnityEngine.RectTransform)container2).anchoredPosition;
						if (count >= 1)
						{
							int num9 = 0;
							num = 0;
							global::UnityEngine.Transform parent = container2;
							while (true)
							{
								global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo invalidPlacementInfo2 = invalidPlacements[num9];
								global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType type2 = invalidPlacementInfo2.Type;
								if ((uint)(type2 + -3) >= 3u)
								{
									long ticks2 = invalidPlacementInfo2.Ticks;
									long num10;
									int num11;
									if ((uint)type2 <= 7u)
									{
										if ((((((uint)(1 << (int)type2) >> 1) & 3) << 1) | ((((uint)(1 << (int)type2) >> 6) & 3) << 6)) == 0)
										{
											num10 = ticks2;
											num11 = 0;
										}
										else
										{
											num10 = invalidPlacementInfo2.EndTicks;
											num11 = 1;
										}
									}
									else
									{
										num10 = ticks2;
										num11 = 0;
									}
									if (ticks2 <= endTicks && num10 >= startTicks)
									{
										global::UnityEngine.RectTransform orCreate = GetOrCreate(num, (global::UnityEngine.RectTransform)parent);
										float y;
										float x;
										float y2;
										float x2;
										if (num11 != 0)
										{
											(float, float) tuple = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewCenterXAndWidth(0, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1, rect.width);
											float num12 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(startTicks, endTicks, new global::UnityEngine.Vector2
											{
												x = rect.width,
												y = rect.height
											}, anchoredPosition, ticks2);
											float num13 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(startTicks, endTicks, new global::UnityEngine.Vector2
											{
												x = rect.width,
												y = rect.height
											}, anchoredPosition, num10);
											float height = _height;
											float item = tuple.Item1;
											float num14 = (num12 + num13) * 0.5f;
											float item2 = tuple.Item2;
											y = ((!(global::System.Math.Abs(num13 - num12) > height)) ? height : global::System.Math.Abs(num13 - num12));
											x = item2;
											y2 = num14;
											x2 = item;
										}
										else
										{
											(float, float) tuple2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewCenterXAndWidth(invalidPlacementInfo2.OverlapLaneStart, invalidPlacementInfo2.OverlapLaneEnd, rect.width);
											y2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(startTicks, endTicks, new global::UnityEngine.Vector2
											{
												x = rect.width,
												y = rect.height
											}, anchoredPosition, ticks2);
											y = _height;
											float item3 = tuple2.Item1;
											x = tuple2.Item2;
											x2 = item3;
										}
										_cachedPosition = new global::UnityEngine.Vector2
										{
											x = x2,
											y = y2
										};
										orCreate.anchoredPosition = new global::UnityEngine.Vector2
										{
											x = x2,
											y = y2
										};
										_cachedSize = new global::UnityEngine.Vector2
										{
											x = x,
											y = y
										};
										orCreate.sizeDelta = new global::UnityEngine.Vector2
										{
											x = x,
											y = y
										};
										num++;
										parent = container2;
									}
								}
								if (count == num9 + 1)
								{
									break;
								}
								num9++;
							}
						}
						else
						{
							num = 0;
						}
					}
				}
			}
			else
			{
				num = 0;
			}
			SetActiveRange(num);
		}

		public void Clear()
		{
			if (!_disposed)
			{
				SetActiveRange(0);
				_lastStartTicks = long.MinValue;
				_lastEndTicks = long.MinValue;
				_lastInvalidPlacementCount = -1;
				_lastVisiblePlacementsHash = 0;
			}
		}

		public void Dispose()
		{
			if (_disposed)
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> instances = _instances;
			for (int num = 0; num < instances.Count; num++)
			{
				global::UnityEngine.RectTransform rectTransform = instances[num];
				if (!(rectTransform == null) && !(rectTransform.gameObject == null))
				{
					UnityEngine.Object.Destroy(rectTransform.gameObject);
				}
				instances = _instances;
			}
			instances.Clear();
			_container = null;
			_prefab = null;
			_lastInvalidPlacementCount = -1;
			_lastVisiblePlacementsHash = 0;
			_lastStartTicks = long.MinValue;
			_lastEndTicks = long.MinValue;
			_disposed = true;
		}

		private void OnDestroy()
		{
			Dispose();
		}

		private global::UnityEngine.RectTransform GetOrCreate(int index, global::UnityEngine.RectTransform parent)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> instances = _instances;
			global::UnityEngine.RectTransform rectTransform;
			if (instances.Count > index && instances[index] != null)
			{
				rectTransform = _instances[index];
				if (!rectTransform.gameObject.activeSelf)
				{
					rectTransform.gameObject.SetActive(value: true);
				}
			}
			else
			{
				global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(_prefab, parent);
				global::UnityEngine.Transform transform = gameObject.transform;
				rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
				if (rectTransform == null)
				{
					rectTransform = gameObject.AddComponent<global::UnityEngine.RectTransform>();
					rectTransform.SetParent(parent, worldPositionStays: false);
				}
				global::System.Collections.Generic.List<global::UnityEngine.RectTransform> instances2 = _instances;
				if (instances2.Count > index)
				{
					instances2[index] = rectTransform;
				}
				else
				{
					instances2.Add(rectTransform);
				}
			}
			return rectTransform;
		}

		private void SetActiveRange(int activeCount)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> instances = _instances;
			for (int num = 0; num < instances.Count; num++)
			{
				global::UnityEngine.RectTransform rectTransform = instances[num];
				if (!(rectTransform == null))
				{
					global::UnityEngine.GameObject gameObject = rectTransform.gameObject;
					if (num < activeCount != gameObject.activeSelf)
					{
						gameObject.SetActive(num < activeCount);
					}
				}
				instances = _instances;
			}
		}

		private static bool IsRangeType(global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType type)
		{
			if ((uint)(type + -1) <= 6u)
			{
				return ((99u >> (int)(type + -1)) & 1) != 0;
			}
			return false;
		}
	}
}
