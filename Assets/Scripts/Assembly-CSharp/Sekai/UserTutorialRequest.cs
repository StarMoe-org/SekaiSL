using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserTutorialRequest
	{
		[global::MessagePack.KeyAttribute("tutorialStatus")]
		public string tutorialStatus;
	}
}
