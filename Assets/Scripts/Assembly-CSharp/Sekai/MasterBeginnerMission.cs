using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBeginnerMission
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("beginnerMissionType")]
		public string beginnerMissionType;

		[global::MessagePack.KeyAttribute("requirement")]
		public int requirement;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		

		[global::MessagePack.KeyAttribute("beginnerMissionCategory")]
		public string beginnerMissionCategory;

		

		
	}
}
