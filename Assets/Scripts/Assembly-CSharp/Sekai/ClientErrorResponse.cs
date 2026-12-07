using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ClientErrorResponse
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public const string ERROR_CODE_APPLICATION_UPDATE_REQUIRE = "application";

		[global::MessagePack.IgnoreMemberAttribute]
		public const string ERROR_CODE_DATA_UPDATE_REQUIRE = "data";

		[global::MessagePack.IgnoreMemberAttribute]
		public const string ERROR_CODE_MASTER_UPDATE_REQUIRE = "master";

		[global::MessagePack.KeyAttribute("httpStatus")]
		public uint HttpStatus { get; set; }

		[global::MessagePack.KeyAttribute("errorCode")]
		public string ErrorCode { get; set; }

		[global::MessagePack.KeyAttribute("errorMessage")]
		public string ErrorMessage { get; set; }
	}
}
