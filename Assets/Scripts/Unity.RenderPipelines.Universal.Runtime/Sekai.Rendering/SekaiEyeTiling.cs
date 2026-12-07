using System;
using UnityEngine;

namespace Sekai.Rendering
{
	[global::System.SerializableAttribute]
	public struct SekaiEyeTiling
	{
		public int TileX;

		public int TileY;

		public int Sample;

		public global::UnityEngine.Vector2 GetTileOffset()
		{
			int tileX = TileX;
			float x;
			float y;
			if (tileX != 0)
			{
				int tileY = TileY;
				if (tileY == 0)
				{
					x = global::UnityEngine.Vector2.zero.x;
					y = global::UnityEngine.Vector2.zero.y;
				}
				else
				{
					int sample = Sample;
					int num = sample;
					int num2 = sample;
					int num3 = tileX;
					int num4 = num2;
					float num5 = (float)(num - num3 switch
					{
						0 => 0, 
						-1 => -num4, 
						_ => num4 / num3, 
					} * tileX) / (float)tileX;
					int num6 = sample;
					int num7 = tileY;
					int num8 = num6;
					y = 1f - (float)(num7 switch
					{
						0 => 0, 
						-1 => -num8, 
						_ => num8 / num7, 
					}) / (float)tileY;
					x = num5;
				}
			}
			else
			{
				x = global::UnityEngine.Vector2.zero.x;
				y = global::UnityEngine.Vector2.zero.y;
			}
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}
	}
}
