using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiTreasureBox : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestRefreshType")]
		public string mysekaiSiteHarvestRefreshType;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("transportSeconds")]
		public int transportSeconds;

		[global::MessagePack.KeyAttribute("userMysekaiTreasureBoxStatus")]
		public string userMysekaiTreasureBoxStatus;

		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("positionX")]
		public int positionX;

		[global::MessagePack.KeyAttribute("positionZ")]
		public int positionZ;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.UserMysekaiTreasureBoxStatus UserMysekaiTreasureBoxStatus { get; set; }

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			UserMysekaiTreasureBoxStatus = userMysekaiTreasureBoxStatus.TryGetEnum(ignoreCase: true, global::Sekai.UserMysekaiTreasureBoxStatus.before_spawned);
			
		}
	}
}
