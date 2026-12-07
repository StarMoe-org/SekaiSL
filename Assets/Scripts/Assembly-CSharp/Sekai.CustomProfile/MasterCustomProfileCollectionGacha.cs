using CP.Extensions;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCustomProfileCollectionGacha
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("customProfileGachaBehaviors")]
		public MasterCustomProfileCollectionGachaBehavior[] customProfileGachaBehaviors;

		[global::MessagePack.KeyAttribute("customProfileGachaDetails")]
		public MasterCustomProfileCollectionGachaDetail[] customProfileGachaDetails;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("notice")]
		public string notice;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("customProfileGachaCategory")]
		public string customProfileGachaCategory;

		
	}
}
