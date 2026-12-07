using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterStreamingLiveTicket
	{
		public enum StreamingLiveTicketType
		{
			none,
			paid
		}

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveId")]
		public int virtualLiveId;

		[global::MessagePack.KeyAttribute("virtualLiveTicketType")]
		public string virtualLiveTicketType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("flavorText")]
		public string flavorText;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("virtualLiveScheduleId")]
		public int? virtualLiveScheduleId;

		[global::MessagePack.IgnoreMemberAttribute]
		public StreamingLiveTicketType TicketType => global::CP.TextUtility.StringToEnum(virtualLiveTicketType, StreamingLiveTicketType.none);
	}
}
