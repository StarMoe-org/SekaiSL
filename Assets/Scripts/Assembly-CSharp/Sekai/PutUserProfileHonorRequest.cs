using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class PutUserProfileHonorRequest
	{
		[global::MessagePack.KeyAttribute("profileHonors")]
		public global::System.Collections.Generic.List<global::Sekai.UserProfileHonor> profileHonors;
	}
}
