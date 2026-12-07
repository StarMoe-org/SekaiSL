using System;
using System.Collections.Generic;
using System.Linq;
using CP;


namespace Sekai
{
	public sealed class StorySelectableChapterEventStory
	{
		public int EventId { get; private set; }

		

		

		public StorySelectableChapterEventStory(int eventId, bool isMemorialStory)
		{
			EventId = eventId;
			
		}

		public global::System.Collections.Generic.List<string> GetAssetBundleNames()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			
			return list;
		}

		public void Unload()
		{
			foreach (string assetBundleName in GetAssetBundleNames())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetBundleName);
			}
		}
	}
}
