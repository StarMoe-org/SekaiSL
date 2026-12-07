using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingEditLayoutResponse
	{
		[global::MessagePack.KeyAttribute("deletedMysekaiCharacterTalkIds")]
		public global::System.Collections.Generic.List<int> deletedMysekaiCharacterTalkIds;

		[global::MessagePack.KeyAttribute("lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> lotteryUnreadNewSetFixtureMysekaiCharacterTalkWithReadHistories;

		[global::MessagePack.KeyAttribute("lotteryOtherMysekaiCharacterTalkWithReadHistories")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> lotteryOtherMysekaiCharacterTalkWithReadHistories;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}
