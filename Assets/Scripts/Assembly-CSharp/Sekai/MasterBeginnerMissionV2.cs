using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBeginnerMissionV2
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		[global::MessagePack.KeyAttribute("beginnerMissionV2Type")]
		public string beginnerMissionV2Type;

		[global::MessagePack.KeyAttribute("conditionValue")]
		public int conditionValue;

		[global::MessagePack.KeyAttribute("beginnerMissionV2Category")]
		public string beginnerMissionV2Category;

		[global::MessagePack.KeyAttribute("requirement")]
		public int requirement;

		

		

		
	}
}
