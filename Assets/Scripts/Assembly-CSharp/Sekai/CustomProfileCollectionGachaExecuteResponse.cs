using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CustomProfileCollectionGachaExecuteResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("obtainUserResources")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> obtainUserResources;
	}
}
