using System;
using System.Collections.Generic;
using ReSekai.Decompiler;

using Sekai.Core;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI.Book
{
	public class BookView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform pageParent;

		[global::UnityEngine.RangeAttribute(0f, 3f)]
		[global::UnityEngine.SerializeField]
		private float TurnTime = 0.5f;

		[global::UnityEngine.RangeAttribute(-2f, 2f)]
		[global::UnityEngine.SerializeField]
		private float TurnPageTilt = 1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader shader;

		[global::UnityEngine.SerializeField]
		private float scaleOffset = 0.025f;

		public global::System.Action OnPageChanged;

		private int pageID;

		private float currentPosition;

		private float currentPageIndex;

		private global::UnityEngine.Material mat;

		private global::UnityEngine.Vector2? resolution;

		private global::UnityEngine.Vector2? viewSize;

		public float currentTime = -1f;

		private float startPosition;

		private bool isHalf = true;

		private const float HalfView = 0.45f;

		private bool isCanClose;

		private global::UnityEngine.UI.HorizontalLayoutGroup layoutGroup;

		private global::System.Collections.Generic.List<global::UnityEngine.GameObject> children;

		private const float Threshold = 0.005f;

		public float CurrentPosition
		{
			get
			{
				if (isHalf)
				{
					return (float)ViewCount - currentPosition;
				}
				return currentPosition;
			}
			internal set
			{
				currentPosition = value;
				int viewCount = ViewCount;
				float num = currentPosition;
				if (num >= (float)viewCount)
				{
					int viewCount2 = ViewCount;
					currentPosition = viewCount2;
					num = viewCount2;
				}
				if (isHalf)
				{
					num = (float)ViewCount - currentPosition;
				}
				currentPosition = num;
				material.SetFloat(pageID, currentPosition);
				if (children.IsNullOrEmpty())
				{
					return;
				}
				float num2 = currentPosition;
				if (isHalf)
				{
					float value2 = global::ReSekai.Decompiler.NativeImports.fmodf(num2, 1f);
					global::System.Collections.Generic.List<global::UnityEngine.GameObject> list = children;
					if (global::System.Math.Abs(value2) < 0.005f)
					{
						for (int num3 = 0; num3 < list.Count; num3++)
						{
							global::UnityEngine.GameObject gameObject = list[num3];
							float num4;
							if (num2 + 1f == float.PositiveInfinity)
							{
								num4 = 0f;
							}
							else
							{
								float num5 = num2 + 1f;
								num4 = (((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
							}
							int active;
							if (num4 + -2f >= (float)num3)
							{
								float num6;
								if (num2 + 1f == float.PositiveInfinity)
								{
									num6 = 0f;
								}
								else
								{
									float num7 = num2 + 1f;
									num6 = (((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
								}
								active = ((num6 + -3f <= (float)num3) ? 1 : 0);
							}
							else
							{
								active = 0;
							}
							gameObject.SetActive((byte)active != 0);
							list = children;
						}
						return;
					}
					for (int num8 = 0; num8 < list.Count; num8++)
					{
						global::UnityEngine.GameObject gameObject2 = list[num8];
						float num9;
						if (num2 + 1f == float.PositiveInfinity)
						{
							num9 = 0f;
						}
						else
						{
							float num10 = num2 + 1f;
							num9 = (((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
						}
						int active2;
						if (num9 + 1f > (float)num8)
						{
							float num11;
							if (num2 + 1f == float.PositiveInfinity)
							{
								num11 = 0f;
							}
							else
							{
								float num12 = num2 + 1f;
								num11 = (((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0) & 0x7FFFFFFF) << 1;
							}
							active2 = ((num11 + -2f <= (float)num8) ? 1 : 0);
						}
						else
						{
							active2 = 0;
						}
						gameObject2.SetActive((byte)active2 != 0);
						list = children;
					}
					return;
				}
				global::System.Collections.Generic.List<global::UnityEngine.GameObject> list2 = children;
				for (int num13 = 0; num13 < list2.Count; num13++)
				{
					if (!list2[num13].activeSelf)
					{
						children[num13].SetActive(value: true);
					}
					list2 = children;
				}
			}
		}

		public float CurrentPageIndex
		{
			get
			{
				return currentPageIndex;
			}
			set
			{
				SetChangeValue(value);
				CurrentPosition = currentPageIndex;
			}
		}

		public int ViewCount
		{
			get
			{
				global::UnityEngine.RectTransform rectTransform = pageParent;
				bool flag = isCanClose;
				int childCount = rectTransform.childCount;
				return flag ? (childCount + -2) : ((int)((uint)((childCount + -2 >= 0) ? (childCount + -2) : (childCount + -1)) >> 1 << 1) >> 1);
			}
		}

		private global::UnityEngine.Material material
		{
			get
			{
				if (mat == null)
				{
					mat = new global::UnityEngine.Material(shader);
					UpdateMaterial();
				}
				return mat;
			}
		}

		public global::UnityEngine.Vector2 Resolution
		{
			get
			{
				if (!((global::UnityEngine.Vector2?)resolution).HasValue)
				{
					global::UnityEngine.Vector2 value = CalcResolution();
					global::UnityEngine.Vector2? vector = null;
					resolution = value;
				}
				return resolution.Value;
			}
		}

		private void SetCurrentPageIndex(float value)
		{
			SetChangeValue(value);
			CurrentPosition = currentPageIndex;
		}

		public void AddCurrentPageIndex(float addValue)
		{
			if (addValue != 0f)
			{
				SetChangeValue(currentPageIndex + addValue);
				CurrentPosition = currentPageIndex;
			}
		}

		public void SetPageAnim(float value)
		{
			startPosition = ((!isHalf) ? currentPosition : ((float)ViewCount - currentPosition));
			SetChangeValue(value);
			currentTime = 0f;
		}

		internal void SetChangeValue(float value)
		{
			if (!currentPageIndex.Equals(value))
			{
				float num = (((float)ViewCount <= value) ? ((float)ViewCount) : ((!(value <= 0f)) ? value : 0f));
				global::System.Action onPageChanged = OnPageChanged;
				currentPageIndex = num;
				onPageChanged?.Invoke();
			}
		}

		private global::UnityEngine.Vector2 CalcResolution()
		{
			global::UnityEngine.UI.CanvasScaler component = GetComponent<global::UnityEngine.UI.CanvasScaler>();
			float y;
			float x;
			if (component != null)
			{
				if (component.uiScaleMode == global::UnityEngine.UI.CanvasScaler.ScaleMode.ConstantPixelSize)
				{
					global::UnityEngine.Rect rect = GetComponent<global::UnityEngine.RectTransform>().rect;
					float width = rect.width;
					y = rect.height;
					x = width;
				}
				else if (!GetComponent<global::UnityEngine.Canvas>().isRootCanvas)
				{
					global::UnityEngine.Rect rect = GetComponent<global::UnityEngine.RectTransform>().rect;
					float width2 = rect.width;
					y = rect.height;
					x = width2;
				}
				else
				{
					x = component.referenceResolution.x;
					y = component.referenceResolution.y;
				}
			}
			else
			{
				global::UnityEngine.Rect rect = GetComponent<global::UnityEngine.RectTransform>().rect;
				float width3 = rect.width;
				y = rect.height;
				x = width3;
			}
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		private void Awake()
		{
			pageID = global::UnityEngine.Shader.PropertyToID("_Page");
			global::UnityEngine.UI.Graphic[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.UI.Graphic>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].material = material;
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void Update()
		{
			UpdateMaterial();
			float num = currentTime;
			if (!(num < 0f))
			{
				float unscaledDeltaTime = global::UnityEngine.Time.unscaledDeltaTime;
				float turnTime = TurnTime;
				currentTime = num + unscaledDeltaTime;
				float num2;
				if (!(num + unscaledDeltaTime >= turnTime))
				{
					num2 = (num + unscaledDeltaTime) / turnTime;
				}
				else
				{
					currentTime = -1f;
					num2 = 1f;
				}
				float num3 = currentPageIndex;
				float num4 = startPosition;
				float num10;
				if (!(num2 < 0f))
				{
					float num5 = num2;
					float num6 = 1f;
					float num7 = num5;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
				}
				else
				{
					num10 = 0f;
				}
				float num16;
				if (!(num2 < 0f))
				{
					float num11 = num2;
					float num12 = 1f;
					float num13 = num11;
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					num16 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
				}
				else
				{
					num16 = 0f;
				}
				float num17 = num10 * (num16 * 3f);
				float num23;
				if (!(num2 < 0f))
				{
					float num18 = num2;
					float num19 = 1f;
					float num20 = num18;
					uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
					uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
					num23 = ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 < num19)) ? num19 : num20))))));
				}
				else
				{
					num23 = 0f;
				}
				float num29;
				if (!(num2 < 0f))
				{
					float num24 = num2;
					float num25 = 1f;
					float num26 = num24;
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
					uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					num29 = ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 < num25)) ? num25 : num26))))));
				}
				else
				{
					num29 = 0f;
				}
				float num35;
				if (!(num2 < 0f))
				{
					float num30 = num2;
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
				float num41;
				if (!(num2 < 0f))
				{
					float num36 = num2;
					float num37 = 1f;
					float num38 = num36;
					uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
					uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
					num41 = ((num38 == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | num40)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : ((!(num38 < num37)) ? num37 : num38))))));
				}
				else
				{
					num41 = 0f;
				}
				float num42 = num3 * (num17 - num23 * (num29 * (num35 + num41)));
				float num48;
				if (!(num2 < 0f))
				{
					float num43 = num2;
					float num44 = 1f;
					float num45 = num43;
					uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
					uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
					num48 = ((num45 == num44) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | num47)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : ((!(num45 < num44)) ? num44 : num45))))));
				}
				else
				{
					num48 = 0f;
				}
				float num54;
				if (!(num2 < 0f))
				{
					float num49 = num2;
					float num50 = 1f;
					float num51 = num49;
					uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
					uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
					num54 = ((num51 == num50) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | num53)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : ((!(num51 < num50)) ? num50 : num51))))));
				}
				else
				{
					num54 = 0f;
				}
				float num55 = num48 * (num54 * 3f);
				float num61;
				if (!(num2 < 0f))
				{
					float num56 = num2;
					float num57 = 1f;
					float num58 = num56;
					uint num59 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
					uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num57);
					num61 = ((num58 == num57) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | num60)) : (((num59 & 0x7FFFFFFF) > 2139095040 && (num59 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : ((!(num58 < num57)) ? num57 : num58))))));
				}
				else
				{
					num61 = 0f;
				}
				float num67;
				if (!(num2 < 0f))
				{
					float num62 = num2;
					float num63 = 1f;
					float num64 = num62;
					uint num65 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
					uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num63);
					num67 = ((num64 == num63) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | num66)) : (((num65 & 0x7FFFFFFF) > 2139095040 && (num65 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : ((!(num64 < num63)) ? num63 : num64))))));
				}
				else
				{
					num67 = 0f;
				}
				float num73;
				if (!(num2 < 0f))
				{
					float num68 = num2;
					float num69 = 1f;
					float num70 = num68;
					uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
					uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
					num73 = ((num70 == num69) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | num72)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : ((!(num70 < num69)) ? num69 : num70))))));
				}
				else
				{
					num73 = 0f;
				}
				float num79;
				if (!(num2 < 0f))
				{
					float num74 = num2;
					float num75 = 1f;
					float num76 = num74;
					uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num76);
					uint num78 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
					num79 = ((num76 == num75) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | num78)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : ((!(num76 < num75)) ? num75 : num76))))));
				}
				else
				{
					num79 = 0f;
				}
				CurrentPosition = num42 + num4 * (1f - (num55 - num61 * (num67 * (num73 + num79))));
			}
		}

		public void Setup(global::System.Collections.Generic.List<global::UnityEngine.Texture> textures, bool isHalf, bool isCanClose, global::UnityEngine.Vector2 baseSize)
		{
			float turnTime = TurnTime;
			startPosition = 0f;
			currentPosition = 0f;
			currentPageIndex = 0f;
			this.isCanClose = isCanClose;
			currentTime = turnTime;
			this.isHalf = isHalf;
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> list = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
			
			if (textures.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(num.ToString());
					gameObject.transform.parent = pageParent;
					gameObject.transform.localScale = global::UnityEngine.Vector3.one;
					UITessellator uITessellator = gameObject.AddComponent<UITessellator>();
					global::UnityEngine.UI.RawImage rawImage = gameObject.AddComponent<global::UnityEngine.UI.RawImage>();
					rawImage.texture = textures[num];
					rawImage.raycastTarget = false;
					rawImage.SetNativeSize();
					list.Add(gameObject);
					int count = textures.Count;
					if (num + 1 >= count)
					{
						break;
					}
					num++;
				}
			}
			global::UnityEngine.RectTransform component = GetComponent<global::UnityEngine.RectTransform>();
			global::UnityEngine.Texture texture = textures.FirstOrDefault();
			int width = texture.width;
			int height = texture.height;
			float currentAspect = global::Sekai.Core.SekaiCameraAspect.CurrentAspect;
			float num4;
			if (isHalf)
			{
				float num2 = ((!(currentAspect < (float)width / (float)height)) ? (baseSize.y / (float)height) : (baseSize.x / (float)width));
				float num3 = scaleOffset;
				component.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = (float)width * 0.5f * (num2 - num3)
				};
				num4 = num2 - num3;
			}
			else
			{
				num4 = ((!(currentAspect < ((float)width + (float)width) / (float)height)) ? (baseSize.y / (float)height) : (baseSize.x / ((float)width + (float)width))) - scaleOffset;
			}
			component.sizeDelta = new global::UnityEngine.Vector2
			{
				x = (float)width + (float)width,
				y = height
			};
			component.localScale = new global::UnityEngine.Vector3
			{
				x = num4,
				y = num4,
				z = 1f
			};
			global::UnityEngine.Vector2 value = CalcResolution();
			global::UnityEngine.Vector2? vector = null;
			vector = value;
			global::UnityEngine.RectTransform rectTransform = pageParent;
			resolution = vector;
			layoutGroup = rectTransform.GetComponent<global::UnityEngine.UI.HorizontalLayoutGroup>();
			layoutGroup.enabled = true;
			layoutGroup.CalculateLayoutInputHorizontal();
			layoutGroup.SetLayoutHorizontal();
			layoutGroup.CalculateLayoutInputVertical();
			layoutGroup.SetLayoutVertical();
			layoutGroup.enabled = false;
			children = list;
			UpdateMaterial();
			global::UnityEngine.UI.Graphic[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.UI.Graphic>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num5 = 0L;
			int num6 = 0;
			while (true)
			{
				componentsInChildren[(nint)num5].material = material;
				if (num6 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num5 = (uint)(num6 + 1);
				num6++;
			}
		}

		private void UpdateMaterial()
		{
			if (mat == null)
			{
				mat = new global::UnityEngine.Material(shader);
			}
			global::UnityEngine.Vector2 vector = Resolution;
			global::UnityEngine.Vector2 vector2 = Resolution;
			
		}

		private global::UnityEngine.Matrix4x4 CalcCanvas2LocalMatrix()
		{
			global::UnityEngine.Canvas[] componentsInParent = GetComponentsInParent<global::UnityEngine.Canvas>();
			global::UnityEngine.Matrix4x4 worldToLocalMatrix = transform.worldToLocalMatrix;
			int num = componentsInParent.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return worldToLocalMatrix * componentsInParent[num + -1].transform.worldToLocalMatrix.inverse;
		}

		public void Release()
		{
			if (children.IsNullOrEmpty())
			{
				return;
			}
			foreach (global::UnityEngine.GameObject child in children)
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> list = children;
			int count = list.Count;
			list.Clear();
		}
	}
}
