using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCostume3DStatus : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("costume3dId")]
		public int costume3dId;

		[global::MessagePack.KeyAttribute("obtainedAt")]
		public long obtainedAt;

		[global::MessagePack.KeyAttribute("status")]
		public string status;

		[global::MessagePack.IgnoreMemberAttribute]
		public CostumeStatus Status => global::CP.TextUtility.StringToEnum(status, CostumeStatus.forbidden);

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			global::CP.TextUtility.Intern(ref status);
		}
	}
}
