using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCostume2d
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("costume2dGroupId")]
		public int costume2dGroupId;

		[global::MessagePack.KeyAttribute("character2dId")]
		public int character2dId;

		[global::MessagePack.KeyAttribute("fromMmddhh")]
		public string fromMmddhh;

		[global::MessagePack.KeyAttribute("toMmddhh")]
		public string toMmddhh;

		[global::MessagePack.KeyAttribute("live2dAssetbundleName")]
		public string live2dAssetbundleName;

		[global::MessagePack.KeyAttribute("spineAssetbundleName")]
		public string spineAssetbundleName;
	}
}
