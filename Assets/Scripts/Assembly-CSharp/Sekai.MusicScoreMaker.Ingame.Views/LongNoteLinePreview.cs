using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using CP.Easing;
using Sekai.Live;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.CanvasRenderer))]
	public class LongNoteLinePreview : global::UnityEngine.UI.MaskableGraphic
	{
		public struct ViewData
		{
			public int ParentId { get; set; }

			public global::UnityEngine.Vector2 StartLeft { get; set; }

			public global::UnityEngine.Vector2 StartRight { get; set; }

			public global::UnityEngine.Vector2 EndLeft { get; set; }

			public global::UnityEngine.Vector2 EndRight { get; set; }

			public global::Sekai.Live.NoteLineType LineType { get; set; }

			public global::UnityEngine.Sprite Sprite { get; set; }

			public int Index { get; set; }

			public int IndexMax { get; set; }
		}

		private const float DefaultSegmentLength = 30f;

		[global::UnityEngine.SerializeField]
		private float _segmentLength = 30f;

		private bool _isSegmentLengthInitialized;

		private ViewData _viewData;

		private ViewData _meshViewData;

		private bool _hasMeshData;

		private global::UnityEngine.RectTransform _rectTransform;

		private static readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.Texture, global::UnityEngine.Material> _sharedDefaultMaterials = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Texture, global::UnityEngine.Material>();

		private static readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.Texture, global::UnityEngine.Material> _sharedSelectedMaterials = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Texture, global::UnityEngine.Material>();

		private static global::UnityEngine.Shader _sharedLineShader;

		private static int _sharedLineMaterialRefCount;

		private bool? _cachedIsSelected;

		private global::UnityEngine.Texture _cachedTexture;

		private global::UnityEngine.Sprite _cachedSprite;

		private float _cachedUV_u0;

		private float _cachedUV_u1;

		private float _cachedUV_v0y;

		private float _cachedUV_v2y;

		public override global::UnityEngine.Texture mainTexture
		{
			get
			{
				if (material != null)
				{
					if (!(material.mainTexture != null))
					{
						return global::UnityEngine.UI.Graphic.s_WhiteTexture;
					}
					return material.mainTexture;
				}
				return global::UnityEngine.UI.Graphic.s_WhiteTexture;
			}
		}

		public int NoteId => ((ViewData)_viewData).ParentId;

		private void EnsureSegmentLengthFromConfig()
		{
			if (!_isSegmentLengthInitialized)
			{
				float longNoteSegmentLength = global::Sekai.ClientConfig.MusicScoreMaker.LongNoteSegmentLength;
				if (longNoteSegmentLength > 0f)
				{
					_segmentLength = longNoteSegmentLength;
					_isSegmentLengthInitialized = true;
				}
			}
		}

		public void Setup()
		{
			gameObject.SetActive(value: false);
			_sharedLineMaterialRefCount++;
			if (_sharedLineShader == null)
			{
				_sharedLineShader = global::UnityEngine.Shader.Find("UI/Default");
			}
			_rectTransform = GetComponent<global::UnityEngine.RectTransform>();
		}

		private new void OnDestroy()
		{
			int sharedLineMaterialRefCount = _sharedLineMaterialRefCount;
			_sharedLineMaterialRefCount = sharedLineMaterialRefCount + -1;
			if (sharedLineMaterialRefCount + -1 > 0)
			{
				return;
			}
			foreach (global::UnityEngine.Material value in _sharedDefaultMaterials.Values)
			{
				if (value != null)
				{
					UnityEngine.Object.Destroy(value);
				}
			}
			_sharedDefaultMaterials.Clear();
			foreach (global::UnityEngine.Material value2 in _sharedSelectedMaterials.Values)
			{
				if (value2 != null)
				{
					UnityEngine.Object.Destroy(value2);
				}
			}
			_sharedSelectedMaterials.Clear();
			_sharedLineShader = null;
			_sharedLineMaterialRefCount = 0;
		}

		private static global::UnityEngine.Material GetOrCreateSharedMaterial(global::UnityEngine.Texture texture, bool isSelected)
		{
			global::System.Collections.Generic.Dictionary<global::UnityEngine.Texture, global::UnityEngine.Material> dictionary = ((!isSelected) ? _sharedDefaultMaterials : _sharedSelectedMaterials);
			global::UnityEngine.Material material;
			if (dictionary.TryGetValue(texture, out var value) && value != null)
			{
				material = value;
			}
			else
			{
				material = new global::UnityEngine.Material(_sharedLineShader);
				material.mainTexture = texture;
				if (isSelected)
				{
					material.SetColor("_Color", new global::UnityEngine.Color
					{
						r = 1.2f,
						g = 1.2f,
						b = 1.2f,
						a = 1f
					});
				}
				dictionary[texture] = material;
			}
			return material;
		}

		private bool IsScrollOnlyChange(in ViewData newData, in ViewData oldData, out float yDelta)
		{
			float y = newData.StartLeft.y;
			float y2 = oldData.StartLeft.y;
			yDelta = y - y2;
			if (newData.StartLeft.x == oldData.StartLeft.x && newData.StartRight.x == oldData.StartRight.x && newData.EndLeft.x == oldData.EndLeft.x && newData.EndRight.x == oldData.EndRight.x)
			{
				float y3 = newData.StartRight.y;
				float y4 = oldData.StartRight.y;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (global::System.Math.Abs(y - y2 - (y3 - y4)) < ((!(((!(global::System.Math.Abs(y3 - y4) > global::System.Math.Abs(y - y2))) ? global::System.Math.Abs(y - y2) : global::System.Math.Abs(y3 - y4)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(y3 - y4) > global::System.Math.Abs(y - y2))) ? global::System.Math.Abs(y - y2) : global::System.Math.Abs(y3 - y4)) * 1E-06f)))
				{
					float y5 = newData.EndLeft.y;
					float y6 = oldData.EndLeft.y;
					float num = yDelta;
					if (global::System.Math.Abs(num - (y5 - y6)) < ((!(((!(global::System.Math.Abs(y5 - y6) > global::System.Math.Abs(num))) ? global::System.Math.Abs(num) : global::System.Math.Abs(y5 - y6)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(y5 - y6) > global::System.Math.Abs(num))) ? global::System.Math.Abs(num) : global::System.Math.Abs(y5 - y6)) * 1E-06f)))
					{
						float y7 = newData.EndRight.y;
						float y8 = oldData.EndRight.y;
						float num2 = yDelta;
						if (global::System.Math.Abs(num2 - (y7 - y8)) < ((!(((!(global::System.Math.Abs(y7 - y8) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(y7 - y8)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(y7 - y8) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(y7 - y8)) * 1E-06f)) && newData.LineType == oldData.LineType && newData.Index == oldData.Index && newData.IndexMax == oldData.IndexMax)
						{
							return !(newData.Sprite != oldData.Sprite);
						}
					}
				}
			}
			return false;
		}

		public void UpdateView(ViewData viewData, bool isSelected = false)
		{
			if (!(viewData.Sprite == null) && !(viewData.Sprite.texture == null))
			{
				if (!gameObject.activeSelf)
				{
					gameObject.SetActive(value: true);
				}
				global::UnityEngine.Texture2D texture = viewData.Sprite.texture;
				bool flag = _cachedTexture != texture;
				if ((((!((bool?)_cachedIsSelected).HasValue) ? 1 : (((_cachedIsSelected.Value != isSelected) ? 1 : 0) & 1)) | (flag ? 1 : 0)) != 0)
				{
					_cachedTexture = texture;
					bool? flag2 = null;
					_cachedIsSelected = isSelected;
					material = GetOrCreateSharedMaterial(texture, isSelected);
				}
				if (_hasMeshData && IsScrollOnlyChange((ViewData)viewData, in _viewData, out var yDelta))
				{
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					float num = global::System.Math.Abs(0f - yDelta);
					float num2 = global::System.Math.Abs(yDelta);
					float num3 = 0f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					float num12;
					if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
					{
						float num7 = global::System.Math.Abs(yDelta);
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
					if (!(num < num12))
					{
						global::UnityEngine.Vector2 anchoredPosition = _rectTransform.anchoredPosition;
						_rectTransform.anchoredPosition = new global::UnityEngine.Vector2
						{
							x = anchoredPosition.x,
							y = yDelta + anchoredPosition.y
						};
					}
					_viewData = viewData;
				}
				else
				{
					_rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
					_meshViewData = viewData;
					_viewData = viewData;
					_hasMeshData = true;
					CacheSpriteUVs(viewData.Sprite);
					SetVerticesDirty();
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Sprite or its texture is null.");
				if (gameObject.activeSelf)
				{
					gameObject.SetActive(value: false);
				}
			}
		}

		private void CacheSpriteUVs(global::UnityEngine.Sprite sprite)
		{
			if (!(_cachedSprite == sprite))
			{
				_cachedSprite = sprite;
				global::UnityEngine.Vector2[] uv = sprite.uv;
				int num = uv.Length;
				_cachedUV_u0 = uv[0].x;
				if (num == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float y = uv[0].y;
				_cachedUV_u1 = uv[1].x;
				_cachedUV_v0y = y;
				_cachedUV_v2y = uv[2].y;
			}
		}

		public void ResetForPool()
		{
			_cachedIsSelected = null;
			_cachedTexture = null;
			_cachedSprite = null;
			_hasMeshData = false;
			_meshViewData = default;
			_viewData = default;
			_rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
		}

		public void UpdateColor(bool isSelected)
		{
			bool? flag = null;
			_cachedIsSelected = isSelected;
			color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			if (_cachedTexture != null)
			{
				material = GetOrCreateSharedMaterial(_cachedTexture, isSelected);
			}
		}

		protected override void OnPopulateMesh(global::UnityEngine.UI.VertexHelper vh)
		{
			vh.Clear();
			if (((ViewData)_meshViewData).LineType != global::Sekai.Live.NoteLineType.Linear)
			{
				PopulateEasedMesh(vh);
			}
			else
			{
				PopulateStraightMesh(vh);
			}
		}

		private void PopulateStraightMesh(global::UnityEngine.UI.VertexHelper vh)
		{
			int indexMax = ((ViewData)_meshViewData).IndexMax;
			int index = ((ViewData)_meshViewData).Index;
			float cachedUV_v0y = _cachedUV_v0y;
			float cachedUV_v2y = _cachedUV_v2y;
			global::UnityEngine.Color color = this.color;
			int currentVertCount = vh.currentVertCount;
			float x = ((ViewData)_meshViewData).StartLeft.x;
			float y = ((ViewData)_meshViewData).StartLeft.y;
			global::UnityEngine.Color32 color2 = color;
			float cachedUV_u = _cachedUV_u0;
			global::UnityEngine.Vector3 position = new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			};
			global::UnityEngine.Vector4 uv = new global::UnityEngine.Vector4
			{
				x = cachedUV_u
			};
			float num = cachedUV_v2y - cachedUV_v0y;
			float num7;
			if (!((float)(indexMax - index) / (float)indexMax < 0f))
			{
				float num2 = (float)(indexMax - index) / (float)indexMax;
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			else
			{
				num7 = 0f;
			}
			uv.y = cachedUV_v0y + num * num7;
			vh.AddVert(position, color2, uv);
			float x2 = ((ViewData)_meshViewData).StartRight.x;
			float y2 = ((ViewData)_meshViewData).StartRight.y;
			global::UnityEngine.Color32 color3 = color;
			float cachedUV_u2 = _cachedUV_u1;
			global::UnityEngine.Vector3 position2 = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2
			};
			global::UnityEngine.Vector4 uv2 = new global::UnityEngine.Vector4
			{
				x = cachedUV_u2
			};
			float num8 = cachedUV_v2y - cachedUV_v0y;
			float num14;
			if (!((float)(indexMax - index) / (float)indexMax < 0f))
			{
				float num9 = (float)(indexMax - index) / (float)indexMax;
				float num10 = 1f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
			}
			else
			{
				num14 = 0f;
			}
			uv2.y = cachedUV_v0y + num8 * num14;
			vh.AddVert(position2, color3, uv2);
			float x3 = ((ViewData)_meshViewData).EndLeft.x;
			float y3 = ((ViewData)_meshViewData).EndLeft.y;
			global::UnityEngine.Color32 color4 = color;
			float cachedUV_u3 = _cachedUV_u0;
			global::UnityEngine.Vector3 position3 = new global::UnityEngine.Vector3
			{
				x = x3,
				y = y3
			};
			global::UnityEngine.Vector4 uv3 = new global::UnityEngine.Vector4
			{
				x = cachedUV_u3
			};
			float num15 = cachedUV_v2y - cachedUV_v0y;
			float num21;
			if (!((float)(indexMax + ~index) / (float)indexMax < 0f))
			{
				float num16 = (float)(indexMax + ~index) / (float)indexMax;
				float num17 = 1f;
				float num18 = num16;
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
			}
			else
			{
				num21 = 0f;
			}
			uv3.y = cachedUV_v0y + num15 * num21;
			vh.AddVert(position3, color4, uv3);
			float x4 = ((ViewData)_meshViewData).EndRight.x;
			float y4 = ((ViewData)_meshViewData).EndRight.y;
			global::UnityEngine.Color32 color5 = color;
			float cachedUV_u4 = _cachedUV_u1;
			global::UnityEngine.Vector3 position4 = new global::UnityEngine.Vector3
			{
				x = x4,
				y = y4
			};
			global::UnityEngine.Vector4 uv4 = new global::UnityEngine.Vector4
			{
				x = cachedUV_u4
			};
			float num22 = cachedUV_v2y - cachedUV_v0y;
			float num28;
			if (!((float)(indexMax + ~index) / (float)indexMax < 0f))
			{
				float num23 = (float)(indexMax + ~index) / (float)indexMax;
				float num24 = 1f;
				float num25 = num23;
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				num28 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 < num24)) ? num24 : num25))))));
			}
			else
			{
				num28 = 0f;
			}
			uv4.y = cachedUV_v0y + num22 * num28;
			vh.AddVert(position4, color5, uv4);
			vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
			vh.AddTriangle(currentVertCount + 1, currentVertCount + 2, currentVertCount + 3);
		}

		private void PopulateEasedMesh(global::UnityEngine.UI.VertexHelper vh)
		{
			int num = CalculateSegmentCount(((ViewData)_meshViewData).StartLeft, ((ViewData)_meshViewData).EndLeft);
			int indexMax = ((ViewData)_meshViewData).IndexMax;
			int index = ((ViewData)_meshViewData).Index;
			float y = ((ViewData)_meshViewData).StartLeft.y;
			float x = ((ViewData)_meshViewData).StartLeft.x;
			float x2 = ((ViewData)_meshViewData).StartRight.x;
			float y2 = ((ViewData)_meshViewData).StartRight.y;
			float cachedUV_v0y = _cachedUV_v0y;
			float cachedUV_v2y = _cachedUV_v2y;
			global::Sekai.Live.NoteLineType lineType = ((ViewData)_meshViewData).LineType;
			global::UnityEngine.Color color = this.color;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::CP.Easing.Quad).TypeHandle);
				float num4;
				if (lineType == global::Sekai.Live.NoteLineType.EaseOut)
				{
					float num3 = global::CP.Easing.Quad.EaseOut(1f / (float)num * (float)num2);
					num4 = global::CP.Easing.Quad.EaseOut(1f / (float)num * (float)(num2 + 1));
				}
				else
				{
					float num5 = global::CP.Easing.Quad.EaseIn(1f / (float)num * (float)num2);
					num4 = global::CP.Easing.Quad.EaseIn(1f / (float)num * (float)(num2 + 1));
				}
				float x3 = ((ViewData)_meshViewData).StartLeft.x;
				float x4 = ((ViewData)_meshViewData).EndLeft.x;
				float x5 = ((ViewData)_meshViewData).StartRight.x;
				float x6 = ((ViewData)_meshViewData).EndRight.x;
				float y3 = ((ViewData)_meshViewData).StartRight.y;
				float y4 = ((ViewData)_meshViewData).EndRight.y;
				float y5 = ((ViewData)_meshViewData).StartLeft.y;
				float y6 = ((ViewData)_meshViewData).EndLeft.y;
				int currentVertCount = vh.currentVertCount;
				global::UnityEngine.Color32 color2 = color;
				float cachedUV_u = _cachedUV_u0;
				global::UnityEngine.Vector3 position = new global::UnityEngine.Vector3
				{
					x = x,
					y = y
				};
				global::UnityEngine.Vector4 uv = new global::UnityEngine.Vector4
				{
					x = cachedUV_u
				};
				float num6 = cachedUV_v2y - cachedUV_v0y;
				float num12;
				if (!((float)(indexMax - index) / (float)indexMax < 0f))
				{
					float num7 = (float)(indexMax - index) / (float)indexMax;
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				float num13 = cachedUV_v0y + num6 * num12;
				float num14 = cachedUV_v2y - cachedUV_v0y;
				float num20;
				if (!((float)(indexMax + ~index) / (float)indexMax < 0f))
				{
					float num15 = (float)(indexMax + ~index) / (float)indexMax;
					float num16 = 1f;
					float num17 = num15;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
				else
				{
					num20 = 0f;
				}
				float num21 = cachedUV_v0y + num14 * num20;
				float num22 = cachedUV_v2y - cachedUV_v0y;
				float num28;
				if (!((float)(indexMax - index) / (float)indexMax < 0f))
				{
					float num23 = (float)(indexMax - index) / (float)indexMax;
					float num24 = 1f;
					float num25 = num23;
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					num28 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 < num24)) ? num24 : num25))))));
				}
				else
				{
					num28 = 0f;
				}
				float num29 = num21 - (cachedUV_v0y + num22 * num28);
				float num35;
				if (!(1f / (float)num * (float)num2 < 0f))
				{
					float num30 = 1f / (float)num * (float)num2;
					float num31 = 1f;
					float num32 = num30;
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
					uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					num35 = ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(num32 < num31)) ? num31 : num32))))));
				}
				else
				{
					num35 = 0f;
				}
				uv.y = num13 + num29 * num35;
				vh.AddVert(position, color2, uv);
				global::UnityEngine.Color32 color3 = color;
				float cachedUV_u2 = _cachedUV_u1;
				global::UnityEngine.Vector3 position2 = new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2
				};
				global::UnityEngine.Vector4 uv2 = new global::UnityEngine.Vector4
				{
					x = cachedUV_u2
				};
				float num36 = cachedUV_v2y - cachedUV_v0y;
				float num42;
				if (!((float)(indexMax - index) / (float)indexMax < 0f))
				{
					float num37 = (float)(indexMax - index) / (float)indexMax;
					float num38 = 1f;
					float num39 = num37;
					uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
					uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
					num42 = ((num39 == num38) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | num41)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : ((!(num39 < num38)) ? num38 : num39))))));
				}
				else
				{
					num42 = 0f;
				}
				float num43 = cachedUV_v0y + num36 * num42;
				float num44 = cachedUV_v2y - cachedUV_v0y;
				float num50;
				if (!((float)(indexMax + ~index) / (float)indexMax < 0f))
				{
					float num45 = (float)(indexMax + ~index) / (float)indexMax;
					float num46 = 1f;
					float num47 = num45;
					uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
					uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
					num50 = ((num47 == num46) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | num49)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : ((!(num47 < num46)) ? num46 : num47))))));
				}
				else
				{
					num50 = 0f;
				}
				float num51 = cachedUV_v0y + num44 * num50;
				float num52 = cachedUV_v2y - cachedUV_v0y;
				float num58;
				if (!((float)(indexMax - index) / (float)indexMax < 0f))
				{
					float num53 = (float)(indexMax - index) / (float)indexMax;
					float num54 = 1f;
					float num55 = num53;
					uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
					uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
					num58 = ((num55 == num54) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | num57)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : ((!(num55 < num54)) ? num54 : num55))))));
				}
				else
				{
					num58 = 0f;
				}
				float num59 = num51 - (cachedUV_v0y + num52 * num58);
				float num65;
				if (!(1f / (float)num * (float)num2 < 0f))
				{
					float num60 = 1f / (float)num * (float)num2;
					float num61 = 1f;
					float num62 = num60;
					uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
					uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
					num65 = ((num62 == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | num64)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : ((!(num62 < num61)) ? num61 : num62))))));
				}
				else
				{
					num65 = 0f;
				}
				uv2.y = num43 + num59 * num65;
				vh.AddVert(position2, color3, uv2);
				global::UnityEngine.Color32 color4 = color;
				float cachedUV_u3 = _cachedUV_u0;
				global::UnityEngine.Vector3 vector = default;
				float num71;
				if (!(num4 < 0f))
				{
					float num66 = num4;
					float num67 = 1f;
					float num68 = num66;
					uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
					uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
					num71 = ((num68 == num67) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | num70)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : ((!(num68 < num67)) ? num67 : num68))))));
				}
				else
				{
					num71 = 0f;
				}
				vector.x = x3 + num71 * (x4 - x3);
				float num77;
				if (!(1f / (float)num * (float)(num2 + 1) < 0f))
				{
					float num72 = 1f / (float)num * (float)(num2 + 1);
					float num73 = 1f;
					float num74 = num72;
					uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
					uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
					num77 = ((num74 == num73) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | num76)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : ((!(num74 < num73)) ? num73 : num74))))));
				}
				else
				{
					num77 = 0f;
				}
				vector.y = y5 + num77 * (y6 - y5);
				global::UnityEngine.Vector3 position3 = vector;
				global::UnityEngine.Vector4 uv3 = new global::UnityEngine.Vector4
				{
					x = cachedUV_u3
				};
				float num78 = cachedUV_v2y - cachedUV_v0y;
				float num84;
				if (!((float)(indexMax - index) / (float)indexMax < 0f))
				{
					float num79 = (float)(indexMax - index) / (float)indexMax;
					float num80 = 1f;
					float num81 = num79;
					uint num82 = (uint)global::System.BitConverter.SingleToInt32Bits(num81);
					uint num83 = (uint)global::System.BitConverter.SingleToInt32Bits(num80);
					num84 = ((num81 == num80) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | num83)) : (((num82 & 0x7FFFFFFF) > 2139095040 && (num82 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040 && (num83 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : ((!(num81 < num80)) ? num80 : num81))))));
				}
				else
				{
					num84 = 0f;
				}
				float num85 = cachedUV_v0y + num78 * num84;
				float num86 = cachedUV_v2y - cachedUV_v0y;
				float num92;
				if (!((float)(indexMax + ~index) / (float)indexMax < 0f))
				{
					float num87 = (float)(indexMax + ~index) / (float)indexMax;
					float num88 = 1f;
					float num89 = num87;
					uint num90 = (uint)global::System.BitConverter.SingleToInt32Bits(num89);
					uint num91 = (uint)global::System.BitConverter.SingleToInt32Bits(num88);
					num92 = ((num89 == num88) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | num91)) : (((num90 & 0x7FFFFFFF) > 2139095040 && (num90 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num91 & 0x7FFFFFFF) > 2139095040 && (num91 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num90 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num91 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : ((!(num89 < num88)) ? num88 : num89))))));
				}
				else
				{
					num92 = 0f;
				}
				float num93 = cachedUV_v0y + num86 * num92;
				float num94 = cachedUV_v2y - cachedUV_v0y;
				float num100;
				if (!((float)(indexMax - index) / (float)indexMax < 0f))
				{
					float num95 = (float)(indexMax - index) / (float)indexMax;
					float num96 = 1f;
					float num97 = num95;
					uint num98 = (uint)global::System.BitConverter.SingleToInt32Bits(num97);
					uint num99 = (uint)global::System.BitConverter.SingleToInt32Bits(num96);
					num100 = ((num97 == num96) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | num99)) : (((num98 & 0x7FFFFFFF) > 2139095040 && (num98 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num99 & 0x7FFFFFFF) > 2139095040 && (num99 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num99 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num99 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num99 | 0x400000)) : ((!(num97 < num96)) ? num96 : num97))))));
				}
				else
				{
					num100 = 0f;
				}
				float num101 = num93 - (cachedUV_v0y + num94 * num100);
				float num107;
				if (!(1f / (float)num * (float)(num2 + 1) < 0f))
				{
					float num102 = 1f / (float)num * (float)(num2 + 1);
					float num103 = 1f;
					float num104 = num102;
					uint num105 = (uint)global::System.BitConverter.SingleToInt32Bits(num104);
					uint num106 = (uint)global::System.BitConverter.SingleToInt32Bits(num103);
					num107 = ((num104 == num103) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | num106)) : (((num105 & 0x7FFFFFFF) > 2139095040 && (num105 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040 && (num106 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : ((!(num104 < num103)) ? num103 : num104))))));
				}
				else
				{
					num107 = 0f;
				}
				uv3.y = num85 + num101 * num107;
				vh.AddVert(position3, color4, uv3);
				global::UnityEngine.Color32 color5 = color;
				float cachedUV_u4 = _cachedUV_u1;
				global::UnityEngine.Vector3 vector2 = default;
				float num113;
				if (!(num4 < 0f))
				{
					float num108 = num4;
					float num109 = 1f;
					float num110 = num108;
					uint num111 = (uint)global::System.BitConverter.SingleToInt32Bits(num110);
					uint num112 = (uint)global::System.BitConverter.SingleToInt32Bits(num109);
					num113 = ((num110 == num109) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | num112)) : (((num111 & 0x7FFFFFFF) > 2139095040 && (num111 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040 && (num112 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num111 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : ((!(num110 < num109)) ? num109 : num110))))));
				}
				else
				{
					num113 = 0f;
				}
				vector2.x = x5 + num113 * (x6 - x5);
				float num119;
				if (!(1f / (float)num * (float)(num2 + 1) < 0f))
				{
					float num114 = 1f / (float)num * (float)(num2 + 1);
					float num115 = 1f;
					float num116 = num114;
					uint num117 = (uint)global::System.BitConverter.SingleToInt32Bits(num116);
					uint num118 = (uint)global::System.BitConverter.SingleToInt32Bits(num115);
					num119 = ((num116 == num115) ? global::System.BitConverter.Int32BitsToSingle((int)(num117 | num118)) : (((num117 & 0x7FFFFFFF) > 2139095040 && (num117 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num117 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040 && (num118 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num117 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num117 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : ((!(num116 < num115)) ? num115 : num116))))));
				}
				else
				{
					num119 = 0f;
				}
				vector2.y = y3 + num119 * (y4 - y3);
				global::UnityEngine.Vector3 position4 = vector2;
				global::UnityEngine.Vector4 uv4 = new global::UnityEngine.Vector4
				{
					x = cachedUV_u4
				};
				float num120 = cachedUV_v2y - cachedUV_v0y;
				float num126;
				if (!((float)(indexMax - index) / (float)indexMax < 0f))
				{
					float num121 = (float)(indexMax - index) / (float)indexMax;
					float num122 = 1f;
					float num123 = num121;
					uint num124 = (uint)global::System.BitConverter.SingleToInt32Bits(num123);
					uint num125 = (uint)global::System.BitConverter.SingleToInt32Bits(num122);
					num126 = ((num123 == num122) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | num125)) : (((num124 & 0x7FFFFFFF) > 2139095040 && (num124 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num124 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : ((!(num123 < num122)) ? num122 : num123))))));
				}
				else
				{
					num126 = 0f;
				}
				float num127 = cachedUV_v0y + num120 * num126;
				float num128 = cachedUV_v2y - cachedUV_v0y;
				float num134;
				if (!((float)(indexMax + ~index) / (float)indexMax < 0f))
				{
					float num129 = (float)(indexMax + ~index) / (float)indexMax;
					float num130 = 1f;
					float num131 = num129;
					uint num132 = (uint)global::System.BitConverter.SingleToInt32Bits(num131);
					uint num133 = (uint)global::System.BitConverter.SingleToInt32Bits(num130);
					num134 = ((num131 == num130) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | num133)) : (((num132 & 0x7FFFFFFF) > 2139095040 && (num132 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040 && (num133 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : ((!(num131 < num130)) ? num130 : num131))))));
				}
				else
				{
					num134 = 0f;
				}
				float num135 = cachedUV_v0y + num128 * num134;
				float num136 = cachedUV_v2y - cachedUV_v0y;
				float num142;
				if (!((float)(indexMax - index) / (float)indexMax < 0f))
				{
					float num137 = (float)(indexMax - index) / (float)indexMax;
					float num138 = 1f;
					float num139 = num137;
					uint num140 = (uint)global::System.BitConverter.SingleToInt32Bits(num139);
					uint num141 = (uint)global::System.BitConverter.SingleToInt32Bits(num138);
					num142 = ((num139 == num138) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | num141)) : (((num140 & 0x7FFFFFFF) > 2139095040 && (num140 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040 && (num141 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : ((!(num139 < num138)) ? num138 : num139))))));
				}
				else
				{
					num142 = 0f;
				}
				float num143 = num135 - (cachedUV_v0y + num136 * num142);
				float num149;
				if (!(1f / (float)num * (float)(num2 + 1) < 0f))
				{
					float num144 = 1f / (float)num * (float)(num2 + 1);
					float num145 = 1f;
					float num146 = num144;
					uint num147 = (uint)global::System.BitConverter.SingleToInt32Bits(num146);
					uint num148 = (uint)global::System.BitConverter.SingleToInt32Bits(num145);
					num149 = ((num146 == num145) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | num148)) : (((num147 & 0x7FFFFFFF) > 2139095040 && (num147 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : (((num148 & 0x7FFFFFFF) > 2139095040 && (num148 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num148 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : (((num148 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num148 | 0x400000)) : ((!(num146 < num145)) ? num145 : num146))))));
				}
				else
				{
					num149 = 0f;
				}
				uv4.y = num127 + num143 * num149;
				vh.AddVert(position4, color5, uv4);
				vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
				vh.AddTriangle(currentVertCount + 1, currentVertCount + 2, currentVertCount + 3);
				if (num == num2 + 1)
				{
					break;
				}
				int num150 = num2 + 1;
				float num156;
				if (!(num4 < 0f))
				{
					float num151 = num4;
					float num152 = 1f;
					float num153 = num151;
					uint num154 = (uint)global::System.BitConverter.SingleToInt32Bits(num153);
					uint num155 = (uint)global::System.BitConverter.SingleToInt32Bits(num152);
					num156 = ((num153 == num152) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | num155)) : (((num154 & 0x7FFFFFFF) > 2139095040 && (num154 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | 0x400000)) : (((num155 & 0x7FFFFFFF) > 2139095040 && (num155 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num155 | 0x400000)) : (((num154 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | 0x400000)) : (((num155 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num155 | 0x400000)) : ((!(num153 < num152)) ? num152 : num153))))));
				}
				else
				{
					num156 = 0f;
				}
				float num157 = x3 + num156 * (x4 - x3);
				float num163;
				if (!(1f / (float)num * (float)(num2 + 1) < 0f))
				{
					float num158 = 1f / (float)num * (float)(num2 + 1);
					float num159 = 1f;
					float num160 = num158;
					uint num161 = (uint)global::System.BitConverter.SingleToInt32Bits(num160);
					uint num162 = (uint)global::System.BitConverter.SingleToInt32Bits(num159);
					num163 = ((num160 == num159) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 | num162)) : (((num161 & 0x7FFFFFFF) > 2139095040 && (num161 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 | 0x400000)) : (((num162 & 0x7FFFFFFF) > 2139095040 && (num162 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : (((num161 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 | 0x400000)) : (((num162 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : ((!(num160 < num159)) ? num159 : num160))))));
				}
				else
				{
					num163 = 0f;
				}
				float num164 = y5 + num163 * (y6 - y5);
				float num170;
				if (!(num4 < 0f))
				{
					float num165 = num4;
					float num166 = 1f;
					float num167 = num165;
					uint num168 = (uint)global::System.BitConverter.SingleToInt32Bits(num167);
					uint num169 = (uint)global::System.BitConverter.SingleToInt32Bits(num166);
					num170 = ((num167 == num166) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | num169)) : (((num168 & 0x7FFFFFFF) > 2139095040 && (num168 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : (((num169 & 0x7FFFFFFF) > 2139095040 && (num169 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : (((num168 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : (((num169 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : ((!(num167 < num166)) ? num166 : num167))))));
				}
				else
				{
					num170 = 0f;
				}
				float num171 = x5 + num170 * (x6 - x5);
				float num177;
				if (!(1f / (float)num * (float)(num2 + 1) < 0f))
				{
					float num172 = 1f / (float)num * (float)(num2 + 1);
					float num173 = 1f;
					float num174 = num172;
					uint num175 = (uint)global::System.BitConverter.SingleToInt32Bits(num174);
					uint num176 = (uint)global::System.BitConverter.SingleToInt32Bits(num173);
					num177 = ((num174 == num173) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | num176)) : (((num175 & 0x7FFFFFFF) > 2139095040 && (num175 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : (((num176 & 0x7FFFFFFF) > 2139095040 && (num176 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num176 | 0x400000)) : (((num175 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : (((num176 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num176 | 0x400000)) : ((!(num174 < num173)) ? num173 : num174))))));
				}
				else
				{
					num177 = 0f;
				}
				y2 = y3 + num177 * (y4 - y3);
				x2 = num171;
				y = num164;
				x = num157;
				num2 = num150;
			}
		}

		private int CalculateSegmentCount(global::UnityEngine.Vector2 lineStartPoint, global::UnityEngine.Vector2 lineEndPoint)
		{
			float segmentLength;
			if (!_isSegmentLengthInitialized)
			{
				float longNoteSegmentLength = global::Sekai.ClientConfig.MusicScoreMaker.LongNoteSegmentLength;
				if (!(longNoteSegmentLength > 0f))
				{
					segmentLength = _segmentLength;
					int num;
					if ((float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((lineStartPoint.x - lineEndPoint.x) * (lineStartPoint.x - lineEndPoint.x) + (lineStartPoint.y - lineEndPoint.y) * (lineStartPoint.y - lineEndPoint.y)) / segmentLength) == float.PositiveInfinity)
					{
						num = int.MinValue;
					}
					else
					{
						float num2 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((lineStartPoint.x - lineEndPoint.x) * (lineStartPoint.x - lineEndPoint.x) + (lineStartPoint.y - lineEndPoint.y) * (lineStartPoint.y - lineEndPoint.y)) / segmentLength);
						num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
					}
					int result;
					if (num > 1)
					{
						if ((float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((lineStartPoint.x - lineEndPoint.x) * (lineStartPoint.x - lineEndPoint.x) + (lineStartPoint.y - lineEndPoint.y) * (lineStartPoint.y - lineEndPoint.y)) / segmentLength) == float.PositiveInfinity)
						{
							result = int.MinValue;
						}
						else
						{
							float num3 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((lineStartPoint.x - lineEndPoint.x) * (lineStartPoint.x - lineEndPoint.x) + (lineStartPoint.y - lineEndPoint.y) * (lineStartPoint.y - lineEndPoint.y)) / segmentLength);
							result = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
						}
					}
					else
					{
						result = 1;
					}
					return result;
				}
				_segmentLength = longNoteSegmentLength;
				_isSegmentLengthInitialized = true;
			}
			segmentLength = _segmentLength;
			int num4;
			if ((float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((lineStartPoint.x - lineEndPoint.x) * (lineStartPoint.x - lineEndPoint.x) + (lineStartPoint.y - lineEndPoint.y) * (lineStartPoint.y - lineEndPoint.y)) / segmentLength) == float.PositiveInfinity)
			{
				num4 = int.MinValue;
			}
			else
			{
				float num5 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((lineStartPoint.x - lineEndPoint.x) * (lineStartPoint.x - lineEndPoint.x) + (lineStartPoint.y - lineEndPoint.y) * (lineStartPoint.y - lineEndPoint.y)) / segmentLength);
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int result2;
			if (num4 > 1)
			{
				if ((float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((lineStartPoint.x - lineEndPoint.x) * (lineStartPoint.x - lineEndPoint.x) + (lineStartPoint.y - lineEndPoint.y) * (lineStartPoint.y - lineEndPoint.y)) / segmentLength) == float.PositiveInfinity)
				{
					result2 = int.MinValue;
				}
				else
				{
					float num6 = (float)global::System.Math.Ceiling((float)global::System.Math.Sqrt((lineStartPoint.x - lineEndPoint.x) * (lineStartPoint.x - lineEndPoint.x) + (lineStartPoint.y - lineEndPoint.y) * (lineStartPoint.y - lineEndPoint.y)) / segmentLength);
					result2 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
			}
			else
			{
				result2 = 1;
			}
			return result2;
		}

		public bool IsPointerOver(global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(_rectTransform, pointerEventData.position, pointerEventData.pressEventCamera, out var localPoint);
			global::UnityEngine.Mesh mesh = canvasRenderer.GetMesh();
			bool flag2;
			if (!(mesh == null))
			{
				global::UnityEngine.Vector3[] vertices = mesh.vertices;
				int[] triangles = mesh.triangles;
				int num = triangles.Length;
				if (num < 1)
				{
					flag2 = false;
				}
				else
				{
					int num2 = 2;
					long num3 = 2L;
					while (true)
					{
						if ((uint)(num2 + -2) >= (uint)num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (vertices == null)
						{
							throw new global::System.NullReferenceException();
						}
						int num4 = triangles[num2 + -2];
						int num5 = vertices.Length;
						if ((uint)num4 >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num6 = triangles[num2 + -1];
						if ((uint)num6 >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num7 = triangles[(nint)num3];
						if ((uint)num7 >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float x = vertices[num4].x;
						float y = vertices[num4].y;
						float x2 = vertices[num6].x;
						float y2 = vertices[num6].y;
						float x3 = vertices[num7].x;
						float y3 = vertices[num7].y;
						flag2 = IsPointInTriangle(localPoint, new global::UnityEngine.Vector2
						{
							x = x,
							y = y
						}, new global::UnityEngine.Vector2
						{
							x = x2,
							y = y2
						}, new global::UnityEngine.Vector2
						{
							x = x3,
							y = y3
						});
						if (flag2)
						{
							break;
						}
						num = triangles.Length;
						if (num2 + 1 >= num)
						{
							break;
						}
						num3 = (uint)(num2 + 3);
						num2 += 3;
					}
				}
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		private bool IsPointInTriangle(global::UnityEngine.Vector2 point, global::UnityEngine.Vector2 v1, global::UnityEngine.Vector2 v2, global::UnityEngine.Vector2 v3)
		{
			if (!((point.x - v2.x) * (v1.y - v2.y) - (v1.x - v2.x) * (point.y - v2.y) < 0f) != (point.x - v3.x) * (v2.y - v3.y) - (v2.x - v3.x) * (point.y - v3.y) < 0f)
			{
				return !((point.x - v1.x) * (v3.y - v1.y) - (point.y - v1.y) * (v3.x - v1.x) < 0f) ^ ((point.x - v3.x) * (v2.y - v3.y) - (v2.x - v3.x) * (point.y - v3.y) < 0f);
			}
			return false;
		}

		public void SetActive(bool flag)
		{
			if (gameObject.activeSelf != flag)
			{
				gameObject.SetActive(flag);
			}
		}
	}
}
