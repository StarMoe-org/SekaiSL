using System.Collections.Generic;
using System.Linq;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PublishedFilteredData
	{
		public enum FilteredType
		{
			All,
			AD
		}

		[global::MessagePack.KeyAttribute("Type")]
		public FilteredType Type;

		[global::MessagePack.IgnoreMemberAttribute]
		public int[] PublishedAdList { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsAD => Type == FilteredType.AD;

		[global::MessagePack.KeyAttribute("PublishedAd")]
		public int PublishedAd { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.Collections.Generic.List<string> PublishedAdStringList => PublishedAdList.Select((int x) => ((int)x).ToString()).ToList();

		public int GetPublishedAdIndex()
		{
			int num = PublishedAdList.ToList().FindIndex((int x) => PublishedAd == x);
			return (num != -1) ? num : 0;
		}

		public void SetData(int[] publishedAdList)
		{
			PublishedAdList = publishedAdList;
		}

		public void SetPublishedAd(int publishedAd)
		{
			PublishedAd = publishedAd;
		}
	}
}
