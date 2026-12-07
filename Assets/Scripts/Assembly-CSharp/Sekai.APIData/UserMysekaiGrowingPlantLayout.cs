using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiGrowingPlantLayout
	{
		[global::MessagePack.KeyAttribute("position")]
		public UserMysekaiFixturePosition position;

		[global::MessagePack.KeyAttribute("rotation")]
		public int rotation;

		[global::MessagePack.KeyAttribute("mysekaiUniqueId")]
		public string mysekaiUniqueId;

		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		public UserMysekaiGrowingPlantLayout()
		{
		}

		

		public UserMysekaiGrowingPlantLayout Clone()
		{
			UserMysekaiGrowingPlantLayout userMysekaiGrowingPlantLayout = new UserMysekaiGrowingPlantLayout();
			userMysekaiGrowingPlantLayout.position = position.Clone();
			userMysekaiGrowingPlantLayout.rotation = rotation;
			userMysekaiGrowingPlantLayout.mysekaiUniqueId = mysekaiUniqueId;
			userMysekaiGrowingPlantLayout.mysekaiFixtureId = mysekaiFixtureId;
			return userMysekaiGrowingPlantLayout;
		}
	}
}
