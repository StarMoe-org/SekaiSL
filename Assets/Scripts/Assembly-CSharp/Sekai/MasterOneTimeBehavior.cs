using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterOneTimeBehavior : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const string FACILITY_TYPE_CHALLENGE_LIVE_CHARACTER_FORCE_RELEASE = "challenge_live_character_force_release";

		public const string FACILITY_TYPE_VIRTUAL_LIVE_TUTORIAL = "virtual_live_tutorial";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("oneTimeBehaviorType")]
		public string oneTimeBehaviorType;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("releaseConditionId2")]
		public int releaseConditionId2;

		[global::MessagePack.IgnoreMemberAttribute]
		public OneTimeBehaviorType OneTimeBehaviorType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsReleased
		{
			get
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(releaseConditionId) != null)
				{
					return true;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(releaseConditionId2) != null;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			OneTimeBehaviorType = global::CP.TextUtility.StringToEnum(oneTimeBehaviorType, OneTimeBehaviorType.challenge_live_character_force_release);
		}
	}
}
