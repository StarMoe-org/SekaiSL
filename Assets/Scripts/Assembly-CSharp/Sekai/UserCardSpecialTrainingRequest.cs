using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCardSpecialTrainingRequest
	{
		[global::MessagePack.KeyAttribute("specialTrainingStatus")]
		public string specialTrainingStatus;

		public UserCardSpecialTrainingRequest()
		{
			specialTrainingStatus = "done";
		}
	}
}
