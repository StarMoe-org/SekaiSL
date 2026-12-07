using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CustomProfileCollectionGachaExecuteRequest
	{
		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		public CustomProfileCollectionGachaExecuteRequest(int virtualLiveId)
		{
			this.virtualLiveId = virtualLiveId;
		}
	}
}
