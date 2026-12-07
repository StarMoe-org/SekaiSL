using System;
using UnityEngine;

namespace Sekai.Extensions
{
	public static class TransformExtensions
	{
		public static global::UnityEngine.Transform FindDeep(this global::UnityEngine.Transform self, string name, bool includeInactive = false)
		{
			global::UnityEngine.Transform transform;
			if (self.name == name)
			{
				transform = self;
			}
			else if (self.childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					transform = self.GetChild(num).FindDeep(name, includeInactive);
					if (transform != null)
					{
						break;
					}
					if (num + 1 < self.childCount)
					{
						num++;
						continue;
					}
					transform = null;
					break;
				}
			}
			else
			{
				transform = null;
			}
			return transform;
		}

		public static void DestroyAllChildren(this global::UnityEngine.Transform parent)
		{
			foreach (global::UnityEngine.Transform item in parent)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}

		public static void HideAllChildren(this global::UnityEngine.Transform parent)
		{
			foreach (global::UnityEngine.Transform item in parent)
			{
				item.gameObject.SetActive(value: false);
			}
		}

		public static int GetHierarchyDepth(this global::UnityEngine.Transform transform)
		{
			global::UnityEngine.Transform transform2 = transform;
			int num = 0;
			while (transform2.parent != null)
			{
				transform2 = transform2.parent;
				num++;
			}
			return num;
		}

		public static bool IsRectOverlapping(this global::UnityEngine.RectTransform self, global::UnityEngine.RectTransform target)
		{
			global::UnityEngine.Rect worldRect = self.GetWorldRect();
			global::UnityEngine.Rect worldRect2 = target.GetWorldRect();
			if (!(worldRect2.height + worldRect2.y > worldRect.y))
			{
				return false;
			}
			if (!(worldRect2.x < worldRect.x + worldRect.width))
			{
				return false;
			}
			if (!(worldRect2.width + worldRect2.x > worldRect.x))
			{
				return false;
			}
			return worldRect2.y < worldRect.y + worldRect.height;
		}

