


namespace Sekai
{
	public class CardThumbnailViewDataBase : CardViewDataBase
	{
		public enum DispParamType : byte
		{
			Level,
			TotalPower,
			SkillLevel,
			EventBonus,
			EventSupportBonus
		}

		public DispParamType ParamType { get; set; }

		public bool IsNotShowLeaderLabel { get; set; }

		public CardThumbnailViewDataBase(CardViewDataBase data)
			: base(data)
		{
		}

		public CardThumbnailViewDataBase(UserResource resource)
			: base(resource)
		{
			ParamType = DispParamType.Level;
		}

		public CardThumbnailViewDataBase(UserResource resource, bool isIlustNormal)
			: base(resource, isIlustNormal)
		{
			ParamType = DispParamType.Level;
		}

		public CardThumbnailViewDataBase(UserCard userCard)
			: base(userCard)
		{
			ParamType = DispParamType.Level;
		}

		public CardThumbnailViewDataBase(UserCard userCard, bool isIlustNormal)
			: base(userCard, isIlustNormal)
		{
			ParamType = DispParamType.Level;
		}

		

		
	}
}
