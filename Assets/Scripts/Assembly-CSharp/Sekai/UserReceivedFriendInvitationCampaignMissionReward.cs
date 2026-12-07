using System.Linq;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserReceivedFriendInvitationCampaignMissionReward
	{
		[global::MessagePack.KeyAttribute("guestUserId")]
		public long guestUserId;

		[global::MessagePack.KeyAttribute("guestUserName")]
		public string guestUserName;

		[global::MessagePack.KeyAttribute("units")]
		public string[] units;

		[global::MessagePack.KeyAttribute("userResources")]
		public UserResource[] userResources;

		[global::MessagePack.KeyAttribute("enableSendFriendRequest")]
		public bool enableSendFriendRequest;

		public UnitType[] GetUnitTypes()
		{
			return units.Select((string unit) => global::CP.TextUtility.StringToEnum(unit, UnitType.none)).ToArray();
		}
	}
}
