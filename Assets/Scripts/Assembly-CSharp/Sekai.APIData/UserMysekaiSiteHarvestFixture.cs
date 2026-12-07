using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteHarvestFixture : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestFixtureId")]
		public int mysekaiSiteHarvestFixtureId;

		[global::MessagePack.KeyAttribute("positionX")]
		public int positionX;

		[global::MessagePack.KeyAttribute("positionZ")]
		public int positionZ;

		[global::MessagePack.KeyAttribute("hp")]
		public int hp;

		[global::MessagePack.KeyAttribute("userMysekaiSiteHarvestFixtureStatus")]
		public string userMysekaiSiteHarvestFixtureStatus;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestSpawnLimitedRelationGroupId")]
		public int mysekaiSiteHarvestSpawnLimitedRelationGroupId;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.UserMysekaiSiteHarvestFixtureStatus SiteHarvestFixtureStatus { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			SiteHarvestFixtureStatus = userMysekaiSiteHarvestFixtureStatus.TryGetEnum(ignoreCase: true, global::Sekai.UserMysekaiSiteHarvestFixtureStatus.spawned);
		}
	}
}
