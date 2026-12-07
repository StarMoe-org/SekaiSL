using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserTutorial
	{
		[global::MessagePack.KeyAttribute("tutorialStatus")]
		public string tutorialStatus;

		[global::MessagePack.KeyAttribute("tutorialEndAt")]
		public long tutorialEndAt;

		
	}
}
