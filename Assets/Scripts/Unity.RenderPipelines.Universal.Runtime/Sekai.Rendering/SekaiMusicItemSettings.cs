using System.Collections.Generic;

namespace Sekai.Rendering
{
	public static class SekaiMusicItemSettings
	{
		private static global::System.Collections.Generic.List<global::Sekai.Rendering.ISekaiMusicItem> currentTransparentMusicItems = new global::System.Collections.Generic.List<global::Sekai.Rendering.ISekaiMusicItem>();

		public static void ClearTransparentMusicItem()
		{
			global::System.Collections.Generic.List<global::Sekai.Rendering.ISekaiMusicItem> list = currentTransparentMusicItems;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
		}

		public static void RegisterTransparentMusicItem(ISekaiMusicItem musicItem)
		{
			if (musicItem != null && !musicItem.IsHiding && !musicItem.IsOpaque && !currentTransparentMusicItems.Contains(musicItem))
			{
				currentTransparentMusicItems.Add(musicItem);
			}
		}

		public static void UnregisterTransparentMusicItem(ISekaiMusicItem musicItem)
		{
			if (musicItem != null && currentTransparentMusicItems.Contains(musicItem))
			{
				currentTransparentMusicItems.Remove(musicItem);
			}
		}

		public static bool ExistTransparentMusicItem()
		{
			return currentTransparentMusicItems.Count > 0;
		}
	}
}
