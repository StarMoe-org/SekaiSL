using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkMotion : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const int INVALID_ID = 0;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("walkMotion")]
		public string walkMotion;

		[global::MessagePack.KeyAttribute("idleMotion")]
		public string idleMotion;

		[global::MessagePack.KeyAttribute("runMotion")]
		public string runMotion;

		[global::MessagePack.KeyAttribute("pauseMilliSeconds")]
		public int pauseMilliSeconds;

		[global::MessagePack.KeyAttribute("changeMotionMilliSeconds")]
		public int changeMotionMilliSeconds;

		[global::MessagePack.KeyAttribute("walkSpeed")]
		public float walkSpeed;

		[global::MessagePack.KeyAttribute("runSpeed")]
		public float runSpeed;

		[global::MessagePack.KeyAttribute("runOccurRate")]
		public float runOccurRate;

		[global::MessagePack.IgnoreMemberAttribute]
		public float PauseSeconds { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float ChangeMotionSeconds { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float NavMeshWalkSpeed { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float NavMeshRunSpeed { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			int num = pauseMilliSeconds;
			int num2 = changeMotionMilliSeconds;
			float num3 = walkSpeed;
			float num4 = runSpeed;
			PauseSeconds = (float)num / 1000f;
			ChangeMotionSeconds = (float)num2 / 1000f;
			NavMeshWalkSpeed = num3 / 1000f;
			NavMeshRunSpeed = num4 / 1000f;
		}
	}
}
