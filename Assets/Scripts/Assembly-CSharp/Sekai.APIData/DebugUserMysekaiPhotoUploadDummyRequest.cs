using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserMysekaiPhotoUploadDummyRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiPhotoDecorationId")]
		public int mysekaiPhotoDecorationId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
