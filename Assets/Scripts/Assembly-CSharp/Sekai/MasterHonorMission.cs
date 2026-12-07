using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterHonorMission : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const string SEND_FRIEND_REQUEST = "send_friend_request";

		public const string MAKE_FRIEND = "make_friend";

		public const string CLEAR_MULTI_LIVE_ALL_FRIEND = "clear_multi_live_all_friend";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("honorMissionType")]
		public string honorMissionType;

		[global::MessagePack.KeyAttribute("requirement")]
		public int requirement;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		[global::MessagePack.KeyAttribute("rewards")]
		public MasterMissionReward[] rewards;

		

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
