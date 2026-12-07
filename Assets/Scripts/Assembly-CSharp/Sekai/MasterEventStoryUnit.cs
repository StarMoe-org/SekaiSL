using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEventStoryUnit : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("eventStoryId")]
		public int eventStoryId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("eventStoryUnitRelation")]
		public string eventStoryUnitRelation;

		[global::MessagePack.IgnoreMemberAttribute]
		public EventStoryUnitRelation EventStoryUnitRelation;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => global::CP.TextUtility.StringToEnum(unit, UnitType.none);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsMainRelation => eventStoryUnitRelation == EventStoryUnitRelation.main.ToString();

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			EventStoryUnitRelation = global::CP.TextUtility.StringToEnum(eventStoryUnitRelation, EventStoryUnitRelation.main);
		}
	}
}
