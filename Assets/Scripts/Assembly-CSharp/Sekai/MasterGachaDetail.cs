using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaDetail : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("weight")]
		public int weight;

		[global::MessagePack.KeyAttribute("fixedBonusWeight")]
		public int fixedBonusWeight;

		[global::MessagePack.KeyAttribute("isWish")]
		public bool isWish;

		[global::MessagePack.KeyAttribute("gachaDetailWishType")]
		public string gachaDetailWishType = string.Empty;

		[global::MessagePack.IgnoreMemberAttribute]
		public CardRarityType RarityType => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId).RarityType;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			global::CP.TextUtility.Intern(ref gachaDetailWishType);
			
		}
	}
}
