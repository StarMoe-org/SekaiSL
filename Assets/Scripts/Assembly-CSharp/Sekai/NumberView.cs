using System;
using CP;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class NumberView : global::UnityEngine.MonoBehaviour
	{
		public enum Align
		{
			Right,
			Left
		}

		private struct SpriteStatus
		{
			public static readonly int IconSpriteId = 999;

			public int id;

			public bool isSurplus;

			public bool isColorDirty;
		}

		[global::UnityEngine.SerializeField]
		private Align align;

		[global::UnityEngine.SerializeField]
		private float numberSpacing;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("color")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color defaultColor;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color surplusColor;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("plusiconSprite")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("iconSprite")]
		private global::UnityEngine.Sprite plusIconSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite minusiconSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] numberSprites;

		private global::UnityEngine.SpriteRenderer[] numberSpriteRenderers;

		private int maxDigitCount;

		private int[] digitValues;

		private SpriteStatus[] spriteStatus;

		private float alpha;

		private bool hasIcon;

		public void Setup(string color, string surplusColor = "#ffffff00")
		{
			Setup(ColorUtility.Create(color), ColorUtility.Create(surplusColor));
		}

		public void Setup(global::UnityEngine.Color defaultColor, global::UnityEngine.Color surplusColor)
		{
			this.defaultColor = defaultColor;
			this.surplusColor = surplusColor;
			alpha = 1f;
			hasIcon = plusIconSprite != null || minusiconSprite != null;
			numberSpriteRenderers = base.transform.GetComponentsInChildren<global::UnityEngine.SpriteRenderer>();
			spriteStatus = new SpriteStatus[numberSpriteRenderers.Length];
			global::UnityEngine.SpriteRenderer[] array = numberSpriteRenderers;
			int num = 0;
			long num2 = 0L;
			int num3 = 0;
			int num4;
			while (true)
			{
				num4 = array.Length;
				if (num >= num4)
				{
					break;
				}
				Align align = this.align;
				global::UnityEngine.SpriteRenderer spriteRenderer = array[(nint)num2];
				float num5 = numberSpacing;
				global::UnityEngine.Transform transform = spriteRenderer.transform;
				float y = global::UnityEngine.Vector3.right.y;
				float z = global::UnityEngine.Vector3.right.z;
				float x = global::UnityEngine.Vector3.right.x;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = num5 * (float)((align != Align.Right) ? num : num3) * x,
					y = num5 * (float)((align != Align.Right) ? num : num3) * y,
					z = num5 * (float)((align != Align.Right) ? num : num3) * z
				};
				global::UnityEngine.SpriteRenderer[] array2 = numberSpriteRenderers;
				if ((uint)num >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Sprite[] array3 = numberSprites;
				if (array3.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.SpriteRenderer spriteRenderer2 = array2[(nint)num2];
				if (spriteRenderer2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				spriteRenderer2.sprite = array3[0];
				SpriteStatus[] array4 = spriteStatus;
				array4[(nint)num2].id = 0;
				array4[(nint)num2].isSurplus = true;
				array4[(nint)num2].isColorDirty = true;
				array = numberSpriteRenderers;
				num2 = (uint)(num + 1);
				num++;
				num3 += -1;
			}
			maxDigitCount = num4 - (hasIcon ? 1 : 0);
			digitValues = new int[num4];
			UpdateColor();
		}

		public void UpdateNumber(int number)
		{
			int num = CalculateDigit(number);
			if (hasIcon)
			{
				Align align = this.align;
				global::UnityEngine.SpriteRenderer spriteRenderer;
				global::UnityEngine.Sprite sprite;
				SpriteStatus[] array;
				if (number >= 1)
				{
					spriteRenderer = numberSpriteRenderers[(align == Align.Right) ? num : 0];
					sprite = plusIconSprite;
				}
				else
				{
					spriteRenderer = numberSpriteRenderers[(align == Align.Right) ? num : 0];
					if ((uint)number >> 31 << 31 == 0)
					{
						spriteRenderer.sprite = null;
						array = spriteStatus;
						array[(align == Align.Right) ? num : 0].id = 0;
						goto IL_0233;
					}
					sprite = minusiconSprite;
				}
				spriteRenderer.sprite = sprite;
				array = spriteStatus;
				if (number == 0)
				{
					array[(align == Align.Right) ? num : 0].id = 0;
				}
				else
				{
					int iconSpriteId = SpriteStatus.IconSpriteId;
					array[(align == Align.Right) ? num : 0].id = iconSpriteId;
					array = spriteStatus;
				}
				IL_0233:
				if (array[(align == Align.Right) ? num : 0].isSurplus)
				{
					array[(align == Align.Right) ? num : 0].isSurplus = false;
					array[(align == Align.Right) ? num : 0].isColorDirty = true;
				}
			}
			Align align2 = this.align;
			long num2;
			if (align2 == Align.Left)
			{
				bool flag = hasIcon;
				num2 = (uint)(((number != 0 && flag) ? 1 : 0) & 1);
			}
			else
			{
				num2 = 0L;
			}
			global::UnityEngine.SpriteRenderer[] array8;
			int num22;
			long num23;
			int num24;
			if (num >= 1)
			{
				int[] array2 = digitValues;
				int num3 = ((align2 != Align.Right) ? (num + -1) : 0);
				long num4 = ((align2 != Align.Right) ? ((uint)(num + -1)) : 0L);
				int num5 = num + -2;
				int num6 = 0;
				int num7 = num5;
				long num8 = 0L;
				long num9 = num4;
				int num10 = num3;
				while (true)
				{
					if ((uint)num10 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.SpriteRenderer[] array3 = numberSpriteRenderers;
					if (array3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num11 = array2[(nint)num9];
					if ((uint)num11 >> 31 << 31 == 0)
					{
						int num12 = array3.Length;
						if (num2 + num8 < num12)
						{
							global::UnityEngine.Sprite[] array4 = numberSprites;
							int num13 = array4.Length;
							if (num11 < num13)
							{
								SpriteStatus[] array5 = spriteStatus;
								int num14 = array5.Length;
								if (num2 + num8 < num14)
								{
									if ((uint)(num2 + num8) >= (uint)num14)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if (array5[(nint)((num2 & 0x1FFFFFFFFFFFFFFFL) + num8)].id != num11)
									{
										if ((uint)(num2 + num8) >= (uint)num12)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										if ((uint)num11 >= (uint)num13)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										global::UnityEngine.SpriteRenderer spriteRenderer2 = array3[(nint)((num2 & 0x1FFFFFFFFFFFFFFFL) + num8)];
										if (spriteRenderer2 is null)
										{
											throw new global::System.NullReferenceException();
										}
										spriteRenderer2.sprite = array4[num11];
										SpriteStatus[] array6 = spriteStatus;
										if ((uint)(num2 + num8) >= (uint)array6.Length)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										array6[(nint)((num2 & 0x1FFFFFFFFFFFFFFFL) + num8)].id = num11;
									}
								}
							}
						}
					}
					SpriteStatus[] array7 = spriteStatus;
					int num15 = array7.Length;
					if (num2 + num8 < num15)
					{
						if ((uint)(num2 + num8) >= (uint)num15)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (array7[(nint)((num2 & 0x1FFFFFFFFFFFFFFFL) + num8)].isSurplus)
						{
							array7[(nint)((num2 & 0x1FFFFFFFFFFFFFFFL) + num8)].isSurplus = false;
							array7[(nint)((num2 & 0x1FFFFFFFFFFFFFFFL) + num8)].isColorDirty = true;
						}
					}
					if ((long)((ulong)(uint)num << 3) + -8L == num8 * 8L)
					{
						break;
					}
					Align align3 = this.align;
					array2 = digitValues;
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num16 = ((align3 == Align.Right) ? (num6 + 1) : num7);
					ulong num17 = ((align3 == Align.Right) ? ((uint)(num6 + 1)) : ((uint)num7));
					long num18 = num8 + 1L;
					int num19 = num7 + -1;
					num6++;
					num7 = num19;
					num8 = num18;
					num9 = (long)num17;
					num10 = num16;
				}
				array8 = numberSpriteRenderers;
				bool flag2 = hasIcon;
				int num20 = num + (((number != 0 && flag2) ? 1 : 0) & 1);
				ulong num21 = (uint)(num + (((number != 0 && flag2) ? 1 : 0) & 1));
				num22 = num + (((number != 0 && flag2) ? 1 : 0) & 1) + -4;
				num23 = (long)num21;
				num24 = num20;
			}
			else
			{
				array8 = numberSpriteRenderers;
				bool flag2 = hasIcon;
				int num25 = num + (((number != 0 && flag2) ? 1 : 0) & 1);
				ulong num26 = (uint)(num + (((number != 0 && flag2) ? 1 : 0) & 1));
				num22 = num + (((number != 0 && flag2) ? 1 : 0) & 1) + -4;
				num23 = (long)num26;
				num24 = num25;
			}
			while (true)
			{
				int num27 = array8.Length;
				if (num24 >= num27)
				{
					break;
				}
				SpriteStatus[] array9 = spriteStatus;
				int num28 = array9.Length;
				if (num24 < num28 && array9[(nint)num23].id != 0)
				{
					if ((uint)num24 >= (uint)num27)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Sprite[] array10 = numberSprites;
					if (array10.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.SpriteRenderer spriteRenderer3 = array8[(nint)num23];
					if (spriteRenderer3 is null)
					{
						throw new global::System.NullReferenceException();
					}
					spriteRenderer3.sprite = array10[0];
					array9 = spriteStatus;
					num28 = array9.Length;
					array9[(nint)num23].id = 0;
				}
				if (num24 < num28)
				{
					if ((uint)num24 >= (uint)num28)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (!array9[(nint)(num22 + 4L)].isSurplus)
					{
						array9[(nint)(num22 + 4L)].isSurplus = true;
						array9[(nint)(num22 + 4L)].isColorDirty = true;
					}
				}
				array8 = numberSpriteRenderers;
				num23 = (uint)(num24 + 1);
				num24++;
				num22++;
			}
			UpdateColor();
		}

		public void UpdateAlpha(float alpha)
		{
			float num = ((!(alpha < 0f)) ? ((alpha > 1f) ? 1f : alpha) : 0f);
			if (this.alpha == num)
			{
				return;
			}
			SpriteStatus[] array = spriteStatus;
			this.alpha = num;
			int num2 = array.Length;
			if ((long)((ulong)(uint)num2 << 32) >= 1L)
			{
				long num3 = 0L;
				while (true)
				{
					array[(nint)num3].isColorDirty = true;
					if (num3 + 1L >= num2)
					{
						break;
					}
					num3++;
				}
				UpdateColor();
			}
			else
			{
				UpdateColor();
			}
		}

		private void UpdateColor()
		{
			global::UnityEngine.SpriteRenderer[] array = numberSpriteRenderers;
			for (long num = 0L; num < array.Length; num++)
			{
				SpriteStatus[] array2 = spriteStatus;
				if (array2[(nint)num].isColorDirty)
				{
					bool isSurplus = array2[(nint)num].isSurplus;
					global::UnityEngine.SpriteRenderer spriteRenderer = array[(nint)num];
					float a = defaultColor.a;
					float a2 = surplusColor.a;
					float num2 = alpha;
					float b = defaultColor.b;
					float b2 = surplusColor.b;
					float g = defaultColor.g;
					float g2 = surplusColor.g;
					float r = defaultColor.r;
					float r2 = surplusColor.r;
					spriteRenderer.color = new global::UnityEngine.Color
					{
						r = (isSurplus ? r2 : r),
						g = (isSurplus ? g2 : g),
						b = (isSurplus ? b2 : b),
						a = (isSurplus ? a2 : a) * num2
					};
					spriteStatus[(nint)num].isColorDirty = false;
					array = numberSpriteRenderers;
				}
			}
		}

		private int CalculateDigit(int number)
		{
			int num7;
			if (number != 0)
			{
				int num = 1;
				int num2 = -1;
				while (((number < 0) ? (-number) : number) >= num * 10)
				{
					num *= 10;
					num2++;
				}
				int num5;
				int num6;
				if (num2 + 2 <= maxDigitCount)
				{
					int num3 = num2 + 2;
					int num4 = ((number < 0) ? (-number) : number);
					num5 = num * 10;
					num6 = num4;
					num7 = num3;
				}
				else
				{
					global::CP.LogUtility.LogError("Not enough digits. Need to Add some SpriteRenderer.");
					int num8 = maxDigitCount;
					int num9 = num2 + 2;
					int num10 = ((number < 0) ? (-number) : number);
					int num11 = num * 10;
					int num12 = num10;
					int num13 = num9;
					int num14;
					while (true)
					{
						num14 = (int)(((long)((ulong)(num11 * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(num11 * 1717986919L) >> 63);
						if (num13 + -1 <= num8)
						{
							break;
						}
						int num15 = num13 + -1;
						int num16 = num12;
						int num17 = num12;
						int num18 = num14;
						int num19 = num17;
						int num20 = num16 - num18 switch
						{
							0 => 0, 
							-1 => -num19, 
							_ => num19 / num18, 
						} * num14;
						num11 = num14;
						num12 = num20;
						num13 = num15;
					}
					int num21 = ((num8 >= num2 + 1) ? (num2 + 1) : num8);
					int num22 = num12;
					int num23 = num12;
					int num24 = num14;
					int num25 = num23;
					int num26 = num22 - num24 switch
					{
						0 => 0, 
						-1 => -num25, 
						_ => num25 / num24, 
					} * num14;
					num5 = num14;
					num6 = num26;
					num7 = num21;
				}
				if (num7 + -1 >= 0)
				{
					int[] array = digitValues;
					int num27 = array.Length;
					int num28 = num7 + -1;
					long num29 = (uint)(num7 + -1);
					while (true)
					{
						int num30 = (int)(((long)((ulong)(num5 * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(num5 * 1717986919L) >> 63);
						if ((uint)num28 >= (uint)num27)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						nint num31 = (nint)num29;
						int num32 = num6;
						int num33 = num30;
						int num34 = num32;
						array[num31] = num33 switch
						{
							0 => 0, 
							-1 => -num34, 
							_ => num34 / num33, 
						};
						if (num28 + -1 < 0)
						{
							break;
						}
						int num35 = num28 + -1;
						ulong num36 = (uint)(num28 + -1);
						int num37 = num6;
						int num38 = num6;
						int num39 = num30;
						int num40 = num38;
						int num41 = num37 - num39 switch
						{
							0 => 0, 
							-1 => -num40, 
							_ => num40 / num39, 
						} * num30;
						num5 = num30;
						num6 = num41;
						num29 = (long)num36;
						num28 = num35;
					}
				}
			}
			else
			{
				num7 = 1;
			}
			return num7;
		}

		public NumberView()
		{
			defaultColor.a = 1f;
			numberSpacing = 0.34f;
			defaultColor.r = 1f;
			defaultColor.g = 1f;
			defaultColor.b = 1f;
			surplusColor = default;
		}
	}
}
