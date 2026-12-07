using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingCompetitionSketchRequest
	{
		[global::MessagePack.KeyAttribute("isBackNumber")]
		public bool isBackNumber;

		[global::MessagePack.KeyAttribute("mysekaiOwnerUserSubmittedAt")]
		public long? mysekaiOwnerUserSubmittedAt;

		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintId")]
		public int mysekaiBlueprintId;
	}
}
