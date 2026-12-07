using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiPhotoSetToMysekaiInfoRequest
	{
		[global::MessagePack.KeyAttribute("userMysekaiPhotoSeq")]
		public int? userMysekaiPhotoSeq;
	}
}
