using CP;
using CP.Extensions;
using MessagePack;
using Sekai.Constants;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterLessonCost : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("cardRarityType")]
		public string cardRarityType = string.Empty;

		[global::MessagePack.KeyAttribute("masterRank")]
		public int masterRank;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType { get; private set; }

		

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.Constants.ResourceType ResourceType => resourceType.TryGetEnum<global::Sekai.Constants.ResourceType>();

		[global::MessagePack.IgnoreMemberAttribute]
		public CardRarityType CardRarityType => global::CP.TextUtility.StringToEnum(cardRarityType, CardRarityType.undefined);

		public void ConvertUnitType()
		{
			unit = ((!string.IsNullOrEmpty(unit)) ? string.Intern(unit) : string.Empty);
			UnitType = unit.TryGetEnum<UnitType>();
		}

		public void SetPracticeCostTargetType()
		{
			if (string.IsNullOrEmpty(unit))
			{
				if (characterId == 0)
				{
					
				}
				else
				{
					
				}
			}
			else
			{
				
			}
		}

		public void OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			ConvertUnitType();
			if (string.IsNullOrEmpty(unit))
			{
				if (characterId == 0)
				{
					
				}
				else
				{
					
				}
			}
			else
			{
				
			}
		}
	}
}
