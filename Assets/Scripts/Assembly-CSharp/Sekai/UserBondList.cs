using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBondList
	{
		[global::MessagePack.KeyAttribute("userBonds")]
		public UserBonds[] userBonds;

		public UserBonds FindUserBond(int masterBondGroupId)
		{
			return userBonds.FirstOrDefault((UserBonds userBond) => userBond.bondsGroupId == masterBondGroupId);
		}
	}
}
