using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserMysekaiUpdateTutorialSectionRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiTutorialSectionId")]
		public int mysekaiTutorialSectionId;

		[global::MessagePack.KeyAttribute("isProceed")]
		public bool isProceed;
	}
}
