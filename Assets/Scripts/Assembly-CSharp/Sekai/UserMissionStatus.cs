using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMissionStatus
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("missionType")]
		public string missionType;

		[global::MessagePack.KeyAttribute("missionId")]
		public int missionId;

		[global::MessagePack.KeyAttribute("missionStatus")]
		public string missionStatus;

		

		

		

		
	}
}
