using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ViewableAppeal
	{
		[global::MessagePack.KeyAttribute("appealIds")]
		public int[] appealIds;
	}
}
