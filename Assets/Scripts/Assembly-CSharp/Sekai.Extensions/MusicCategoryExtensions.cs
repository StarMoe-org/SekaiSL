namespace Sekai.Extensions
{
	public static class MusicCategoryExtensions
	{
		public static string GetCategoryName(this global::Sekai.MusicCategory musicCategory)
		{
			return ((musicCategory != global::Sekai.MusicCategory.none) ? musicCategory : global::Sekai.MusicCategory.image).ToString();
		}
	}
}
