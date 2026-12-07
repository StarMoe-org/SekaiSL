namespace UnityEngine.Rendering.Universal
{
	internal static class TileSizeExtensions
	{
		public static bool IsValid(this TileSize tileSize)
		{
			int num = (int)((((uint)tileSize >> 3) + 536870911) & 0x1FFFFFFF) | ((int)(tileSize & (TileSize)7) << 29);
			if ((uint)num <= 7u)
			{
				return ((139u >> num) & 1) != 0;
			}
			return false;
		}
	}
}
