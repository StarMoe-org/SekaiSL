using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingExhibitionSketchRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("mysekaiBlueprintId")]
		public int mysekaiBlueprintId;
	}
}
