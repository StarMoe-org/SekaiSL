using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GenerateStampData
	{
		[global::MessagePack.KeyAttribute(0)]
		public int stampId;

		public GenerateStampData(int stampId)
		{
			this.stampId = stampId;
		}
	}
}
