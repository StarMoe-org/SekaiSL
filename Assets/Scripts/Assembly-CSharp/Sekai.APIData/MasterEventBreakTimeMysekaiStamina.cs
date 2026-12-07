using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterEventBreakTimeMysekaiStamina : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		

		

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("eventBreakTimeId")]
		public int eventBreakTimeId;

		[global::MessagePack.KeyAttribute("eventBreakTimeHarvestFixtureType")]
		public string eventBreakTimeHarvestFixtureType;

		[global::MessagePack.KeyAttribute("mysekaiStaminaType")]
		public string mysekaiStaminaType;

		[global::MessagePack.KeyAttribute("breakTimePoint")]
		public int breakTimePoint;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
			
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
