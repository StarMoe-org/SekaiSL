using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterUnitStoryEpisodeGroup
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("unitEpisodeCategory")]
		public string unitEpisodeCategory;

		[global::MessagePack.KeyAttribute("outline")]
		public string outline;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => unit.TryGetEnum<UnitType>();

		

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsKeyStory => (uint)(UnitType + -2) < 5u;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType EpisodeCategoryToUnitType
		{
			get
			{
				
				
				return UnitType.none;
			}
		}
	}
}
