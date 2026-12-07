using System.Collections.Generic;
using CP;

namespace Sekai.Core.Live
{
	public static class LiveAssetBundleUtility
	{
		private static global::System.Collections.Generic.Dictionary<int, string> stampBalloonCache;

		public static void Setup()
		{
			stampBalloonCache = new global::System.Collections.Generic.Dictionary<int, string>();
		}

		public static void Release()
		{
			stampBalloonCache?.Clear();
		}

		public static string GetStampBalloonNameFromCache(int balloonId)
		{
			global::System.Collections.Generic.Dictionary<int, string> dictionary = stampBalloonCache;
			string text;
			if (dictionary != null)
			{
				if (dictionary.TryGetValue(balloonId, out var value))
				{
					text = value;
				}
				else
				{
					text = global::Sekai.AssetBundleNames.GetStampBalloonFineName(balloonId);
					stampBalloonCache.Add(balloonId, text);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("LiveController等で初期化を行わずにアクセスしようとしています.");
				text = null;
			}
			return text;
		}
	}
}
