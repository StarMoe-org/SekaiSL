using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiFixtureDisassembleResponse
	{
		[global::MessagePack.KeyAttribute("obtainedResources")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedResources;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}
