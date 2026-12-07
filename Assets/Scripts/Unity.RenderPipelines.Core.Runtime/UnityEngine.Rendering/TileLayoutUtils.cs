namespace UnityEngine.Rendering
{
	public static class TileLayoutUtils
	{
		public static bool TryLayoutByTiles(global::UnityEngine.RectInt src, uint tileSize, out global::UnityEngine.RectInt main, out global::UnityEngine.RectInt topRow, out global::UnityEngine.RectInt rightCol, out global::UnityEngine.RectInt topRight)
		{
			rightCol = default;
			global::UnityEngine.RectInt rectInt3;
			int height;
			int width2;
			int y2;
			if (src.height >= tileSize && src.width >= tileSize)
			{
				global::UnityEngine.RectInt rectInt = src;
				int num = src.width;
				int num2 = (int)tileSize;
				int num3 = num;
				rectInt.width = num2 switch
				{
					0 => 0, 
					-1 => -num3, 
					_ => num3 / num2, 
				} * (int)tileSize;
				int num4 = src.height;
				int num5 = (int)tileSize;
				int num6 = num4;
				rectInt.height = num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				} * (int)tileSize;
				main = rectInt;
				global::UnityEngine.RectInt rectInt2 = src;
				int num7 = src.height;
				int num8 = (int)tileSize;
				int num9 = num7;
				rectInt2.y = num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				} * (int)tileSize + src.y;
				int num10 = src.width;
				int num11 = (int)tileSize;
				int num12 = num10;
				rectInt2.width = num11 switch
				{
					0 => 0, 
					-1 => -num12, 
					_ => num12 / num11, 
				} * (int)tileSize;
				int num13 = src.height;
				int num14 = src.height;
				int num15 = (int)tileSize;
				int num16 = num14;
				rectInt2.height = num13 - num15 switch
				{
					0 => 0, 
					-1 => -num16, 
					_ => num16 / num15, 
				} * (int)tileSize;
				topRow = rectInt2;
				int num17 = src.width;
				int num18 = (int)tileSize;
				int num19 = num17;
				rightCol.x = num18 switch
				{
					0 => 0, 
					-1 => -num19, 
					_ => num19 / num18, 
				} * (int)tileSize + src.x;
				int y = src.y;
				int num20 = src.width;
				int num21 = src.width;
				int num22 = (int)tileSize;
				int num23 = num21;
				int num24 = num20 - num22 switch
				{
					0 => 0, 
					-1 => -num23, 
					_ => num23 / num22, 
				} * (int)tileSize;
				int num25 = src.height;
				int num26 = (int)tileSize;
				int num27 = num25;
				int num28 = num26 switch
				{
					0 => 0, 
					-1 => -num27, 
					_ => num27 / num26, 
				} * (int)tileSize;
				int num29 = src.width;
				int num30 = (int)tileSize;
				int num31 = num29;
				int xMin = num30 switch
				{
					0 => 0, 
					-1 => -num31, 
					_ => num31 / num30, 
				} * (int)tileSize + src.x;
				int num32 = src.height;
				int num33 = (int)tileSize;
				int num34 = num32;
				int yMin = num33 switch
				{
					0 => 0, 
					-1 => -num34, 
					_ => num34 / num33, 
				} * (int)tileSize + src.y;
				int num35 = src.width;
				int num36 = src.width;
				int num37 = (int)tileSize;
				int num38 = num36;
				int width = num35 - num37 switch
				{
					0 => 0, 
					-1 => -num38, 
					_ => num38 / num37, 
				} * (int)tileSize;
				int num39 = src.height;
				int num40 = src.height;
				int num41 = (int)tileSize;
				int num42 = num40;
				rectInt3 = new global::UnityEngine.RectInt(xMin, yMin, width, num39 - num41 switch
				{
					0 => 0, 
					-1 => -num42, 
					_ => num42 / num41, 
				} * (int)tileSize);
				height = num28;
				width2 = num24;
				y2 = y;
			}
			else
			{
				main = default;
				topRow = default;
				rightCol.x = 0;
				rectInt3 = default;
				height = 0;
				width2 = 0;
				y2 = 0;
			}
			rightCol.y = y2;
			rightCol.width = width2;
			rightCol.height = height;
			topRight = rectInt3;
			return src.height >= tileSize && src.width >= tileSize;
		}

		public static bool TryLayoutByRow(global::UnityEngine.RectInt src, uint tileSize, out global::UnityEngine.RectInt main, out global::UnityEngine.RectInt other)
		{
			global::UnityEngine.RectInt rectInt;
			global::UnityEngine.RectInt rectInt2;
			if (src.height < tileSize)
			{
				rectInt = default;
				rectInt2 = default;
			}
			else
			{
				int x = src.x;
				int y = src.y;
				int width = src.width;
				int num = src.height;
				int num2 = (int)tileSize;
				int num3 = num;
				global::UnityEngine.RectInt rectInt3 = new global::UnityEngine.RectInt(x, y, width, num2 switch
				{
					0 => 0, 
					-1 => -num3, 
					_ => num3 / num2, 
				} * (int)tileSize);
				int x2 = src.x;
				int num4 = src.height;
				int num5 = (int)tileSize;
				int num6 = num4;
				int yMin = num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				} * (int)tileSize + src.y;
				int width2 = src.width;
				int num7 = src.height;
				int num8 = src.height;
				int num9 = (int)tileSize;
				int num10 = num8;
				rectInt = new global::UnityEngine.RectInt(x2, yMin, width2, num7 - num9 switch
				{
					0 => 0, 
					-1 => -num10, 
					_ => num10 / num9, 
				} * (int)tileSize);
				rectInt2 = rectInt3;
			}
			main = rectInt2;
			other = rectInt;
			return src.height >= tileSize;
		}

		public static bool TryLayoutByCol(global::UnityEngine.RectInt src, uint tileSize, out global::UnityEngine.RectInt main, out global::UnityEngine.RectInt other)
		{
			global::UnityEngine.RectInt rectInt;
			global::UnityEngine.RectInt rectInt2;
			if (src.width < tileSize)
			{
				rectInt = default;
				rectInt2 = default;
			}
			else
			{
				int x = src.x;
				int y = src.y;
				int num = src.width;
				int num2 = (int)tileSize;
				int num3 = num;
				global::UnityEngine.RectInt rectInt3 = new global::UnityEngine.RectInt(x, y, num2 switch
				{
					0 => 0, 
					-1 => -num3, 
					_ => num3 / num2, 
				} * (int)tileSize, src.height);
				int num4 = src.width;
				int num5 = (int)tileSize;
				int num6 = num4;
				int xMin = num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				} * (int)tileSize + src.x;
				int y2 = src.y;
				int num7 = src.width;
				int num8 = src.width;
				int num9 = (int)tileSize;
				int num10 = num8;
				rectInt = new global::UnityEngine.RectInt(xMin, y2, num7 - num9 switch
				{
					0 => 0, 
					-1 => -num10, 
					_ => num10 / num9, 
				} * (int)tileSize, src.height);
				rectInt2 = rectInt3;
			}
			main = rectInt2;
			other = rectInt;
			return src.width >= tileSize;
		}
	}
}
