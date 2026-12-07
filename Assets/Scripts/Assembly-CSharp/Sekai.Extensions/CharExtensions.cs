namespace Sekai.Extensions
{
	public static class CharExtensions
	{
		public static bool IsHiragana(this char target)
		{
			return (uint)(ushort)(target + (ushort)53184) < 96u;
		}

		public static bool IsKatakana(this char target)
		{
			return (uint)(ushort)(target + (ushort)53088) < 96u;
		}

		public static bool IsKanji(this char target)
		{
			return (uint)(((ushort)((uint)target >> (9 & 0xF)) + 89) & 0x7F) < 41u;
		}
	}
}
