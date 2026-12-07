namespace Sekai
{
	public static class ColorfulPassTierExtensions
	{
		public static bool IsHighTier(this ColorfulPassTier self)
		{
			return (uint)self >> 1 << 1 == 2;
		}
	}
}
