using System;
using ReSekai.Decompiler;
using Sekai.Core.Live;
using UnityEngine;

namespace Sekai
{
	public class ComboView : global::UnityEngine.MonoBehaviour
	{
		private const float AP_EFFECT_SPEED = 4.1887903f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform numberRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform effectNumberRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform allPerfectEffectRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] numberSprites;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] allPerfectNumberSprites;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] allPerfectEffectSprites;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer comboSpriteRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer apEffectComboRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite comboTextSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite allPerfectComboTextSprite;

		private global::UnityEngine.SpriteRenderer[] numberSpriteRenderers;

		private global::UnityEngine.SpriteRenderer[] effectNumberSpriteRenderers;

		private global::UnityEngine.SpriteRenderer[] allPerfectEffectRenderers;

		private float time;

		private int currentCombo;

		private bool isAllPerfect;

		private bool useAllPerfectEffect;

		public global::UnityEngine.SpriteRenderer[] NumberSpriteRenderers
		{
			get
			{
				global::UnityEngine.SpriteRenderer[] array = numberSpriteRenderers;
				if (array == null)
				{
					numberSpriteRenderers = numberRoot.GetComponentsInChildren<global::UnityEngine.SpriteRenderer>(includeInactive: true);
					array = numberSpriteRenderers;
				}
				return array;
			}
		}

		public global::UnityEngine.SpriteRenderer[] EffectNumberSpriteRenderers
		{
			get
			{
				global::UnityEngine.SpriteRenderer[] array = effectNumberSpriteRenderers;
				if (array == null)
				{
					effectNumberSpriteRenderers = effectNumberRoot.GetComponentsInChildren<global::UnityEngine.SpriteRenderer>(includeInactive: true);
					array = effectNumberSpriteRenderers;
				}
				return array;
			}
		}

		public void Setup(bool useAllPerfectEffect)
		{
			global::UnityEngine.Transform transform = numberRoot;
			this.useAllPerfectEffect = useAllPerfectEffect;
			numberSpriteRenderers = transform.GetComponentsInChildren<global::UnityEngine.SpriteRenderer>(includeInactive: true);
			effectNumberSpriteRenderers = effectNumberRoot.GetComponentsInChildren<global::UnityEngine.SpriteRenderer>(includeInactive: true);
			allPerfectEffectRenderers = allPerfectEffectRoot.GetComponentsInChildren<global::UnityEngine.SpriteRenderer>(includeInactive: true);
			Clear();
		}

		public void Clear()
		{
			transform.localScale = global::UnityEngine.Vector3.zero;
			numberRoot.localScale = global::UnityEngine.Vector3.zero;
			effectNumberRoot.localScale = global::UnityEngine.Vector3.zero;
			allPerfectEffectRoot.localScale = global::UnityEngine.Vector3.zero;
			currentCombo = 0;
		}

		public void Excute(global::Sekai.Core.Live.LiveScore score)
		{
			Excute(isApScore: ((global::Sekai.Core.Live.LiveScore)score).IsAllPerfect, combo: score.combo);
		}

		public void Excute(int combo, bool isApScore)
		{
			if (currentCombo == combo)
			{
				return;
			}
			time = 0f;
			currentCombo = combo;
			global::UnityEngine.Transform transform = base.transform;
			float x;
			float y;
			float z;
			if (combo > 0)
			{
				x = global::UnityEngine.Vector3.one.x;
				y = global::UnityEngine.Vector3.one.y;
				z = global::UnityEngine.Vector3.one.z;
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			bool flag = useAllPerfectEffect;
			global::UnityEngine.Sprite[] array = numberSprites;
			global::UnityEngine.Sprite sprite = comboTextSprite;
			isAllPerfect = isApScore && flag;
			if (isApScore && flag)
			{
				array = allPerfectNumberSprites;
				sprite = allPerfectComboTextSprite;
			}
			allPerfectEffectRoot.gameObject.SetActive(isAllPerfect);
			apEffectComboRenderer.gameObject.SetActive(isAllPerfect);
			comboSpriteRenderer.sprite = sprite;
			int num4;
			if (combo >= 1)
			{
				float num = global::ReSekai.Decompiler.NativeImports.log10f(combo);
				int num2;
				if (num == float.PositiveInfinity)
				{
					num2 = -2147483647;
				}
				else
				{
					float num3 = num;
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) + 1;
				}
				num4 = num2;
			}
			else
			{
				num4 = 1;
			}
			int num5 = NumberSpriteRenderers.Length;
			int num6 = 0;
			long num7 = 0L;
			int num8 = combo;
			while (true)
			{
				if (num6 >= num5)
				{
					return;
				}
				float x2;
				float y2;
				float z2;
				if (num4 > num6)
				{
					x2 = global::UnityEngine.Vector3.one.x;
					y2 = global::UnityEngine.Vector3.one.y;
					z2 = global::UnityEngine.Vector3.one.z;
				}
				else
				{
					x2 = global::UnityEngine.Vector3.zero.x;
					y2 = global::UnityEngine.Vector3.zero.y;
					z2 = global::UnityEngine.Vector3.zero.z;
				}
				int num9 = num8 - ((int)(((long)((ulong)(num8 * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(num8 * 1717986919L) >> 63)) * 10;
				float x3 = global::UnityEngine.Vector3.right.x;
				float y3 = global::UnityEngine.Vector3.right.y;
				float z3 = global::UnityEngine.Vector3.right.z;
				NumberSpriteRenderers[(nint)num7].transform.localScale = new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z2
				};
				NumberSpriteRenderers[(nint)num7].transform.localPosition = new global::UnityEngine.Vector3
				{
					x = ((float)(num4 + -1) * 0.475f + (float)num6 * -0.95f) * x3,
					y = ((float)(num4 + -1) * 0.475f + (float)num6 * -0.95f) * y3,
					z = ((float)(num4 + -1) * 0.475f + (float)num6 * -0.95f) * z3
				};
				global::UnityEngine.SpriteRenderer[] array2 = NumberSpriteRenderers;
				if ((uint)num6 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num9 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.SpriteRenderer spriteRenderer = array2[(nint)num7];
				if (spriteRenderer is null)
				{
					throw new global::System.NullReferenceException();
				}
				spriteRenderer.sprite = array[num9];
				if (num6 < effectNumberSpriteRenderers.Length)
				{
					EffectNumberSpriteRenderers[(nint)num7].transform.localScale = new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z2
					};
					EffectNumberSpriteRenderers[(nint)num7].transform.localPosition = new global::UnityEngine.Vector3
					{
						x = ((float)(num4 + -1) * 0.475f + (float)num6 * -0.95f) * x3,
						y = ((float)(num4 + -1) * 0.475f + (float)num6 * -0.95f) * y3,
						z = ((float)(num4 + -1) * 0.475f + (float)num6 * -0.95f) * z3
					};
					global::UnityEngine.SpriteRenderer[] array3 = EffectNumberSpriteRenderers;
					if ((uint)num6 >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num9 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.SpriteRenderer spriteRenderer2 = array3[(nint)num7];
					if (spriteRenderer2 is null)
					{
						throw new global::System.NullReferenceException();
					}
					spriteRenderer2.sprite = array[num9];
				}
				global::UnityEngine.SpriteRenderer[] array4 = allPerfectEffectRenderers;
				if (num6 < array4.Length)
				{
					int num10 = num8 - ((int)(((long)((ulong)(num8 * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(num8 * 1717986919L) >> 63)) * 10;
					array4[(nint)num7].transform.localScale = new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z2
					};
					allPerfectEffectRenderers[(nint)num7].transform.localPosition = new global::UnityEngine.Vector3
					{
						x = ((float)(num4 + -1) * 0.475f + (float)num6 * -0.95f) * x3,
						y = ((float)(num4 + -1) * 0.475f + (float)num6 * -0.95f) * y3,
						z = ((float)(num4 + -1) * 0.475f + (float)num6 * -0.95f) * z3
					};
					global::UnityEngine.SpriteRenderer[] array5 = allPerfectEffectRenderers;
					if ((uint)num6 >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Sprite[] array6 = allPerfectEffectSprites;
					if ((uint)num10 >= (uint)array6.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.SpriteRenderer spriteRenderer3 = array5[(nint)num7];
					if (spriteRenderer3 is null)
					{
						break;
					}
					spriteRenderer3.sprite = array6[num10];
				}
				int num11 = (int)(((long)((ulong)(num8 * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(num8 * 1717986919L) >> 63);
				num5 = NumberSpriteRenderers.Length;
				num7 = (uint)(num6 + 1);
				num6++;
				num8 = num11;
			}
			throw new global::System.NullReferenceException();
		}

		private void Update()
		{
			float num = time;
			global::UnityEngine.Transform transform = numberRoot;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			global::UnityEngine.Vector3 localScale = default;
			float num7;
			if (!(num / 0.1f < 0f))
			{
				float num2 = num / 0.1f;
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))))) * 0.39999998f + 0.6f;
			}
			else
			{
				num7 = 0.6f;
			}
			localScale.x = num7 * x;
			float num13;
			if (!(num / 0.1f < 0f))
			{
				float num8 = num / 0.1f;
				float num9 = 1f;
				float num10 = num8;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10)))))) * 0.39999998f + 0.6f;
			}
			else
			{
				num13 = 0.6f;
			}
			localScale.y = num13 * y;
			float num19;
			if (!(num / 0.1f < 0f))
			{
				float num14 = num / 0.1f;
				float num15 = 1f;
				float num16 = num14;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16)))))) * 0.39999998f + 0.6f;
			}
			else
			{
				num19 = 0.6f;
			}
			localScale.z = num19 * z;
			transform.localScale = localScale;
			float num20 = time;
			global::UnityEngine.Transform transform2 = effectNumberRoot;
			float y2 = global::UnityEngine.Vector3.one.y;
			float z2 = global::UnityEngine.Vector3.one.z;
			float x2 = global::UnityEngine.Vector3.one.x;
			global::UnityEngine.Vector3 localScale2 = default;
			float num21;
			if (num20 < 0.1f)
			{
				num21 = 0f;
			}
			else
			{
				float num27;
				if (!((num20 + -0.1f) / 0.1f < 0f))
				{
					float num22 = (num20 + -0.1f) / 0.1f;
					float num23 = 1f;
					float num24 = num22;
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					num27 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 < num23)) ? num23 : num24))))));
				}
				else
				{
					num27 = 0f;
				}
				num21 = num27 * 0.4f + 1f;
			}
			localScale2.x = num21 * x2;
			float num28;
			if (num20 < 0.1f)
			{
				num28 = 0f;
			}
			else
			{
				float num34;
				if (!((num20 + -0.1f) / 0.1f < 0f))
				{
					float num29 = (num20 + -0.1f) / 0.1f;
					float num30 = 1f;
					float num31 = num29;
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					num34 = ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 < num30)) ? num30 : num31))))));
				}
				else
				{
					num34 = 0f;
				}
				num28 = num34 * 0.4f + 1f;
			}
			localScale2.y = num28 * y2;
			float num35;
			if (num20 < 0.1f)
			{
				num35 = 0f;
			}
			else
			{
				float num41;
				if (!((num20 + -0.1f) / 0.1f < 0f))
				{
					float num36 = (num20 + -0.1f) / 0.1f;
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
				num35 = num41 * 0.4f + 1f;
			}
			localScale2.z = num35 * z2;
			transform2.localScale = localScale2;
			float num42 = time;
			global::UnityEngine.SpriteRenderer[] array = EffectNumberSpriteRenderers;
			if (array.Length >= 1)
			{
				long num43 = 0L;
				int num44 = 0;
				while (true)
				{
					global::UnityEngine.SpriteRenderer spriteRenderer = array[(nint)num43];
					global::UnityEngine.Color color = new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f
					};
					float a;
					if (num42 < 0.1f)
					{
						a = 0f;
					}
					else
					{
						float num50;
						if (!((num20 + -0.1f) / 0.1f < 0f))
						{
							float num45 = (num20 + -0.1f) / 0.1f;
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
						a = (1f - num50) * 0.5f;
					}
					color.a = a;
					spriteRenderer.color = color;
					if (num44 + 1 >= array.Length)
					{
						break;
					}
					num43 = (uint)(num44 + 1);
					num44++;
				}
			}
			if (isAllPerfect)
			{
				global::UnityEngine.Transform transform3 = allPerfectEffectRoot;
				float y3 = global::UnityEngine.Vector3.one.y;
				float z3 = global::UnityEngine.Vector3.one.z;
				float x3 = global::UnityEngine.Vector3.one.x;
				global::UnityEngine.Vector3 localScale3 = default;
				float num56;
				if (!(num / 0.1f < 0f))
				{
					float num51 = num / 0.1f;
					float num52 = 1f;
					float num53 = num51;
					uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
					uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
					num56 = ((num53 == num52) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | num55)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : ((!(num53 < num52)) ? num52 : num53)))))) * 0.39999998f + 0.6f;
				}
				else
				{
					num56 = 0.6f;
				}
				localScale3.x = num56 * x3;
				float num62;
				if (!(num / 0.1f < 0f))
				{
					float num57 = num / 0.1f;
					float num58 = 1f;
					float num59 = num57;
					uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
					uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
					num62 = ((num59 == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | num61)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : ((!(num59 < num58)) ? num58 : num59)))))) * 0.39999998f + 0.6f;
				}
				else
				{
					num62 = 0.6f;
				}
				localScale3.y = num62 * y3;
				float num68;
				if (!(num / 0.1f < 0f))
				{
					float num63 = num / 0.1f;
					float num64 = 1f;
					float num65 = num63;
					uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
					uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
					num68 = ((num65 == num64) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | num67)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : ((!(num65 < num64)) ? num64 : num65)))))) * 0.39999998f + 0.6f;
				}
				else
				{
					num68 = 0.6f;
				}
				localScale3.z = num68 * z3;
				transform3.localScale = localScale3;
				float num69 = global::UnityEngine.Time.time;
				global::UnityEngine.SpriteRenderer[] array2 = allPerfectEffectRenderers;
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				float num70 = global::ReSekai.Decompiler.NativeImports.sinf(num69 * 4.1887903f);
				if (array2.Length >= 1)
				{
					long num71 = 0L;
					int num72 = 0;
					while (true)
					{
						array2[(nint)num71].color = new global::UnityEngine.Color
						{
							r = 1f,
							g = 1f,
							b = 1f,
							a = (num70 + 1f) * 0.5f
						};
						if (num72 + 1 >= array2.Length)
						{
							break;
						}
						num71 = (uint)(num72 + 1);
						num72++;
					}
					apEffectComboRenderer.color = new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = (num70 + 1f) * 0.5f
					};
				}
				else
				{
					apEffectComboRenderer.color = new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = (num70 + 1f) * 0.5f
					};
				}
			}
			time += global::UnityEngine.Time.deltaTime;
		}
	}
}
