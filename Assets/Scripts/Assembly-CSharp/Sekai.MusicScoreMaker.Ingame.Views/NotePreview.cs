using System;
using System.Collections.Generic;
using CP;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Input;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class NotePreview : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		private struct NotePreviewImage
		{
			public global::Sekai.Live.NoteType _noteType;

			public global::Sekai.Live.NoteCategory _noteCategory;

			public global::Sekai.Live.NoteDirection _noteDirection;

			public global::UnityEngine.Sprite sprite;
		}

		private const int UNUSED_ID = int.MinValue;

		private const float NoInGameSpriteHitAreaPaddingPx = 10f;

		private static readonly global::UnityEngine.Vector4 NoInGameSpriteRaycastPadding = new global::UnityEngine.Vector4
		{
			y = -10f,
			w = -10f
		};

		[global::UnityEngine.SerializeField]
		private float _centerWidth = 15f;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_toolInputButton")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler toolInputHandler;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _noteImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _arrowImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _connectionImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite _noInGameSprite;

		[global::UnityEngine.SerializeField]
		private NotePreviewImage[] _notePreviewImages;

		[global::UnityEngine.SerializeField]
		private NotePreviewImage[] _arrowPreviewImages;

		[global::UnityEngine.SerializeField]
		private NotePreviewImage[] _connectionPreviewImages;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rectTransform;

		private global::UnityEngine.RectTransform _parentRectTransform;

		public global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition noteTapPosition;

		internal global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase _noteBase;

		private float _currentMusicScoreScale = 1f;

		private static global::UnityEngine.Material _sharedNoteDefaultMaterial;

		private static global::UnityEngine.Material _sharedNoteSelectedMaterial;

		private static global::UnityEngine.Material _sharedArrowDefaultMaterial;

		private static global::UnityEngine.Material _sharedArrowSelectedMaterial;

		private static global::UnityEngine.Material _sharedConnectionDefaultMaterial;

		private static global::UnityEngine.Material _sharedConnectionSelectedMaterial;

		private static int _sharedMaterialRefCount;

		private bool _isInteractive = true;

		private bool _hideNoInGameSprite;

		private global::Sekai.Live.NoteType _cachedNoteType;

		private global::Sekai.Live.NoteCategory _cachedNoteCategory;

		private global::Sekai.Live.NoteDirection _cachedNoteDirection;

		private bool _cachedIsSkip = true;

		private bool _imageParamsCached;

		private bool _cachedIsSelected = true;

		private float _cachedNoteImageHeight;

		private float _cachedSetRectWidth = float.MinValue;

		private float _cachedYScale = float.MinValue;

		private float _noteScaleMultiplier = 1f;

		public bool IsUsing => NoteId != int.MinValue;

		public int NoteId { get; private set; }

		public global::UnityEngine.RectTransform RectTransform => _rectTransform;

		public long Tick => _noteBase?.ticks ?? long.MaxValue;

		public bool ContainsScreenPoint(global::UnityEngine.Vector2 screenPosition)
		{
			if (NoteId != int.MinValue)
			{
				if (_noteImage == null)
				{
					return false;
				}
				return global::UnityEngine.RectTransformUtility.RectangleContainsScreenPoint(cam: (_noteImage.canvas != null) ? _noteImage.canvas.worldCamera : null, rect: _noteImage.rectTransform, screenPoint: screenPosition);
			}
			return false;
		}

		public void Setup()
		{
			toolInputHandler.RemoveAllAndAddListener(OnClick, null, OnDrag, OnPointerDown, OnPointerUp);
			InitializeMaterials();
			Release();
		}

		public void SetNoteScaleMultiplier(float multiplier)
		{
			_noteScaleMultiplier = multiplier;
			_cachedSetRectWidth = float.MinValue;
			_cachedYScale = float.MinValue;
		}

		public void SetInteractive(bool isInteractive)
		{
			_isInteractive = isInteractive;
		}

		public void SetHideNoInGameSprite(bool hide)
		{
			_hideNoInGameSprite = hide;
		}

		public void Dispose()
		{
			toolInputHandler.RemoveAllListeners();
			NoteId = int.MinValue;
			DestroyMaterials();
		}

		private void InitializeMaterials()
		{
			int sharedMaterialRefCount = _sharedMaterialRefCount;
			_sharedMaterialRefCount = sharedMaterialRefCount + 1;
			if (sharedMaterialRefCount + 1 > 1)
			{
				return;
			}
			if (_noteImage != null && _noteImage.material != null)
			{
				_sharedNoteDefaultMaterial = _noteImage.material;
				_sharedNoteSelectedMaterial = new global::UnityEngine.Material(_sharedNoteDefaultMaterial);
				if (_sharedNoteSelectedMaterial.HasProperty("_Color"))
				{
					global::UnityEngine.Color color = _sharedNoteSelectedMaterial.GetColor("_Color");
					_sharedNoteSelectedMaterial.SetColor("_Color", new global::UnityEngine.Color
					{
						r = 1.2f,
						g = 1.2f,
						b = 1.2f,
						a = color.a
					});
				}
			}
			if (_arrowImage != null && _arrowImage.material != null)
			{
				_sharedArrowDefaultMaterial = _arrowImage.material;
				_sharedArrowSelectedMaterial = new global::UnityEngine.Material(_sharedArrowDefaultMaterial);
				if (_sharedArrowSelectedMaterial.HasProperty("_Color"))
				{
					global::UnityEngine.Color color2 = _sharedArrowSelectedMaterial.GetColor("_Color");
					_sharedArrowSelectedMaterial.SetColor("_Color", new global::UnityEngine.Color
					{
						r = 1.2f,
						g = 1.2f,
						b = 1.2f,
						a = color2.a
					});
				}
			}
			if (_connectionImage != null && _connectionImage.material != null)
			{
				_sharedConnectionDefaultMaterial = _connectionImage.material;
				_sharedConnectionSelectedMaterial = new global::UnityEngine.Material(_sharedConnectionDefaultMaterial);
				if (_sharedConnectionSelectedMaterial.HasProperty("_Color"))
				{
					global::UnityEngine.Color color3 = _sharedConnectionSelectedMaterial.GetColor("_Color");
					_sharedConnectionSelectedMaterial.SetColor("_Color", new global::UnityEngine.Color
					{
						r = 1.2f,
						g = 1.2f,
						b = 1.2f,
						a = color3.a
					});
				}
			}
		}

		private void DestroyMaterials()
		{
			int sharedMaterialRefCount = _sharedMaterialRefCount;
			_sharedMaterialRefCount = sharedMaterialRefCount + -1;
			if (sharedMaterialRefCount + -1 <= 0)
			{
				if (_sharedNoteSelectedMaterial != null)
				{
					UnityEngine.Object.Destroy(_sharedNoteSelectedMaterial);
					_sharedNoteSelectedMaterial = null;
				}
				_sharedNoteDefaultMaterial = null;
				if (_sharedArrowSelectedMaterial != null)
				{
					UnityEngine.Object.Destroy(_sharedArrowSelectedMaterial);
					_sharedArrowSelectedMaterial = null;
				}
				_sharedArrowDefaultMaterial = null;
				if (_sharedConnectionSelectedMaterial != null)
				{
					UnityEngine.Object.Destroy(_sharedConnectionSelectedMaterial);
					_sharedConnectionSelectedMaterial = null;
				}
				_sharedConnectionDefaultMaterial = null;
				_sharedMaterialRefCount = 0;
			}
		}

		public void Release()
		{
			if (NoteId != int.MinValue)
			{
				_imageParamsCached = false;
				_cachedIsSelected = true;
				NoteId = int.MinValue;
				noteTapPosition = global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.none;
				_noteBase = null;
				_cachedSetRectWidth = float.MinValue;
				_cachedYScale = float.MinValue;
				if (gameObject.activeSelf)
				{
					gameObject.SetActive(value: false);
				}
			}
		}

		public void Show(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase noteBase, long startTicks, long endTicks, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, global::UnityEngine.RectTransform parentRectTransform, float currentMusicScoreScale = 1f, in ParentRectContext? parentRectContext = null)
		{
			if (noteBase == null || MusicScoreMakerData == null)
			{
				return;
			}
			_parentRectTransform = parentRectTransform;
			_noteBase = noteBase;
			_currentMusicScoreScale = currentMusicScoreScale;
			int id = noteBase.id;
			bool imageParamsCached = _imageParamsCached;
			NoteId = id;
			global::Sekai.Live.NoteType noteType;
			if (imageParamsCached)
			{
				global::Sekai.Live.NoteType cachedNoteType = _cachedNoteType;
				noteType = noteBase.type;
				if (cachedNoteType == noteType)
				{
					if (_cachedNoteCategory == noteBase.category)
					{
						if (_cachedNoteDirection != noteBase.direction)
						{
							noteType = cachedNoteType;
						}
						else
						{
							if (_cachedIsSkip == noteBase.isSkip)
							{
								goto IL_02ae;
							}
							noteType = cachedNoteType;
						}
					}
					else
					{
						noteType = cachedNoteType;
					}
				}
			}
			else
			{
				noteType = noteBase.type;
			}
			SetImage(noteType, noteBase.category, global::Sekai.Live.NoteDirection.Default, noteBase.isSkip);
			SetArrowImage(noteBase.type, noteBase.category, noteBase.direction);
			SetConnectionImage(noteBase.type, noteBase.category);
			global::Sekai.Live.NoteCategory category = noteBase.category;
			_cachedNoteType = noteBase.type;
			_cachedNoteCategory = category;
			_cachedNoteDirection = noteBase.direction;
			bool isSkip = noteBase.isSkip;
			_imageParamsCached = true;
			_cachedSetRectWidth = float.MinValue;
			_cachedIsSkip = isSkip;
			IL_02ae:
			bool flag = MusicScoreMakerData.SelectedNoteTargetIdSet.Contains(noteBase.id);
			if (_cachedIsSelected != flag)
			{
				UpdateNoteColor(flag);
				_cachedIsSelected = flag;
			}
			if (noteBase.isSkip)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = MusicScoreMakerData.GetNoteIdCacheOrRebuild();
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = noteBase.FindPrevNote(noteIdCacheOrRebuild, isSkip: true);
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = noteBase.FindNextNote(noteIdCacheOrRebuild, isSkip: true);
				if (musicScoreNoteBase == null || musicScoreNoteBase2 == null)
				{
					gameObject.SetActive(value: false);
					return;
				}
				(long, float, float) tuple = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcSkipNoteLane(noteBase, musicScoreNoteBase, musicScoreNoteBase2, MusicScoreMakerData);
				UpdateRect(tuple.Item1, startTicks, endTicks, tuple.Item2, tuple.Item3, in parentRectContext);
			}
			else
			{
				long ticks = noteBase.ticks;
				int laneStart = noteBase.laneStart;
				int laneEnd = noteBase.laneEnd;
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNoteOperation(MusicScoreMakerData, ref ticks, ref laneStart, ref laneEnd, noteBase);
				UpdateRect(ticks, startTicks, endTicks, laneStart, laneEnd, in parentRectContext);
			}
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
		}

		private void SetConnectionImage(global::Sekai.Live.NoteType noteType, global::Sekai.Live.NoteCategory noteCategory)
		{
			NotePreviewImage[] connectionPreviewImages = _connectionPreviewImages;
			int num = connectionPreviewImages.Length;
			global::Sekai.UI.CustomImage connectionImage2;
			bool active;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if (connectionPreviewImages[(nint)num2]._noteType == noteType && connectionPreviewImages[(nint)num2]._noteCategory == noteCategory)
					{
						global::Sekai.UI.CustomImage connectionImage = _connectionImage;
						if (connectionImage is null)
						{
							throw new global::System.NullReferenceException();
						}
						connectionImage.sprite = connectionPreviewImages[(nint)num2].sprite;
						connectionImage2 = _connectionImage;
						active = true;
						break;
					}
					if (num != num3 + 1)
					{
						num2 = (uint)(num3 + 1);
						num3++;
						continue;
					}
					_connectionImage.sprite = null;
					connectionImage2 = _connectionImage;
					active = false;
					break;
				}
			}
			else
			{
				_connectionImage.sprite = null;
				connectionImage2 = _connectionImage;
				active = false;
			}
			connectionImage2.SetActive(active);
		}

		public void UpdateSelectedIndicator(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase noteBase, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData)
		{
			if (noteBase != null && MusicScoreMakerData != null)
			{
				UpdateNoteColor(MusicScoreMakerData.SelectedNoteTargetIdSet.Contains(noteBase.id));
			}
		}

		private void UpdateNoteColor(bool isSelected)
		{
			if (_noteImage != null)
			{
				global::UnityEngine.Color color = _noteImage.color;
				_noteImage.color = new global::UnityEngine.Color
				{
					r = ((!isSelected) ? 1f : 1.2f),
					g = ((!isSelected) ? 1f : 1.2f),
					b = ((!isSelected) ? 1f : 1.2f),
					a = color.a
				};
				global::UnityEngine.Material material = ((!isSelected) ? _sharedNoteDefaultMaterial : _sharedNoteSelectedMaterial);
				if (material != null)
				{
					_noteImage.material = material;
				}
			}
			if (_arrowImage != null)
			{
				global::UnityEngine.Color color2 = _arrowImage.color;
				_arrowImage.color = new global::UnityEngine.Color
				{
					r = ((!isSelected) ? 1f : 1.2f),
					g = ((!isSelected) ? 1f : 1.2f),
					b = ((!isSelected) ? 1f : 1.2f),
					a = color2.a
				};
				global::UnityEngine.Material material2 = ((!isSelected) ? _sharedArrowDefaultMaterial : _sharedArrowSelectedMaterial);
				if (material2 != null)
				{
					_arrowImage.material = material2;
				}
			}
			if (_connectionImage != null)
			{
				global::UnityEngine.Color color3 = _connectionImage.color;
				_connectionImage.color = new global::UnityEngine.Color
				{
					r = ((!isSelected) ? 1f : 1.2f),
					g = ((!isSelected) ? 1f : 1.2f),
					b = ((!isSelected) ? 1f : 1.2f),
					a = color3.a
				};
				global::UnityEngine.Material material3 = ((!isSelected) ? _sharedConnectionDefaultMaterial : _sharedConnectionSelectedMaterial);
				if (material3 != null)
				{
					_connectionImage.material = material3;
				}
			}
		}

		private void UpdateRect(long ticks, long startTicks, long endTicks, int laneStart, int laneEnd, in ParentRectContext? parentRectContext = null)
		{
			float height;
			float x;
			float parentWidth;
			if (parentRectContext.HasValue)
			{
				ParentRectContext value = parentRectContext.Value;
				float width = value.Width;
				float width2 = value.Width;
				height = value.Height;
				x = width2;
				parentWidth = width;
			}
			else
			{
				global::UnityEngine.Rect rect = _parentRectTransform.rect;
				float width3 = rect.width;
				float width4 = rect.width;
				height = rect.height;
				x = width4;
				parentWidth = width3;
			}
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			(float, float) tuple = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewCenterXAndWidth(laneStart, laneEnd, parentWidth);
			SetRect(showY: global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(startTicks, endTicks, new global::UnityEngine.Vector2
			{
				x = x,
				y = height
			}, zero, ticks), centerX: tuple.Item1, width: tuple.Item2);
		}

		private void UpdateRect(long ticks, long startTicks, long endTicks, float laneStart, float laneEnd, in ParentRectContext? parentRectContext = null)
		{
			float height;
			float x;
			global::UnityEngine.Vector2 parentPosition;
			float parentWidth;
			if (parentRectContext.HasValue)
			{
				ParentRectContext value = parentRectContext.Value;
				float width = value.Width;
				global::UnityEngine.Vector2 position = value.Position;
				float width2 = value.Width;
				height = value.Height;
				x = width2;
				parentPosition = position;
				parentWidth = width;
			}
			else
			{
				global::UnityEngine.Rect rect = _parentRectTransform.rect;
				global::UnityEngine.Vector3 position2 = _parentRectTransform.position;
				float width3 = rect.width;
				global::UnityEngine.Vector2 vector = new global::UnityEngine.Vector2
				{
					x = position2.x,
					y = position2.y
				};
				float width4 = rect.width;
				height = rect.height;
				x = width4;
				parentPosition = vector;
				parentWidth = width3;
			}
			(float, float) tuple = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewCenterXAndWidth(laneStart, laneEnd, parentWidth, parentPosition);
			SetRect(showY: global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(startTicks, endTicks, new global::UnityEngine.Vector2
			{
				x = x,
				y = height
			}, parentPosition, ticks), centerX: tuple.Item1, width: tuple.Item2);
		}

		private void SetRect(float centerX, float showY, float width)
		{
			_rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = centerX,
				y = showY
			};
			float noteScaleMultiplier = _noteScaleMultiplier;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			float num = global::System.Math.Abs(0f - noteScaleMultiplier);
			float num2 = global::System.Math.Abs(noteScaleMultiplier);
			float num3 = 0f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = global::System.Math.Abs(noteScaleMultiplier);
				float num8 = 0f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
			}
			else
			{
				num12 = epsilon * 8f;
			}
			float num13 = ((!(num < num12)) ? (1f / _noteScaleMultiplier) : 1f);
			if (_cachedSetRectWidth != width)
			{
				global::Sekai.UI.CustomImage noteImage = _noteImage;
				_cachedSetRectWidth = width;
				bool flag = noteImage.sprite == null;
				global::UnityEngine.RectTransform rectTransform = _noteImage.rectTransform;
				if (flag)
				{
					global::UnityEngine.Vector2 sizeDelta = _noteImage.rectTransform.sizeDelta;
					rectTransform.sizeDelta = new global::UnityEngine.Vector2
					{
						x = num13 * width,
						y = sizeDelta.y
					};
					global::UnityEngine.RectTransform rectTransform2 = _arrowImage.rectTransform;
					float y = _arrowImage.rectTransform.sizeDelta.y;
					rectTransform2.sizeDelta = new global::UnityEngine.Vector2
					{
						x = num13 * width,
						y = y
					};
				}
				else
				{
					float cachedNoteImageHeight = _cachedNoteImageHeight;
					rectTransform.sizeDelta = new global::UnityEngine.Vector2
					{
						x = num13 * width,
						y = cachedNoteImageHeight
					};
					if (_arrowImage.gameObject.activeSelf)
					{
						global::UnityEngine.RectTransform rectTransform2 = _arrowImage.rectTransform;
						float y = 112f;
						rectTransform2.sizeDelta = new global::UnityEngine.Vector2
						{
							x = num13 * width,
							y = y
						};
					}
				}
			}
			float num14 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateNoteYScale(_currentMusicScoreScale);
			float cachedYScale = _cachedYScale;
			float noteScaleMultiplier2 = _noteScaleMultiplier;
			if (num14 * noteScaleMultiplier2 != cachedYScale)
			{
				global::UnityEngine.RectTransform rectTransform3 = _rectTransform;
				_cachedYScale = num14 * noteScaleMultiplier2;
				rectTransform3.localScale = new global::UnityEngine.Vector3
				{
					x = noteScaleMultiplier2,
					y = num14 * noteScaleMultiplier2,
					z = 1f
				};
			}
		}

		public void SetImage(global::Sekai.Live.NoteType noteType, global::Sekai.Live.NoteCategory noteCategory, global::Sekai.Live.NoteDirection noteDirection, bool isSkip)
		{
			global::Sekai.UI.CustomImage noteImage = _noteImage;
			bool active;
			if (isSkip)
			{
				active = false;
			}
			else
			{
				noteImage.SetActive(active: true);
				NotePreviewImage[] notePreviewImages = _notePreviewImages;
				int num = notePreviewImages.Length;
				if (num < 1)
				{
					goto IL_0267;
				}
				long num2 = 0L;
				int num3 = 0;
				while (notePreviewImages[(nint)num2]._noteType != noteType || notePreviewImages[(nint)num2]._noteCategory != noteCategory)
				{
					if (num3 + 1 >= num)
					{
						goto IL_0267;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				global::Sekai.UI.CustomImage noteImage2 = _noteImage;
				if (noteImage2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				noteImage2.sprite = notePreviewImages[(nint)num2].sprite;
				float cachedNoteImageHeight;
				if (!(_noteImage.sprite != null))
				{
					cachedNoteImageHeight = 0f;
				}
				else
				{
					global::UnityEngine.Rect rect = _noteImage.sprite.rect;
					float pixelsPerUnit = _noteImage.pixelsPerUnit;
					cachedNoteImageHeight = rect.height / pixelsPerUnit;
				}
				_cachedNoteImageHeight = cachedNoteImageHeight;
				_noteImage.raycastPadding = global::UnityEngine.Vector4.zero;
				noteImage = _noteImage;
				active = true;
			}
			noteImage.SetActive(active);
			return;
			IL_0267:
			global::Sekai.UI.CustomImage noteImage3 = _noteImage;
			bool hideNoInGameSprite = _hideNoInGameSprite;
			noteImage3.SetActive(!hideNoInGameSprite);
			if (!hideNoInGameSprite)
			{
				_noteImage.sprite = _noInGameSprite;
				float cachedNoteImageHeight2;
				if (!(_noteImage.sprite != null))
				{
					cachedNoteImageHeight2 = 0f;
				}
				else
				{
					global::UnityEngine.Rect rect2 = _noteImage.sprite.rect;
					float pixelsPerUnit2 = _noteImage.pixelsPerUnit;
					cachedNoteImageHeight2 = rect2.height / pixelsPerUnit2;
				}
				_cachedNoteImageHeight = cachedNoteImageHeight2;
				global::Sekai.UI.CustomImage noteImage4 = _noteImage;
				if (_noInGameSprite != null)
				{
					noteImage4.raycastPadding = NoInGameSpriteRaycastPadding;
				}
				else
				{
					noteImage4.raycastPadding = global::UnityEngine.Vector4.zero;
				}
			}
		}

		private void SetArrowImage(global::Sekai.Live.NoteType noteType, global::Sekai.Live.NoteCategory noteCategory, global::Sekai.Live.NoteDirection noteDirection)
		{
			NotePreviewImage[] arrowPreviewImages = _arrowPreviewImages;
			int num = arrowPreviewImages.Length;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((noteCategory == global::Sekai.Live.NoteCategory.FrictionFlick || noteCategory == global::Sekai.Live.NoteCategory.Flick) && arrowPreviewImages[(nint)num2]._noteDirection == noteDirection && arrowPreviewImages[(nint)num2]._noteType == noteType)
					{
						global::Sekai.UI.CustomImage arrowImage = _arrowImage;
						if (arrowImage is null)
						{
							throw new global::System.NullReferenceException();
						}
						arrowImage.sprite = arrowPreviewImages[(nint)num2].sprite;
						_arrowImage.transform.localScale = new global::UnityEngine.Vector3
						{
							x = ((noteDirection != global::Sekai.Live.NoteDirection.Left) ? (-1f) : 1f),
							y = 1f,
							z = 1f
						};
						gameObject = _arrowImage.gameObject;
						active = true;
						break;
					}
					if (num2 + 1L < num)
					{
						num2++;
						continue;
					}
					gameObject = _arrowImage.gameObject;
					active = false;
					break;
				}
			}
			else
			{
				gameObject = _arrowImage.gameObject;
				active = false;
			}
			gameObject.SetActive(active);
		}

		private void OnClick(global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			if (_isInteractive && NoteId != int.MinValue)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewClickEvent onNotePreviewClickEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewClickEvent();
				int noteId = NoteId;
				onNotePreviewClickEvent.PointerEventData = pointerEventData;
				onNotePreviewClickEvent.NoteId = noteId;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(onNotePreviewClickEvent);
			}
		}

		private void OnDrag(global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			if (_isInteractive && NoteId != int.MinValue)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewDragEvent onNotePreviewDragEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewDragEvent();
				int noteId = NoteId;
				global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition noteTapPosition = this.noteTapPosition;
				onNotePreviewDragEvent.PointerEventData = pointerEventData;
				onNotePreviewDragEvent.NoteId = noteId;
				onNotePreviewDragEvent.NoteTapPosition = noteTapPosition;
				instance.Publish(onNotePreviewDragEvent);
			}
		}

		private void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			if (_isInteractive && NoteId != int.MinValue)
			{
				noteTapPosition = global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.center;
			}
		}

		private void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData pointerEventData, bool isLongPress, bool isDragging)
		{
			if (_isInteractive && NoteId != int.MinValue)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewPointerUpEvent onNotePreviewPointerUpEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewPointerUpEvent();
				int noteId = NoteId;
				global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition noteTapPosition = this.noteTapPosition;
				onNotePreviewPointerUpEvent.PointerEventData = pointerEventData;
				onNotePreviewPointerUpEvent.NoteId = noteId;
				onNotePreviewPointerUpEvent.NoteTapPosition = noteTapPosition;
				onNotePreviewPointerUpEvent.IsLongPress = isLongPress;
				onNotePreviewPointerUpEvent.IsDragging = isDragging;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(onNotePreviewPointerUpEvent);
				this.noteTapPosition = global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.none;
			}
		}
	}
}
