using System;
using System.Collections.Generic;
using CP;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreMinimapView : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IDragHandler
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RawImage _rawImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material _minimapMaterial;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _previewRectTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite _viewportFrameSprite;

		private const int TEXTURE_WIDTH = 72;

		private const int LANE_PIXEL_WIDTH = 6;

		private const int PIXELS_PER_BEAT = 2;

		private const int MAX_TEXTURE_HEIGHT = 4096;

		private const int MIN_TEXTURE_HEIGHT = 64;

		private const long TICKS_PER_PIXEL = 240L;

		private const int NOTE_HEIGHT_PIXELS = 2;

		private const int DISPLAY_RANGE_BARS = 30;

		private static readonly global::UnityEngine.Color32 ColorNoteNormal = new global::UnityEngine.Color32
		{
			r = 226,
			g = 241,
			b = byte.MaxValue,
			a = byte.MaxValue
		};

		private static readonly global::UnityEngine.Color32 ColorNoteNormalCritical = new global::UnityEngine.Color32
		{
			r = 247,
			g = 196,
			b = 60,
			a = byte.MaxValue
		};

		private static readonly global::UnityEngine.Color32 ColorNoteFlick = new global::UnityEngine.Color32
		{
			r = 248,
			g = 154,
			b = 194,
			a = byte.MaxValue
		};

		private static readonly global::UnityEngine.Color32 ColorNoteFlickCritical = new global::UnityEngine.Color32
		{
			r = 247,
			g = 196,
			b = 60,
			a = byte.MaxValue
		};

		private static readonly global::UnityEngine.Color32 ColorNoteLong = new global::UnityEngine.Color32
		{
			r = 91,
			g = 225,
			b = 155,
			a = byte.MaxValue
		};

		private static readonly global::UnityEngine.Color32 ColorNoteLongCritical = new global::UnityEngine.Color32
		{
			r = 247,
			g = 196,
			b = 60,
			a = byte.MaxValue
		};

		private static readonly global::UnityEngine.Color32 ColorNoteGuide = new global::UnityEngine.Color32
		{
			r = 91,
			g = 225,
			b = 155,
			a = 102
		};

		private static readonly global::UnityEngine.Color32 ColorNoteGuideCritical = new global::UnityEngine.Color32
		{
			r = 247,
			g = 196,
			b = 60,
			a = 102
		};

		private static readonly global::UnityEngine.Color32 ColorLongBand = new global::UnityEngine.Color32
		{
			r = 91,
			g = 225,
			b = 155,
			a = 179
		};

		private static readonly global::UnityEngine.Color32 ColorLongBandCritical = new global::UnityEngine.Color32
		{
			r = 247,
			g = 196,
			b = 60,
			a = 179
		};

		private static readonly global::UnityEngine.Color32 ColorBarLine = new global::UnityEngine.Color32
		{
			r = byte.MaxValue,
			g = byte.MaxValue,
			b = byte.MaxValue,
			a = 60
		};

		private static readonly global::UnityEngine.Color32 ColorBackground = default;

		private static readonly global::UnityEngine.Color ViewportFrameColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 0.294f,
			b = 0.518f,
			a = 1f
		};

		private const float VIEWPORT_FRAME_MARGIN = 6f;

		private global::UnityEngine.Texture2D _minimapTexture;

		private global::UnityEngine.Color32[] _pixelBuffer;

		private global::UnityEngine.Material _materialInstance;

		private global::UnityEngine.UI.Image _viewportFrameImage;

		private global::UnityEngine.RectTransform _viewportFrameRect;

		private readonly global::UnityEngine.Vector3[] _previewCorners = new global::UnityEngine.Vector3[4];

		private readonly global::UnityEngine.Vector3[] _parentCorners = new global::UnityEngine.Vector3[4];

		private float _cachedViewportStart = -1f;

		private float _cachedViewportEnd = -1f;

		private bool _isDirty;

		private int _currentTextureHeight;

		private long _cachedMaxTicks;

		private bool _isSetup;

		private long _displayStartTicks;

		private long _displayEndTicks;

		private long _displayRangeTicks;

		private long _lastRebuildStartTicks = -1L;

		private long _cachedDataFingerprint;

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent IsMusicPlayingEventCache = new global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent();

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent GetMusicScoreMakerDataEventCache = new global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent();

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent SetFocusTicksEventCache = new global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent();

		public void Setup()
		{
			if (!(_rawImage == null) && !(_minimapMaterial == null))
			{
				_materialInstance = new global::UnityEngine.Material(_minimapMaterial);
				_rawImage.material = _materialInstance;
				CreateViewportFrame();
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent>(OnMaxTicksCacheInvalidated);
				_isDirty = true;
				_isSetup = true;
			}
		}

		public void Dispose()
		{
			_isSetup = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent>(OnMaxTicksCacheInvalidated);
			if (_rawImage != null)
			{
				_rawImage.texture = null;
				_rawImage.material = null;
			}
			if (_minimapTexture != null)
			{
				UnityEngine.Object.Destroy(_minimapTexture);
				_minimapTexture = null;
			}
			if (_materialInstance != null)
			{
				UnityEngine.Object.Destroy(_materialInstance);
				_materialInstance = null;
			}
			if (_viewportFrameImage != null)
			{
				UnityEngine.Object.Destroy(_viewportFrameImage.gameObject);
				_viewportFrameImage = null;
				_viewportFrameRect = null;
			}
			_pixelBuffer = null;
		}

		public void UpdateView()
		{
			if (!_isSetup)
			{
				return;
			}
			UpdateDisplayRange();
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(GetMusicScoreMakerDataEventCache);
			if (musicScoreMakerData != null)
			{
				long num = ComputeDataFingerprint(musicScoreMakerData);
				if (num != _cachedDataFingerprint)
				{
					_isDirty = true;
					_cachedDataFingerprint = num;
				}
			}
			if (!_isDirty)
			{
				long lastRebuildStartTicks = _lastRebuildStartTicks;
				if ((ulong)lastRebuildStartTicks >> 63 << 63 != 0L)
				{
					goto IL_01b1;
				}
				if (_displayStartTicks == lastRebuildStartTicks)
				{
					UpdateViewportIndicator();
					return;
				}
				_isDirty = true;
			}
			if (!RebuildTexture(musicScoreMakerData))
			{
				UpdateViewportIndicator();
				return;
			}
			_isDirty = false;
			IL_01b1:
			UpdateViewportIndicator();
		}

		private void LateUpdate()
		{
			if (_isSetup)
			{
				UpdateDisplayRange();
			}
		}

		private void UpdateDisplayRange()
		{
			long musicScoreTicksMax = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreTicksMax();
			long focusTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks();
			_displayRangeTicks = 57600L;
			_cachedMaxTicks = musicScoreTicksMax;
			double num = ((musicScoreTicksMax < 1L) ? 0.0 : ((double)((float)focusTicks / (float)musicScoreTicksMax * 57600f)));
			long num2 = focusTicks;
			long num3;
			if (num == double.PositiveInfinity)
			{
				num3 = long.MinValue;
			}
			else
			{
				double num4 = num;
				num3 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue)));
			}
			_displayStartTicks = num2 - num3;
			long num5 = focusTicks;
			long num6;
			if (num == double.PositiveInfinity)
			{
				num6 = long.MinValue;
			}
			else
			{
				double num7 = num;
				num6 = ((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue)));
			}
			_displayEndTicks = num5 - num6 + 57600L;
			long num8 = focusTicks;
			long num9;
			if (num == double.PositiveInfinity)
			{
				num9 = long.MinValue;
			}
			else
			{
				double num10 = num;
				num9 = ((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue)));
			}
			long num14;
			if (num8 - num9 >= 0L)
			{
				long num11 = focusTicks;
				long num12;
				if (num == double.PositiveInfinity)
				{
					num12 = long.MinValue;
				}
				else
				{
					double num13 = num;
					num12 = ((num13 != num13) ? 0L : ((!(num13 < 9.223372036854776E+18)) ? long.MaxValue : ((num13 > -9.223372036854776E+18) ? ((long)num13) : long.MinValue)));
				}
				num14 = num11 - num12 + 57600L;
			}
			else
			{
				_displayStartTicks = 0L;
				_displayEndTicks = 57600L;
				num14 = 57600L;
			}
			if (musicScoreTicksMax >= 1L && num14 > musicScoreTicksMax)
			{
				_displayStartTicks = ((musicScoreTicksMax <= 57599L) ? 0L : (musicScoreTicksMax + -57600L));
				_displayEndTicks = musicScoreTicksMax;
			}
			if (musicScoreTicksMax < 1L != musicScoreTicksMax < 57600L)
			{
				_displayStartTicks = 0L;
				_displayEndTicks = musicScoreTicksMax;
				_displayRangeTicks = musicScoreTicksMax;
			}
		}

		private void OnMaxTicksCacheInvalidated(global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent evt)
		{
			_isDirty = true;
		}

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			HandlePointerInput(eventData);
		}

		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			HandlePointerInput(eventData);
		}

		private bool RebuildTexture(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data)
		{
			if (data != null)
			{
				long displayRangeTicks = _displayRangeTicks;
				if (displayRangeTicks < 1L)
				{
					return false;
				}
				if (!(_minimapTexture == null))
				{
					if (_currentTextureHeight != (int)(((int)(((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL)) >= 4096) ? 4096 : (((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL))))
					{
						CreateOrResizeTexture((int)(((int)(((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL)) >= 4096) ? 4096 : (((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL))));
					}
				}
				else
				{
					CreateOrResizeTexture((int)(((int)(((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL)) >= 4096) ? 4096 : (((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL))));
				}
				_lastRebuildStartTicks = _displayStartTicks;
				ClearPixelBuffer();
				DrawBarLines(data.MusicScoreEventDataList, (int)(((int)(((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL)) >= 4096) ? 4096 : (((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL))));
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = data.NoteList;
				if (noteList != null)
				{
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = data.GetNoteIdCacheOrRebuild();
					if (noteList.Count >= 1)
					{
						int num = 0;
						while (true)
						{
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = noteList[num];
							if (musicScoreNoteBase.nextConnectionId != -1)
							{
								DrawLongNoteBand(musicScoreNoteBase, noteIdCacheOrRebuild, (int)(((int)(((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL)) >= 4096) ? 4096 : (((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL))));
							}
							DrawNote(musicScoreNoteBase, (int)(((int)(((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL)) >= 4096) ? 4096 : (((int)(((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL) <= 64) ? 64 : (((ulong)displayRangeTicks / 240uL) & 0xFFFFFFFFL))));
							if (num + 1 >= noteList.Count)
							{
								break;
							}
							num++;
						}
					}
				}
				_minimapTexture.SetPixels32(_pixelBuffer);
				_minimapTexture.Apply(updateMipmaps: false);
				return true;
			}
			return false;
		}

		private static int CalculateTextureHeight(long rangeTicks)
		{
			return (int)(((int)(((int)((rangeTicks / 240L) & 0xFFFFFFFFL) <= 64) ? 64 : ((rangeTicks / 240L) & 0xFFFFFFFFL)) >= 4096) ? 4096 : (((int)((rangeTicks / 240L) & 0xFFFFFFFFL) <= 64) ? 64 : ((rangeTicks / 240L) & 0xFFFFFFFFL)));
		}

		private void CreateOrResizeTexture(int textureHeight)
		{
			if (_minimapTexture != null)
			{
				UnityEngine.Object.Destroy(_minimapTexture);
			}
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(72, textureHeight, global::UnityEngine.TextureFormat.RGBA32, mipChain: false);
			texture2D.filterMode = global::UnityEngine.FilterMode.Point;
			texture2D.wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
			_minimapTexture = texture2D;
			_rawImage.texture = _minimapTexture;
			_currentTextureHeight = textureHeight;
			_pixelBuffer = new global::UnityEngine.Color32[textureHeight * 72];
		}

		private void ClearPixelBuffer()
		{
			global::UnityEngine.Color32[] pixelBuffer = _pixelBuffer;
			for (long num = 0L; num < pixelBuffer.Length; num++)
			{
				pixelBuffer[(nint)num] = ColorBackground;
				pixelBuffer = _pixelBuffer;
			}
		}

		private void DrawNote(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note, int textureHeight)
		{
			if (note.isSkip)
			{
				return;
			}
			global::Sekai.Live.NoteCategory category = note.category;
			if ((uint)category <= 15u && (((((uint)(1 << (int)category) >> 2) & 1) << 2) | ((((uint)(1 << (int)category) >> 5) & 1) << 5) | ((((uint)(1 << (int)category) >> 7) & 1) << 7) | ((((uint)(1 << (int)category) >> 13) & 1) << 13) | ((((uint)(1 << (int)category) >> 15) & 1) << 15)) != 0)
			{
				return;
			}
			long ticks = note.ticks;
			long displayStartTicks = _displayStartTicks;
			if (ticks < displayStartTicks || ticks > _displayEndTicks)
			{
				return;
			}
			long displayRangeTicks = _displayRangeTicks;
			int num10;
			if (displayRangeTicks > 0L)
			{
				long num = (ticks - displayStartTicks) * textureHeight;
				long num2 = displayRangeTicks;
				long num3 = num;
				if ((int)(((ulong)(num2 switch
				{
					0L => 0L, 
					-1L => -num3, 
					_ => num3 / num2, 
				}) >> 31) & 1L) << 31 == 0)
				{
					long num4 = (ticks - displayStartTicks) * textureHeight;
					long num5 = displayRangeTicks;
					long num6 = num4;
					uint num7 = (uint)((num5 switch
					{
						0L => 0L, 
						-1L => -num6, 
						_ => num6 / num5, 
					}) & 0xFFFFFFFFL);
					int num8 = textureHeight + -2;
					uint num9 = (uint)((textureHeight + -2) & ~((int)((uint)num8 >> 31 << 31) >> 31));
					num8 &= ~((int)((uint)num8 >> 31 << 31) >> 31);
					num10 = (((int)num7 <= (int)num9) ? ((int)num7) : num8);
				}
				else
				{
					num10 = 0;
				}
			}
			else
			{
				uint num7 = 0u;
				int num11 = textureHeight + -2;
				uint num12 = (uint)((textureHeight + -2) & ~((int)((uint)num11 >> 31 << 31) >> 31));
				num11 &= ~((int)((uint)num11 >> 31 << 31) >> 31);
				num10 = (((int)num7 <= (int)num12) ? ((int)num7) : num11);
			}
			global::UnityEngine.Color32 noteColor = GetNoteColor(category, note.type);
			int laneStart = note.laneStart;
			int num13 = laneStart * 6;
			num13 &= ~((int)((uint)num13 >> 31 << 31) >> 31);
			int laneEnd = note.laneEnd;
			int num14 = 0;
			int num15 = num13 + num10 * 72;
			while (true)
			{
				if (num14 + num10 >= 0 && num14 + num10 < textureHeight)
				{
					int num16 = laneStart * 6;
					num16 &= ~((int)((uint)num16 >> 31 << 31) >> 31);
					if (num16 < ((laneEnd * 6 + 6 >= 72) ? 72 : (laneEnd * 6 + 6)))
					{
						ulong num17 = (uint)num15;
						long num18 = ((laneEnd * 6 + 6 >= 72) ? 72L : ((uint)(laneEnd * 6 + 6))) - (uint)num16;
						int num19 = num15;
						long num20 = num18;
						long num21 = (long)num17;
						while (true)
						{
							_pixelBuffer[(nint)num21] = noteColor;
							if (num20 == 1L)
							{
								break;
							}
							num21 = (uint)(num19 + 1);
							num20 += -1L;
							num19++;
						}
					}
				}
				if (num14 + 1 == 2)
				{
					break;
				}
				num14++;
				num15 += 72;
			}
		}

		private void DrawLongNoteBand(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, int textureHeight)
		{
			int nextConnectionId = note.nextConnectionId;
			if (nextConnectionId == -1 || !noteIdCache.TryGetValue(nextConnectionId, out var value))
			{
				return;
			}
			long ticks = note.ticks;
			long displayStartTicks = _displayStartTicks;
			if (ticks < displayStartTicks && value.ticks < displayStartTicks)
			{
				return;
			}
			long displayEndTicks = _displayEndTicks;
			if (ticks > displayEndTicks && value.ticks > displayEndTicks)
			{
				return;
			}
			long ticks2 = value.ticks;
			if (ticks2 == ticks)
			{
				return;
			}
			global::Sekai.Live.NoteType type = note.type;
			long displayRangeTicks = _displayRangeTicks;
			global::UnityEngine.Color32 color = ((type != global::Sekai.Live.NoteType.Critical) ? ColorLongBand : ColorLongBandCritical);
			bool flag2;
			bool flag3;
			uint num15;
			uint num16;
			if (displayRangeTicks >= 1L)
			{
				long ticks3 = note.ticks;
				long displayStartTicks2 = _displayStartTicks;
				long ticks4 = value.ticks;
				long num = (ticks3 - displayStartTicks2) * textureHeight;
				long num2 = displayRangeTicks;
				long num3 = num;
				uint num4 = (uint)((num2 switch
				{
					0L => 0L, 
					-1L => -num3, 
					_ => num3 / num2, 
				}) & 0xFFFFFFFFL);
				long num5 = (ticks4 - displayStartTicks2) * textureHeight;
				long num6 = displayRangeTicks;
				long num7 = num5;
				uint num8 = (uint)((num6 switch
				{
					0L => 0L, 
					-1L => -num7, 
					_ => num7 / num6, 
				}) & 0xFFFFFFFFL);
				long num9 = (ticks4 - displayStartTicks2) * textureHeight;
				long num10 = displayRangeTicks;
				long num11 = num9;
				bool flag = (((ulong)(num10 switch
				{
					0L => 0L, 
					-1L => -num11, 
					_ => num11 / num10, 
				}) >> 31) & 1L) != 0L;
				long num12 = (ticks3 - displayStartTicks2) * textureHeight;
				long num13 = displayRangeTicks;
				long num14 = num12;
				flag2 = (((ulong)(num13 switch
				{
					0L => 0L, 
					-1L => -num14, 
					_ => num14 / num13, 
				}) >> 31) & 1L) != 0L;
				flag3 = flag;
				num15 = num8;
				num16 = num4;
			}
			else
			{
				num16 = 0u;
				num15 = 0u;
				flag3 = false;
				flag2 = false;
			}
			if (((int)(((int)num16 <= (int)num15) ? num16 : num15) & ~((int)(((((int)num16 <= (int)num15) ? flag2 : flag3) ? 1u : 0u) << 31) >> 31)) > (int)(((int)(((int)num16 <= (int)num15) ? num15 : num16) >= textureHeight) ? ((uint)(textureHeight + -1)) : (((int)num16 <= (int)num15) ? num15 : num16)))
			{
				return;
			}
			int laneStart = note.laneStart;
			int laneEnd = note.laneEnd;
			int laneStart2 = value.laneStart;
			int laneEnd2 = value.laneEnd;
			global::Sekai.Live.NoteLineType noteLineType = note.noteLineType;
			uint num17 = (((int)num16 <= (int)num15) ? num16 : num15) & (uint)(~((int)(((((int)num16 <= (int)num15) ? flag2 : flag3) ? 1u : 0u) << 31) >> 31));
			uint num18 = (uint)(((int)(((int)num16 <= (int)num15) ? num16 : num15) & ~((int)(((((int)num16 <= (int)num15) ? flag2 : flag3) ? 1u : 0u) << 31) >> 31)) * 72);
			uint num19 = num17;
			while (true)
			{
				long num20 = _displayStartTicks;
				if (textureHeight >= 1)
				{
					long num21 = _displayRangeTicks * (int)num19;
					long num22 = (uint)textureHeight;
					long num23 = num21;
					num20 = num22 switch
					{
						0L => 0L, 
						-1L => -num23, 
						_ => num23 / num22, 
					} + num20;
				}
				long ticks5 = note.ticks;
				float num45;
				switch (noteLineType)
				{
				default:
				{
					float num67 = 1f / (float)(ticks2 - ticks) * (float)(num20 - ticks5);
					float num68 = 0f;
					float num69 = num67;
					uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
					uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
					float num72 = ((num69 == num68) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 & num71)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : ((!(num69 > num68)) ? num68 : num69))))));
					float num73 = 1f;
					float num74 = num72;
					uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
					uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
					num45 = ((num74 == num73) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | num76)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : ((!(num74 < num73)) ? num73 : num74))))));
					break;
				}
				case global::Sekai.Live.NoteLineType.EaseIn:
				{
					float num46 = 1f / (float)(ticks2 - ticks) * (float)(num20 - ticks5);
					float num47 = 0f;
					float num48 = num46;
					uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
					uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
					float num51 = ((num48 == num47) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 & num50)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : ((!(num48 > num47)) ? num47 : num48))))));
					float num52 = 1f;
					float num53 = num51;
					uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
					uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
					float num56 = ((num53 == num52) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | num55)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : ((!(num53 < num52)) ? num52 : num53))))));
					float num57 = 1f / (float)(ticks2 - ticks) * (float)(num20 - ticks5);
					float num58 = 0f;
					float num59 = num57;
					uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
					uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
					float num62 = ((num59 == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 & num61)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : ((!(num59 > num58)) ? num58 : num59))))));
					float num63 = 1f;
					float num64 = num62;
					uint num65 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
					uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num63);
					num45 = num56 * ((num64 == num63) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | num66)) : (((num65 & 0x7FFFFFFF) > 2139095040 && (num65 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : ((!(num64 < num63)) ? num63 : num64))))));
					break;
				}
				case global::Sekai.Live.NoteLineType.EaseOut:
				{
					float num24 = 1f / (float)(ticks2 - ticks) * (float)(num20 - ticks5);
					float num25 = 0f;
					float num26 = num24;
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
					uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					float num29 = ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 & num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 > num25)) ? num25 : num26))))));
					float num30 = 1f;
					float num31 = num29;
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					float num34 = 1f - ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31))))));
					float num35 = 1f / (float)(ticks2 - ticks) * (float)(num20 - ticks5);
					float num36 = 0f;
					float num37 = num35;
					uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
					uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
					float num40 = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 & num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 > num36)) ? num36 : num37))))));
					float num41 = 1f;
					float num42 = num40;
					uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
					num45 = 1f - num34 * (1f - ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : ((!(num42 < num41)) ? num41 : num42)))))));
					break;
				}
				}
				int num77;
				if (((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6) == float.PositiveInfinity)
				{
					num77 = int.MinValue;
				}
				else
				{
					float num78 = ((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6);
					num77 = ((num78 == num78) ? ((!(num78 < 2.1474836E+09f)) ? int.MaxValue : ((num78 > -2.1474836E+09f) ? ((int)num78) : int.MinValue)) : 0);
				}
				int num79 = num77;
				int num80;
				if (((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6) == float.PositiveInfinity)
				{
					num80 = 1;
				}
				else
				{
					float num81 = ((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6);
					num80 = (((uint)((num81 == num81) ? ((!(num81 < 2.1474836E+09f)) ? int.MaxValue : ((num81 > -2.1474836E+09f) ? ((int)num81) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
				}
				int num82 = num79 & ~((byte)num80 << 31 >> 31);
				int num83;
				if (((float)(laneEnd2 * 6 + 6) - (float)(laneEnd * 6 + 6)) * num45 + (float)(laneEnd * 6 + 6) == float.PositiveInfinity)
				{
					num83 = int.MinValue;
				}
				else
				{
					float num84 = ((float)(laneEnd2 * 6 + 6) - (float)(laneEnd * 6 + 6)) * num45 + (float)(laneEnd * 6 + 6);
					num83 = ((num84 == num84) ? ((!(num84 < 2.1474836E+09f)) ? int.MaxValue : ((num84 > -2.1474836E+09f) ? ((int)num84) : int.MinValue)) : 0);
				}
				int num85;
				if (num83 < 72)
				{
					if (((float)(laneEnd2 * 6 + 6) - (float)(laneEnd * 6 + 6)) * num45 + (float)(laneEnd * 6 + 6) == float.PositiveInfinity)
					{
						num85 = int.MinValue;
					}
					else
					{
						float num86 = ((float)(laneEnd2 * 6 + 6) - (float)(laneEnd * 6 + 6)) * num45 + (float)(laneEnd * 6 + 6);
						num85 = ((num86 == num86) ? ((!(num86 < 2.1474836E+09f)) ? int.MaxValue : ((num86 > -2.1474836E+09f) ? ((int)num86) : int.MinValue)) : 0);
					}
				}
				else
				{
					num85 = 72;
				}
				if (num82 < num85)
				{
					int num87;
					if (((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6) == float.PositiveInfinity)
					{
						num87 = int.MinValue;
					}
					else
					{
						float num88 = ((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6);
						num87 = ((num88 == num88) ? ((!(num88 < 2.1474836E+09f)) ? int.MaxValue : ((num88 > -2.1474836E+09f) ? ((int)num88) : int.MinValue)) : 0);
					}
					int num89 = num87;
					int num90;
					if (((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6) == float.PositiveInfinity)
					{
						num90 = 1;
					}
					else
					{
						float num91 = ((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6);
						num90 = (((uint)((num91 == num91) ? ((!(num91 < 2.1474836E+09f)) ? int.MaxValue : ((num91 > -2.1474836E+09f) ? ((int)num91) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
					}
					ulong num92 = (uint)(num89 & ~((byte)num90 << 31 >> 31)) + num18;
					int num93;
					if (((float)(laneEnd2 * 6 + 6) - (float)(laneEnd * 6 + 6)) * num45 + (float)(laneEnd * 6 + 6) == float.PositiveInfinity)
					{
						num93 = int.MinValue;
					}
					else
					{
						float num94 = ((float)(laneEnd2 * 6 + 6) - (float)(laneEnd * 6 + 6)) * num45 + (float)(laneEnd * 6 + 6);
						num93 = ((num94 == num94) ? ((!(num94 < 2.1474836E+09f)) ? int.MaxValue : ((num94 > -2.1474836E+09f) ? ((int)num94) : int.MinValue)) : 0);
					}
					long num95;
					if (num93 < 72)
					{
						if (((float)(laneEnd2 * 6 + 6) - (float)(laneEnd * 6 + 6)) * num45 + (float)(laneEnd * 6 + 6) == float.PositiveInfinity)
						{
							num95 = 2147483648L;
						}
						else
						{
							float num96 = ((float)(laneEnd2 * 6 + 6) - (float)(laneEnd * 6 + 6)) * num45 + (float)(laneEnd * 6 + 6);
							num95 = (uint)((num96 == num96) ? ((!(num96 < 2.1474836E+09f)) ? int.MaxValue : ((num96 > -2.1474836E+09f) ? ((int)num96) : int.MinValue)) : 0);
						}
					}
					else
					{
						num95 = 72L;
					}
					long num97 = num95;
					int num98;
					if (((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6) == float.PositiveInfinity)
					{
						num98 = int.MinValue;
					}
					else
					{
						float num99 = ((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6);
						num98 = ((num99 == num99) ? ((!(num99 < 2.1474836E+09f)) ? int.MaxValue : ((num99 > -2.1474836E+09f) ? ((int)num99) : int.MinValue)) : 0);
					}
					int num100 = num98;
					int num101;
					if (((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6) == float.PositiveInfinity)
					{
						num101 = 1;
					}
					else
					{
						float num102 = ((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6);
						num101 = (((uint)((num102 == num102) ? ((!(num102 < 2.1474836E+09f)) ? int.MaxValue : ((num102 > -2.1474836E+09f) ? ((int)num102) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
					}
					long num103 = num97 - (uint)(num100 & ~((byte)num101 << 31 >> 31));
					int num104;
					if (((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6) == float.PositiveInfinity)
					{
						num104 = int.MinValue;
					}
					else
					{
						float num105 = ((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6);
						num104 = ((num105 == num105) ? ((!(num105 < 2.1474836E+09f)) ? int.MaxValue : ((num105 > -2.1474836E+09f) ? ((int)num105) : int.MinValue)) : 0);
					}
					int num106 = num104;
					int num107;
					if (((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6) == float.PositiveInfinity)
					{
						num107 = 1;
					}
					else
					{
						float num108 = ((float)(laneStart2 * 6) - (float)(laneStart * 6)) * num45 + (float)(laneStart * 6);
						num107 = (((uint)((num108 == num108) ? ((!(num108 < 2.1474836E+09f)) ? int.MaxValue : ((num108 > -2.1474836E+09f) ? ((int)num108) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
					}
					int num109 = (num106 & ~((byte)num107 << 31 >> 31)) + (int)num18;
					long num110 = num103;
					long num111 = (long)num92;
					while (true)
					{
						global::UnityEngine.Color32[] pixelBuffer = _pixelBuffer;
						if (pixelBuffer[(nint)num111].a == 0)
						{
							pixelBuffer[(nint)num111] = color;
						}
						if (num110 == 1L)
						{
							break;
						}
						num111 = (uint)(num109 + 1);
						num110 += -1L;
						num109++;
					}
				}
				if ((int)(num19 + 1) > (int)(((int)(((int)num16 <= (int)num15) ? num15 : num16) >= textureHeight) ? ((uint)(textureHeight + -1)) : (((int)num16 <= (int)num15) ? num15 : num16)))
				{
					break;
				}
				num19++;
				num18 += 72;
			}
		}

		private void DrawBarLines(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventList, int textureHeight)
		{
			if (eventList == null)
			{
				return;
			}
			int denominator;
			long startTicks;
			int numerator2 = default;
			if (eventList.Count >= 1)
			{
				(int, int) tuple = new global::System.ValueTuple<int, int>
				{
					Item1 = 4
				};
				denominator = 4;
				int numerator = 4;
				startTicks = 0L;
				int num = 0;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = eventList[num];
					if (musicScoreEventData.eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
					{
						DrawBarLinesInRange(startTicks, musicScoreEventData.ticks, numerator, denominator, textureHeight);
						tuple = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeSignatureFromChangeValue(musicScoreEventData.changeValue);
						startTicks = musicScoreEventData.ticks;
						denominator = tuple.Item2;
					}
					if (num + 1 >= eventList.Count)
					{
						break;
					}
					int num2 = num + 1;
					numerator = tuple.Item1;
					num = num2;
				}
				(numerator2, _) = tuple;
			}
			else
			{
				startTicks = 0L;
				numerator2 = 4;
				denominator = 4;
			}
			DrawBarLinesInRange(startTicks, _displayEndTicks, numerator2, denominator, textureHeight);
		}

		private void DrawBarLinesInRange(long startTicks, long endTicks, int numerator, int denominator, int textureHeight)
		{
			if (denominator < 1)
			{
				return;
			}
			long num = numerator * 1920L;
			long num2 = (uint)denominator;
			long num3 = num;
			if (num2 switch
			{
				0L => 0L, 
				-1L => -num3, 
				_ => num3 / num2, 
			} < 1L)
			{
				return;
			}
			long displayStartTicks = _displayStartTicks;
			long num4;
			if (displayStartTicks <= startTicks)
			{
				num4 = startTicks;
			}
			else
			{
				long num5 = startTicks;
				long num6 = displayStartTicks - startTicks;
				long num7 = numerator * 1920L;
				long num8 = (uint)denominator;
				long num9 = num7;
				long num10 = num8 switch
				{
					0L => 0L, 
					-1L => -num9, 
					_ => num9 / num8, 
				};
				long num11 = num6;
				ulong num12 = num10 switch
				{
					0L => 0uL, 
					-1L => (ulong)(-num11), 
					_ => (ulong)(num11 / num10), 
				};
				long num13 = numerator * 1920L;
				long num14 = (uint)denominator;
				long num15 = num13;
				num4 = num5 + (long)num12 * num14 switch
				{
					0L => 0L, 
					-1L => -num15, 
					_ => num15 / num14, 
				};
			}
			if (num4 > endTicks)
			{
				return;
			}
			while (num4 <= _displayEndTicks)
			{
				long displayStartTicks2 = _displayStartTicks;
				uint num22;
				if (num4 >= displayStartTicks2)
				{
					long displayRangeTicks = _displayRangeTicks;
					if (displayRangeTicks >= 1L)
					{
						long num16 = (num4 - displayStartTicks2) * textureHeight;
						long num17 = displayRangeTicks;
						long num18 = num16;
						if ((int)(((ulong)(num17 switch
						{
							0L => 0L, 
							-1L => -num18, 
							_ => num18 / num17, 
						}) >> 31) & 1L) << 31 == 0)
						{
							long num19 = (num4 - displayStartTicks2) * textureHeight;
							long num20 = displayRangeTicks;
							long num21 = num19;
							num22 = (uint)((num20 switch
							{
								0L => 0L, 
								-1L => -num21, 
								_ => num21 / num20, 
							}) & 0xFFFFFFFFL);
							goto IL_03f7;
						}
					}
					else if (0 == 0)
					{
						num22 = 0u;
						goto IL_03f7;
					}
				}
				IL_0566:
				long num23 = num4;
				long num24 = numerator * 1920L;
				long num25 = (uint)denominator;
				long num26 = num24;
				if (num23 + num25 switch
				{
					0L => 0L, 
					-1L => -num26, 
					_ => num26 / num25, 
				} > endTicks)
				{
					break;
				}
				long num27 = num4;
				long num28 = numerator * 1920L;
				long num29 = (uint)denominator;
				long num30 = num28;
				num4 = num27 + num29 switch
				{
					0L => 0L, 
					-1L => -num30, 
					_ => num30 / num29, 
				};
				continue;
				IL_03f7:
				if ((int)num22 < textureHeight)
				{
					long num31 = 0L;
					uint num32 = num22 * 72;
					while (true)
					{
						global::UnityEngine.Color32[] pixelBuffer = _pixelBuffer;
						if ((uint)(num22 * 72 + num31) >= (uint)pixelBuffer.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (pixelBuffer[num32].a == 0)
						{
							if ((uint)(num22 * 72 + num31) >= (uint)pixelBuffer.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							pixelBuffer[num32] = ColorBarLine;
						}
						if (num31 + 1L == 72L)
						{
							break;
						}
						num31++;
						num32++;
					}
				}
				goto IL_0566;
			}
		}

		private int TicksToPixelY(long ticks, int textureHeight)
		{
			long displayRangeTicks = _displayRangeTicks;
			if (displayRangeTicks >= 1L)
			{
				long num = (ticks - _displayStartTicks) * textureHeight;
				long num2 = displayRangeTicks;
				long num3 = num;
				return (int)((num2 switch
				{
					0L => 0L, 
					-1L => -num3, 
					_ => num3 / num2, 
				}) & 0xFFFFFFFFL);
			}
			return 0;
		}

		private long PixelYToTicks(int pixelY, int textureHeight)
		{
			long num = _displayStartTicks;
			if (textureHeight >= 1)
			{
				long num2 = _displayRangeTicks * pixelY;
				long num3 = (uint)textureHeight;
				long num4 = num2;
				num = num3 switch
				{
					0L => 0L, 
					-1L => -num4, 
					_ => num4 / num3, 
				} + num;
			}
			return num;
		}

		private static long ComputeDataFingerprint(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = data.NoteList;
			long num;
			if (noteList != null)
			{
				int count = noteList.Count;
				if (count < 1)
				{
					num = count + 527L;
				}
				else
				{
					int num2 = 0;
					long num3 = count + 527L;
					long num10;
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = noteList[num2];
						long ticks = musicScoreNoteBase.ticks;
						long num4 = ((ticks & 0x7FFFFFFFFFFFFFFL) + ((((num3 & 0x3FFFFFFFFFFFFFL) << 5) - (num3 & 0x7FFFFFFFFFFFFFFL)) & 0x7FFFFFFFFFFFFFFL)) & 0x7FFFFFFFFFFFFFFL;
						long num5 = ((ticks & 0x3FFFFFFFFFFFFFL) + ((((num3 & 0x1FFFFFFFFFFFFL) << 5) - (num3 & 0x3FFFFFFFFFFFFFL)) & 0x3FFFFFFFFFFFFFL)) & 0x3FFFFFFFFFFFFFL;
						long num6 = ((ticks & 0x1FFFFFFFFFFFFL) + ((((num3 & 0xFFFFFFFFFFFL) << 5) - (num3 & 0x1FFFFFFFFFFFFL)) & 0x1FFFFFFFFFFFFL)) & 0x1FFFFFFFFFFFFL;
						int laneStart = musicScoreNoteBase.laneStart;
						long num7 = ((((num5 << 5) - num4) & 0x7FFFFFFFFFFFFFFL) + (laneStart & 0x7FFFFFFFFFFFFFFL)) & 0x7FFFFFFFFFFFFFFL;
						long num8 = ((((num6 << 5) - num5) & 0x3FFFFFFFFFFFFFL) + (laneStart & 0x3FFFFFFFFFFFFFL)) & 0x3FFFFFFFFFFFFFL;
						int laneEnd = musicScoreNoteBase.laneEnd;
						long num9 = ((((num8 << 5) - num7) & 0x7FFFFFFFFFFFFFFL) + (laneEnd & 0x7FFFFFFFFFFFFFFL)) & 0x7FFFFFFFFFFFFFFL;
						global::Sekai.Live.NoteCategory category = musicScoreNoteBase.category;
						num10 = (((((((((((((((((((ticks & 0xFFFFFFFFFFFL) + ((((num3 & 0x7FFFFFFFFFL) << 5) - (num3 & 0xFFFFFFFFFFFL)) & 0xFFFFFFFFFFFL)) & 0xFFFFFFFFFFFL) << 5) - num6) & 0x1FFFFFFFFFFFFL) + (laneStart & 0x1FFFFFFFFFFFFL)) & 0x1FFFFFFFFFFFFL) << 5) - num8) & 0x3FFFFFFFFFFFFFL) + (laneEnd & 0x3FFFFFFFFFFFFFL)) & 0x3FFFFFFFFFFFFFL) << 5) - num9) & 0x7FFFFFFFFFFFFFFL) + ((long)category & 0x7FFFFFFFFFFFFFFL)) & 0x7FFFFFFFFFFFFFFL) << 5) - ((num9 << 5) - ((num7 << 5) - ((num4 << 5) - (ticks + (((num3 & 0x7FFFFFFFFFFFFFFL) << 5) - num3)) + laneStart) + laneEnd) + (long)category) + (long)musicScoreNoteBase.type;
						if (count == num2 + 1)
						{
							break;
						}
						num2++;
						num3 = num10;
					}
					num = num10;
				}
			}
			else
			{
				num = 17L;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = data.MusicScoreEventDataList;
			if (musicScoreEventDataList != null)
			{
				num = ((num & 0x7FFFFFFFFFFFFFFL) << 5) - num + musicScoreEventDataList.Count;
			}
			return num;
		}

		private static float ApplyEasing(float t, global::Sekai.Live.NoteLineType lineType)
		{
			return lineType switch
			{
				global::Sekai.Live.NoteLineType.EaseIn => t * t, 
				global::Sekai.Live.NoteLineType.EaseOut => 1f - (1f - t) * (1f - t), 
				_ => t, 
			};
		}

		private static global::UnityEngine.Color32 GetNoteColor(global::Sekai.Live.NoteCategory category, global::Sekai.Live.NoteType type)
		{
			if ((uint)category <= 12u)
			{
				switch (category)
				{
				case global::Sekai.Live.NoteCategory.Guide:
				case global::Sekai.Live.NoteCategory.GuideEnd:
				case global::Sekai.Live.NoteCategory.GuideHidden:
					if (type == global::Sekai.Live.NoteType.Critical)
					{
						return ColorNoteGuideCritical;
					}
					return ColorNoteGuide;
				case global::Sekai.Live.NoteCategory.Flick:
				case global::Sekai.Live.NoteCategory.FrictionFlick:
					if (type == global::Sekai.Live.NoteType.Critical)
					{
						return ColorNoteFlickCritical;
					}
					return ColorNoteFlick;
				case global::Sekai.Live.NoteCategory.Long:
				case global::Sekai.Live.NoteCategory.Connection:
				case global::Sekai.Live.NoteCategory.Friction:
				case global::Sekai.Live.NoteCategory.FrictionHide:
				case global::Sekai.Live.NoteCategory.FrictionLong:
				case global::Sekai.Live.NoteCategory.FrictionHideLong:
					if (type == global::Sekai.Live.NoteType.Critical)
					{
						return ColorNoteLongCritical;
					}
					return ColorNoteLong;
				}
			}
			return (type != global::Sekai.Live.NoteType.Critical) ? ColorNoteNormal : ColorNoteNormalCritical;
		}

		private void UpdateViewportIndicator()
		{
			if (_viewportFrameRect == null || _displayRangeTicks < 1L)
			{
				return;
			}
			long num = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks();
			long showTicksRange = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetShowTicksRange();
			bool flag = _previewRectTransform != null;
			long num2;
			long num3;
			if (flag)
			{
				global::UnityEngine.Transform parent = _previewRectTransform.parent;
				global::UnityEngine.RectTransform rectTransform = ((parent is null) ? null : (parent as global::UnityEngine.RectTransform));
				if (!(rectTransform != null))
				{
					num2 = 0L;
					num3 = 0L;
				}
				else
				{
					_previewRectTransform.GetWorldCorners(_previewCorners);
					rectTransform.GetWorldCorners(_parentCorners);
					global::UnityEngine.Vector3[] previewCorners = _previewCorners;
					switch (previewCorners.Length)
					{
					case 0:
						throw new global::System.IndexOutOfRangeException();
					case 1:
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector3[] parentCorners = _parentCorners;
					switch (parentCorners.Length)
					{
					case 0:
						throw new global::System.IndexOutOfRangeException();
					case 1:
						throw new global::System.IndexOutOfRangeException();
					}
					float y = previewCorners[0].y;
					float y2 = previewCorners[1].y;
					if (y2 - y > 0f)
					{
						float y3 = parentCorners[0].y;
						float y4 = parentCorners[1].y;
						float num4 = y3 - y;
						float num5 = 0f;
						float num6 = num4;
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
						uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						long num9;
						if (((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 > num5)) ? num5 : num6)))))) * (float)showTicksRange / (y2 - y) == float.PositiveInfinity)
						{
							num9 = long.MinValue;
						}
						else
						{
							float num10 = y3 - y;
							float num11 = 0f;
							float num12 = num10;
							uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
							uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
							float num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 > num11)) ? num11 : num12)))))) * (float)showTicksRange / (y2 - y);
							num9 = ((num15 != num15) ? 0L : ((!(num15 < 9.223372E+18f)) ? long.MaxValue : ((num15 > -9.223372E+18f) ? ((long)num15) : long.MinValue)));
						}
						float num16 = y2 - y4;
						float num17 = 0f;
						float num18 = num16;
						uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
						uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
						long num21;
						if (((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 & num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 > num17)) ? num17 : num18)))))) * (float)showTicksRange / (y2 - y) == float.PositiveInfinity)
						{
							num21 = long.MinValue;
						}
						else
						{
							float num22 = y2 - y4;
							float num23 = 0f;
							float num24 = num22;
							uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
							uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
							float num27 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 > num23)) ? num23 : num24)))))) * (float)showTicksRange / (y2 - y);
							num21 = ((num27 != num27) ? 0L : ((!(num27 < 9.223372E+18f)) ? long.MaxValue : ((num27 > -9.223372E+18f) ? ((long)num27) : long.MinValue)));
						}
						num3 = num21;
						num2 = num9;
					}
					else
					{
						num2 = 0L;
						num3 = 0L;
					}
					num = ((!flag) ? 0L : num);
				}
			}
			else
			{
				num2 = 0L;
				num3 = 0L;
			}
			long displayStartTicks = _displayStartTicks;
			long displayRangeTicks = _displayRangeTicks;
			float cachedViewportStart = _cachedViewportStart;
			float num28 = (float)(num2 + num - displayStartTicks) / (float)displayRangeTicks;
			float num29 = 0f;
			float num30 = num28;
			uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
			uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
			if (cachedViewportStart == ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 & num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 > num29)) ? num29 : num30)))))))
			{
				long num33 = num + showTicksRange - num3 - displayStartTicks;
				float cachedViewportEnd = _cachedViewportEnd;
				float num34 = (float)num33 / (float)displayRangeTicks;
				float num35 = 1f;
				float num36 = num34;
				uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
				if (cachedViewportEnd == ((num36 == num35) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | num38)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : ((!(num36 < num35)) ? num35 : num36)))))))
				{
					return;
				}
			}
			long num39 = num + showTicksRange - num3 - displayStartTicks;
			global::UnityEngine.RectTransform viewportFrameRect = _viewportFrameRect;
			global::UnityEngine.Vector2 anchorMin = default;
			float num40 = (float)(num2 + num - displayStartTicks) / (float)displayRangeTicks;
			float num41 = 0f;
			float num42 = num40;
			uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
			uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
			anchorMin.y = ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 & num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : ((!(num42 > num41)) ? num41 : num42))))));
			viewportFrameRect.anchorMin = anchorMin;
			global::UnityEngine.RectTransform viewportFrameRect2 = _viewportFrameRect;
			global::UnityEngine.Vector2 anchorMax = new global::UnityEngine.Vector2
			{
				x = 1f
			};
			float num45 = (float)num39 / (float)displayRangeTicks;
			float num46 = 1f;
			float num47 = num45;
			uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
			uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
			anchorMax.y = ((num47 == num46) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | num49)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : ((!(num47 < num46)) ? num46 : num47))))));
			viewportFrameRect2.anchorMax = anchorMax;
			float num50 = (float)(num2 + num - displayStartTicks) / (float)displayRangeTicks;
			float num51 = 0f;
			float num52 = num50;
			uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
			uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
			_cachedViewportStart = ((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 & num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : ((!(num52 > num51)) ? num51 : num52))))));
			float num55 = (float)num39 / (float)displayRangeTicks;
			float num56 = 1f;
			float num57 = num55;
			uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num57);
			uint num59 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
			_cachedViewportEnd = ((num57 == num56) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | num59)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040 && (num59 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : ((!(num57 < num56)) ? num56 : num57))))));
		}

		private void CreateViewportFrame()
		{
			if (!(_viewportFrameSprite == null))
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("MinimapViewportFrame");
				gameObject.transform.SetParent(_rawImage.transform, worldPositionStays: false);
				_viewportFrameImage = gameObject.AddComponent<global::UnityEngine.UI.Image>();
				_viewportFrameImage.sprite = _viewportFrameSprite;
				_viewportFrameImage.type = global::UnityEngine.UI.Image.Type.Sliced;
				_viewportFrameImage.color = ViewportFrameColor;
				_viewportFrameImage.raycastTarget = false;
				_viewportFrameRect = gameObject.GetComponent<global::UnityEngine.RectTransform>();
				_viewportFrameRect.offsetMin = new global::UnityEngine.Vector2
				{
					x = -6f,
					y = -6f
				};
				_viewportFrameRect.offsetMax = new global::UnityEngine.Vector2
				{
					x = 6f,
					y = 6f
				};
			}
		}

		private void HandlePointerInput(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!_isSetup || _displayRangeTicks < 1L || global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent, bool>(IsMusicPlayingEventCache))
			{
				return;
			}
			global::UnityEngine.RectTransform rectTransform = _rawImage.rectTransform;
			if (!global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out var localPoint))
			{
				return;
			}
			global::UnityEngine.Rect rect = rectTransform.rect;
			long displayRangeTicks = _displayRangeTicks;
			long displayStartTicks = _displayStartTicks;
			long cachedMaxTicks = _cachedMaxTicks;
			global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent setFocusTicksEventCache = SetFocusTicksEventCache;
			float num = (localPoint.y - rect.y) / rect.height;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			float num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))));
			float num7 = 1f;
			float num8 = num6;
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			long num11;
			if (((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8)))))) * (float)displayRangeTicks == float.PositiveInfinity)
			{
				num11 = long.MinValue;
			}
			else
			{
				float num12 = (localPoint.y - rect.y) / rect.height;
				float num13 = 0f;
				float num14 = num12;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				float num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 > num13)) ? num13 : num14))))));
				float num18 = 1f;
				float num19 = num17;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				float num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 < num18)) ? num18 : num19)))))) * (float)displayRangeTicks;
				num11 = ((num22 != num22) ? 0L : ((!(num22 < 9.223372E+18f)) ? long.MaxValue : ((num22 > -9.223372E+18f) ? ((long)num22) : long.MinValue)));
			}
			long num23 = num11 + displayStartTicks;
			float num24 = (localPoint.y - rect.y) / rect.height;
			float num25 = 0f;
			float num26 = num24;
			uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
			uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
			float num29 = ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 & num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 > num25)) ? num25 : num26))))));
			float num30 = 1f;
			float num31 = num29;
			uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
			uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
			long num34;
			if (((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31)))))) * (float)displayRangeTicks == float.PositiveInfinity)
			{
				num34 = long.MinValue;
			}
			else
			{
				float num35 = (localPoint.y - rect.y) / rect.height;
				float num36 = 0f;
				float num37 = num35;
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
				uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				float num40 = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 & num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 > num36)) ? num36 : num37))))));
				float num41 = 1f;
				float num42 = num40;
				uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
				uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
				float num45 = ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : ((!(num42 < num41)) ? num41 : num42)))))) * (float)displayRangeTicks;
				num34 = ((num45 != num45) ? 0L : ((!(num45 < 9.223372E+18f)) ? long.MaxValue : ((num45 > -9.223372E+18f) ? ((long)num45) : long.MinValue)));
			}
			long ticks;
			if ((num23 & ~((long)((ulong)(num34 + displayStartTicks) >> 63 << 63) >> 63)) > cachedMaxTicks)
			{
				ticks = cachedMaxTicks;
			}
			else
			{
				float num46 = (localPoint.y - rect.y) / rect.height;
				float num47 = 0f;
				float num48 = num46;
				uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
				uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
				float num51 = ((num48 == num47) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 & num50)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : ((!(num48 > num47)) ? num47 : num48))))));
				float num52 = 1f;
				float num53 = num51;
				uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
				uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
				long num56;
				if (((num53 == num52) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | num55)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : ((!(num53 < num52)) ? num52 : num53)))))) * (float)displayRangeTicks == float.PositiveInfinity)
				{
					num56 = long.MinValue;
				}
				else
				{
					float num57 = (localPoint.y - rect.y) / rect.height;
					float num58 = 0f;
					float num59 = num57;
					uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
					uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
					float num62 = ((num59 == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 & num61)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : ((!(num59 > num58)) ? num58 : num59))))));
					float num63 = 1f;
					float num64 = num62;
					uint num65 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
					uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num63);
					float num67 = ((num64 == num63) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | num66)) : (((num65 & 0x7FFFFFFF) > 2139095040 && (num65 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : ((!(num64 < num63)) ? num63 : num64)))))) * (float)displayRangeTicks;
					num56 = ((num67 != num67) ? 0L : ((!(num67 < 9.223372E+18f)) ? long.MaxValue : ((num67 > -9.223372E+18f) ? ((long)num67) : long.MinValue)));
				}
				long num68 = num56 + displayStartTicks;
				float num69 = (localPoint.y - rect.y) / rect.height;
				float num70 = 0f;
				float num71 = num69;
				uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num71);
				uint num73 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
				float num74 = ((num71 == num70) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 & num73)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040 && (num73 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : ((!(num71 > num70)) ? num70 : num71))))));
				float num75 = 1f;
				float num76 = num74;
				uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num76);
				uint num78 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
				long num79;
				if (((num76 == num75) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | num78)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : ((!(num76 < num75)) ? num75 : num76)))))) * (float)displayRangeTicks == float.PositiveInfinity)
				{
					num79 = long.MinValue;
				}
				else
				{
					float num80 = (localPoint.y - rect.y) / rect.height;
					float num81 = 0f;
					float num82 = num80;
					uint num83 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
					uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num81);
					float num85 = ((num82 == num81) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 & num84)) : (((num83 & 0x7FFFFFFF) > 2139095040 && (num83 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : ((!(num82 > num81)) ? num81 : num82))))));
					float num86 = 1f;
					float num87 = num85;
					uint num88 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
					uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num86);
					float num90 = ((num87 == num86) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | num89)) : (((num88 & 0x7FFFFFFF) > 2139095040 && (num88 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num88 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : ((!(num87 < num86)) ? num86 : num87)))))) * (float)displayRangeTicks;
					num79 = ((num90 != num90) ? 0L : ((!(num90 < 9.223372E+18f)) ? long.MaxValue : ((num90 > -9.223372E+18f) ? ((long)num90) : long.MinValue)));
				}
				ticks = num68 & ~((long)((ulong)(num79 + displayStartTicks) >> 63 << 63) >> 63);
			}
			setFocusTicksEventCache.Ticks = ticks;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(SetFocusTicksEventCache);
		}
	}
}
