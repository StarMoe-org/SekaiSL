using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterTip
	{
		public enum ViewType
		{
			TYPE_COMIC,
			TYPE_TEXT_TIPS
		}

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("fromUserRank")]
		public int fromUserRank;

		[global::MessagePack.KeyAttribute("toUserRank")]
		public int toUserRank;

		public ViewType GetViewType()
		{
			return (ViewType)(((!string.IsNullOrEmpty(description)) ? 1 : 0) & 1);
		}
	}
}
