using CP.Extensions;
using MessagePack;


namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingCompetitionGetResponseElement : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionId")]
		public int mysekaiHousingCompetitionId;

		[global::MessagePack.KeyAttribute("isDisplayable")]
		public bool isDisplayable;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionTabType")]
		public string mysekaiHousingCompetitionTabType;

		[global::MessagePack.KeyAttribute("mysekaiOwnerUserId")]
		public long mysekaiOwnerUserId;

		[global::MessagePack.KeyAttribute("mysekaiOwnerUserName")]
		public string mysekaiOwnerUserName;

		[global::MessagePack.KeyAttribute("userMysekaiHousingCompetitionName")]
		public string userMysekaiHousingCompetitionName;

		[global::MessagePack.KeyAttribute("userMysekaiHousingCompetitionWord")]
		public string userMysekaiHousingCompetitionWord;

		[global::MessagePack.KeyAttribute("thumbnailPath")]
		public string thumbnailPath;

		[global::MessagePack.KeyAttribute("submittedAt")]
		public long submittedAt;

		[global::MessagePack.KeyAttribute("isReviewed")]
		public bool isReviewed;

		[global::MessagePack.KeyAttribute("reviewCount")]
		public int reviewCount;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			ConvertToEnum();
		}

		public void ConvertToEnum()
		{
			
		}

		
	}
}