		public static bool IsRectInner(this global::UnityEngine.RectTransform self, global::UnityEngine.RectTransform target)
		{
			global::UnityEngine.Rect worldRect = self.GetWorldRect();
			global::UnityEngine.Rect worldRect2 = target.GetWorldRect();
			double num3;
			if (!(worldRect.x * 100f >= 0f))
			{
				if ((((double)(worldRect.x * 100f) != global::System.Math.Truncate(worldRect.x * 100f)) ? ((double)(worldRect.x * 100f) - global::System.Math.Truncate(worldRect.x * 100f)) : (((double)(worldRect.x * 100f) == 0.0) ? ((double)(worldRect.x * 100f)) : ((!((double)(worldRect.x * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate(worldRect.x * 100f);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(worldRect.x * 100f) + num) : global::System.Math.Truncate(worldRect.x * 100f));
				}
				else
				{
					num3 = global::System.Math.Ceiling((double)(worldRect.x * 100f) + -0.5);
				}
			}
			else if ((((double)(worldRect.x * 100f) != global::System.Math.Truncate(worldRect.x * 100f)) ? ((double)(worldRect.x * 100f) - global::System.Math.Truncate(worldRect.x * 100f)) : (((double)(worldRect.x * 100f) == 0.0) ? ((double)(worldRect.x * 100f)) : ((!((double)(worldRect.x * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate(worldRect.x * 100f);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(worldRect.x * 100f) + num) : global::System.Math.Truncate(worldRect.x * 100f));
			}
			else
			{
				num3 = global::System.Math.Floor((double)(worldRect.x * 100f) + 0.5);
			}
			double num7;
			if (!(worldRect2.x * 100f >= 0f))
			{
				if ((((double)(worldRect2.x * 100f) != global::System.Math.Truncate(worldRect2.x * 100f)) ? ((double)(worldRect2.x * 100f) - global::System.Math.Truncate(worldRect2.x * 100f)) : (((double)(worldRect2.x * 100f) == 0.0) ? ((double)(worldRect2.x * 100f)) : ((!((double)(worldRect2.x * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num5 = -1.0;
					double num6 = global::System.Math.Truncate(worldRect2.x * 100f);
					num7 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(worldRect2.x * 100f) + num5) : global::System.Math.Truncate(worldRect2.x * 100f));
				}
				else
				{
					num7 = global::System.Math.Ceiling((double)(worldRect2.x * 100f) + -0.5);
				}
			}
			else if ((((double)(worldRect2.x * 100f) != global::System.Math.Truncate(worldRect2.x * 100f)) ? ((double)(worldRect2.x * 100f) - global::System.Math.Truncate(worldRect2.x * 100f)) : (((double)(worldRect2.x * 100f) == 0.0) ? ((double)(worldRect2.x * 100f)) : ((!((double)(worldRect2.x * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num5 = 1.0;
				double num8 = global::System.Math.Truncate(worldRect2.x * 100f);
				num7 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(worldRect2.x * 100f) + num5) : global::System.Math.Truncate(worldRect2.x * 100f));
			}
			else
			{
				num7 = global::System.Math.Floor((double)(worldRect2.x * 100f) + 0.5);
			}
			int num9;
			if (num3 == double.PositiveInfinity)
			{
				num9 = int.MinValue;
			}
			else
			{
				double num10 = num3;
				num9 = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
			}
			int num11;
			if (num7 == double.PositiveInfinity)
			{
				num11 = int.MinValue;
			}
			else
			{
				double num12 = num7;
				num11 = ((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0);
			}
			if (num9 <= num11)
			{
				double num15;
				if (!((worldRect.width + worldRect.x) * 100f >= 0f))
				{
					if ((((double)((worldRect.width + worldRect.x) * 100f) != global::System.Math.Truncate((worldRect.width + worldRect.x) * 100f)) ? ((double)((worldRect.width + worldRect.x) * 100f) - global::System.Math.Truncate((worldRect.width + worldRect.x) * 100f)) : (((double)((worldRect.width + worldRect.x) * 100f) == 0.0) ? ((double)((worldRect.width + worldRect.x) * 100f)) : ((!((double)((worldRect.width + worldRect.x) * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num13 = -1.0;
						double num14 = global::System.Math.Truncate((worldRect.width + worldRect.x) * 100f);
						num15 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((worldRect.width + worldRect.x) * 100f) + num13) : global::System.Math.Truncate((worldRect.width + worldRect.x) * 100f));
					}
					else
					{
						num15 = global::System.Math.Ceiling((double)((worldRect.width + worldRect.x) * 100f) + -0.5);
					}
				}
				else if ((((double)((worldRect.width + worldRect.x) * 100f) != global::System.Math.Truncate((worldRect.width + worldRect.x) * 100f)) ? ((double)((worldRect.width + worldRect.x) * 100f) - global::System.Math.Truncate((worldRect.width + worldRect.x) * 100f)) : (((double)((worldRect.width + worldRect.x) * 100f) == 0.0) ? ((double)((worldRect.width + worldRect.x) * 100f)) : ((!((double)((worldRect.width + worldRect.x) * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num13 = 1.0;
					double num16 = global::System.Math.Truncate((worldRect.width + worldRect.x) * 100f);
					num15 = (((((num16 != num16) ? 0L : ((!(num16 < 9.223372036854776E+18)) ? long.MaxValue : ((num16 > -9.223372036854776E+18) ? ((long)num16) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((worldRect.width + worldRect.x) * 100f) + num13) : global::System.Math.Truncate((worldRect.width + worldRect.x) * 100f));
				}
				else
				{
					num15 = global::System.Math.Floor((double)((worldRect.width + worldRect.x) * 100f) + 0.5);
				}
				double num19;
				if (!((worldRect2.width + worldRect2.x) * 100f >= 0f))
				{
					if ((((double)((worldRect2.width + worldRect2.x) * 100f) != global::System.Math.Truncate((worldRect2.width + worldRect2.x) * 100f)) ? ((double)((worldRect2.width + worldRect2.x) * 100f) - global::System.Math.Truncate((worldRect2.width + worldRect2.x) * 100f)) : (((double)((worldRect2.width + worldRect2.x) * 100f) == 0.0) ? ((double)((worldRect2.width + worldRect2.x) * 100f)) : ((!((double)((worldRect2.width + worldRect2.x) * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num17 = -1.0;
						double num18 = global::System.Math.Truncate((worldRect2.width + worldRect2.x) * 100f);
						num19 = (((((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((worldRect2.width + worldRect2.x) * 100f) + num17) : global::System.Math.Truncate((worldRect2.width + worldRect2.x) * 100f));
					}
					else
					{
						num19 = global::System.Math.Ceiling((double)((worldRect2.width + worldRect2.x) * 100f) + -0.5);
					}
				}
				else if ((((double)((worldRect2.width + worldRect2.x) * 100f) != global::System.Math.Truncate((worldRect2.width + worldRect2.x) * 100f)) ? ((double)((worldRect2.width + worldRect2.x) * 100f) - global::System.Math.Truncate((worldRect2.width + worldRect2.x) * 100f)) : (((double)((worldRect2.width + worldRect2.x) * 100f) == 0.0) ? ((double)((worldRect2.width + worldRect2.x) * 100f)) : ((!((double)((worldRect2.width + worldRect2.x) * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num17 = 1.0;
					double num20 = global::System.Math.Truncate((worldRect2.width + worldRect2.x) * 100f);
					num19 = (((((num20 != num20) ? 0L : ((!(num20 < 9.223372036854776E+18)) ? long.MaxValue : ((num20 > -9.223372036854776E+18) ? ((long)num20) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((worldRect2.width + worldRect2.x) * 100f) + num17) : global::System.Math.Truncate((worldRect2.width + worldRect2.x) * 100f));
				}
				else
				{
					num19 = global::System.Math.Floor((double)((worldRect2.width + worldRect2.x) * 100f) + 0.5);
				}
				int num21;
				if (num15 == double.PositiveInfinity)
				{
					num21 = int.MinValue;
				}
				else
				{
					double num22 = num15;
					num21 = ((num22 == num22) ? ((!(num22 < 2147483648.0)) ? int.MaxValue : ((num22 > -2147483648.0) ? ((int)num22) : int.MinValue)) : 0);
				}
				int num23;
				if (num19 == double.PositiveInfinity)
				{
					num23 = int.MinValue;
				}
				else
				{
					double num24 = num19;
					num23 = ((num24 == num24) ? ((!(num24 < 2147483648.0)) ? int.MaxValue : ((num24 > -2147483648.0) ? ((int)num24) : int.MinValue)) : 0);
				}
				if (num21 < num23)
				{
					return false;
				}
				double num27;
				if (!(worldRect.y * 100f >= 0f))
				{
					if ((((double)(worldRect.y * 100f) != global::System.Math.Truncate(worldRect.y * 100f)) ? ((double)(worldRect.y * 100f) - global::System.Math.Truncate(worldRect.y * 100f)) : (((double)(worldRect.y * 100f) == 0.0) ? ((double)(worldRect.y * 100f)) : ((!((double)(worldRect.y * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num25 = -1.0;
						double num26 = global::System.Math.Truncate(worldRect.y * 100f);
						num27 = (((((num26 != num26) ? 0L : ((!(num26 < 9.223372036854776E+18)) ? long.MaxValue : ((num26 > -9.223372036854776E+18) ? ((long)num26) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(worldRect.y * 100f) + num25) : global::System.Math.Truncate(worldRect.y * 100f));
					}
					else
					{
						num27 = global::System.Math.Ceiling((double)(worldRect.y * 100f) + -0.5);
					}
				}
				else if ((((double)(worldRect.y * 100f) != global::System.Math.Truncate(worldRect.y * 100f)) ? ((double)(worldRect.y * 100f) - global::System.Math.Truncate(worldRect.y * 100f)) : (((double)(worldRect.y * 100f) == 0.0) ? ((double)(worldRect.y * 100f)) : ((!((double)(worldRect.y * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num25 = 1.0;
					double num28 = global::System.Math.Truncate(worldRect.y * 100f);
					num27 = (((((num28 != num28) ? 0L : ((!(num28 < 9.223372036854776E+18)) ? long.MaxValue : ((num28 > -9.223372036854776E+18) ? ((long)num28) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(worldRect.y * 100f) + num25) : global::System.Math.Truncate(worldRect.y * 100f));
				}
				else
				{
					num27 = global::System.Math.Floor((double)(worldRect.y * 100f) + 0.5);
				}
				double num31;
				if (!(worldRect2.y * 100f >= 0f))
				{
					if ((((double)(worldRect2.y * 100f) != global::System.Math.Truncate(worldRect2.y * 100f)) ? ((double)(worldRect2.y * 100f) - global::System.Math.Truncate(worldRect2.y * 100f)) : (((double)(worldRect2.y * 100f) == 0.0) ? ((double)(worldRect2.y * 100f)) : ((!((double)(worldRect2.y * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num29 = -1.0;
						double num30 = global::System.Math.Truncate(worldRect2.y * 100f);
						num31 = (((((num30 != num30) ? 0L : ((!(num30 < 9.223372036854776E+18)) ? long.MaxValue : ((num30 > -9.223372036854776E+18) ? ((long)num30) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(worldRect2.y * 100f) + num29) : global::System.Math.Truncate(worldRect2.y * 100f));
					}
					else
					{
						num31 = global::System.Math.Ceiling((double)(worldRect2.y * 100f) + -0.5);
					}
				}
				else if ((((double)(worldRect2.y * 100f) != global::System.Math.Truncate(worldRect2.y * 100f)) ? ((double)(worldRect2.y * 100f) - global::System.Math.Truncate(worldRect2.y * 100f)) : (((double)(worldRect2.y * 100f) == 0.0) ? ((double)(worldRect2.y * 100f)) : ((!((double)(worldRect2.y * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num29 = 1.0;
					double num32 = global::System.Math.Truncate(worldRect2.y * 100f);
					num31 = (((((num32 != num32) ? 0L : ((!(num32 < 9.223372036854776E+18)) ? long.MaxValue : ((num32 > -9.223372036854776E+18) ? ((long)num32) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(worldRect2.y * 100f) + num29) : global::System.Math.Truncate(worldRect2.y * 100f));
				}
				else
				{
					num31 = global::System.Math.Floor((double)(worldRect2.y * 100f) + 0.5);
				}
				int num33;
				if (num27 == double.PositiveInfinity)
				{
					num33 = int.MinValue;
				}
				else
				{
					double num34 = num27;
					num33 = ((num34 == num34) ? ((!(num34 < 2147483648.0)) ? int.MaxValue : ((num34 > -2147483648.0) ? ((int)num34) : int.MinValue)) : 0);
				}
				int num35;
				if (num31 == double.PositiveInfinity)
				{
					num35 = int.MinValue;
				}
				else
				{
					double num36 = num31;
					num35 = ((num36 == num36) ? ((!(num36 < 2147483648.0)) ? int.MaxValue : ((num36 > -2147483648.0) ? ((int)num36) : int.MinValue)) : 0);
				}
				if (num33 > num35)
				{
					return false;
				}
				double num39;
				if (!((worldRect.height + worldRect.y) * 100f >= 0f))
				{
					if ((((double)((worldRect.height + worldRect.y) * 100f) != global::System.Math.Truncate((worldRect.height + worldRect.y) * 100f)) ? ((double)((worldRect.height + worldRect.y) * 100f) - global::System.Math.Truncate((worldRect.height + worldRect.y) * 100f)) : (((double)((worldRect.height + worldRect.y) * 100f) == 0.0) ? ((double)((worldRect.height + worldRect.y) * 100f)) : ((!((double)((worldRect.height + worldRect.y) * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num37 = -1.0;
						double num38 = global::System.Math.Truncate((worldRect.height + worldRect.y) * 100f);
						num39 = (((((num38 != num38) ? 0L : ((!(num38 < 9.223372036854776E+18)) ? long.MaxValue : ((num38 > -9.223372036854776E+18) ? ((long)num38) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((worldRect.height + worldRect.y) * 100f) + num37) : global::System.Math.Truncate((worldRect.height + worldRect.y) * 100f));
					}
					else
					{
						num39 = global::System.Math.Ceiling((double)((worldRect.height + worldRect.y) * 100f) + -0.5);
					}
				}
				else if ((((double)((worldRect.height + worldRect.y) * 100f) != global::System.Math.Truncate((worldRect.height + worldRect.y) * 100f)) ? ((double)((worldRect.height + worldRect.y) * 100f) - global::System.Math.Truncate((worldRect.height + worldRect.y) * 100f)) : (((double)((worldRect.height + worldRect.y) * 100f) == 0.0) ? ((double)((worldRect.height + worldRect.y) * 100f)) : ((!((double)((worldRect.height + worldRect.y) * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num37 = 1.0;
					double num40 = global::System.Math.Truncate((worldRect.height + worldRect.y) * 100f);
					num39 = (((((num40 != num40) ? 0L : ((!(num40 < 9.223372036854776E+18)) ? long.MaxValue : ((num40 > -9.223372036854776E+18) ? ((long)num40) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((worldRect.height + worldRect.y) * 100f) + num37) : global::System.Math.Truncate((worldRect.height + worldRect.y) * 100f));
				}
				else
				{
					num39 = global::System.Math.Floor((double)((worldRect.height + worldRect.y) * 100f) + 0.5);
				}
				double num43;
				if (!((worldRect2.height + worldRect2.y) * 100f >= 0f))
				{
					if ((((double)((worldRect2.height + worldRect2.y) * 100f) != global::System.Math.Truncate((worldRect2.height + worldRect2.y) * 100f)) ? ((double)((worldRect2.height + worldRect2.y) * 100f) - global::System.Math.Truncate((worldRect2.height + worldRect2.y) * 100f)) : (((double)((worldRect2.height + worldRect2.y) * 100f) == 0.0) ? ((double)((worldRect2.height + worldRect2.y) * 100f)) : ((!((double)((worldRect2.height + worldRect2.y) * 100f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num41 = -1.0;
						double num42 = global::System.Math.Truncate((worldRect2.height + worldRect2.y) * 100f);
						num43 = (((((num42 != num42) ? 0L : ((!(num42 < 9.223372036854776E+18)) ? long.MaxValue : ((num42 > -9.223372036854776E+18) ? ((long)num42) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((worldRect2.height + worldRect2.y) * 100f) + num41) : global::System.Math.Truncate((worldRect2.height + worldRect2.y) * 100f));
					}
					else
					{
						num43 = global::System.Math.Ceiling((double)((worldRect2.height + worldRect2.y) * 100f) + -0.5);
					}
				}
				else if ((((double)((worldRect2.height + worldRect2.y) * 100f) != global::System.Math.Truncate((worldRect2.height + worldRect2.y) * 100f)) ? ((double)((worldRect2.height + worldRect2.y) * 100f) - global::System.Math.Truncate((worldRect2.height + worldRect2.y) * 100f)) : (((double)((worldRect2.height + worldRect2.y) * 100f) == 0.0) ? ((double)((worldRect2.height + worldRect2.y) * 100f)) : ((!((double)((worldRect2.height + worldRect2.y) * 100f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num41 = 1.0;
					double num44 = global::System.Math.Truncate((worldRect2.height + worldRect2.y) * 100f);
					num43 = (((((num44 != num44) ? 0L : ((!(num44 < 9.223372036854776E+18)) ? long.MaxValue : ((num44 > -9.223372036854776E+18) ? ((long)num44) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((worldRect2.height + worldRect2.y) * 100f) + num41) : global::System.Math.Truncate((worldRect2.height + worldRect2.y) * 100f));
				}
				else
				{
					num43 = global::System.Math.Floor((double)((worldRect2.height + worldRect2.y) * 100f) + 0.5);
				}
				int num45;
				if (num39 == double.PositiveInfinity)
				{
					num45 = int.MinValue;
				}
				else
				{
					double num46 = num39;
					num45 = ((num46 == num46) ? ((!(num46 < 2147483648.0)) ? int.MaxValue : ((num46 > -2147483648.0) ? ((int)num46) : int.MinValue)) : 0);
				}
				int num47;
				if (num43 == double.PositiveInfinity)
				{
					num47 = int.MinValue;
				}
				else
				{
					double num48 = num43;
					num47 = ((num48 == num48) ? ((!(num48 < 2147483648.0)) ? int.MaxValue : ((num48 > -2147483648.0) ? ((int)num48) : int.MinValue)) : 0);
				}
				return num45 >= num47;
			}
			return false;
		}

		public static global::UnityEngine.Rect GetWorldRect(this global::UnityEngine.RectTransform rectTransform)
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[4];
			rectTransform.GetWorldCorners(array);
			int num = array.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (2u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float x = array[0].x;
			float y = array[0].y;
			return new global::UnityEngine.Rect(x, y, array[2].x - x, array[2].y - y);
		}
	}
}
