using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiBlueprint
	{
		

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiCraftType")]
		public string mysekaiCraftType;

		[global::MessagePack.KeyAttribute("craftTargetId")]
		public int craftTargetId;

		[global::MessagePack.KeyAttribute("isEnableSketch")]
		public bool isEnableSketch;

		[global::MessagePack.KeyAttribute("isObtainedByConvert")]
		public bool isObtainedByConvert;

		[global::MessagePack.KeyAttribute("craftCountLimit")]
		public int craftCountLimit;

		[global::MessagePack.KeyAttribute("isAvailableWithoutPossession")]
		public bool isAvailableWithoutPossession;

		

		public bool IsFixtureType()
		{
			
		 return default; }
	}
}
