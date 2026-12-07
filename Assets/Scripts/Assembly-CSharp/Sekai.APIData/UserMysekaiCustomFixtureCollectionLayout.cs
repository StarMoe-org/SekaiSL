using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCustomFixtureCollectionLayout
	{
		[global::MessagePack.KeyAttribute("position")]
		public UserMysekaiFixturePosition position;

		[global::MessagePack.KeyAttribute("rotation")]
		public int rotation;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureId")]
		public int mysekaiCustomFixtureId;

		[global::MessagePack.KeyAttribute("mysekaiUniqueId")]
		public string mysekaiUniqueId;

		[global::MessagePack.KeyAttribute("ornamentRotation")]
		public int ornamentRotation;

		[global::MessagePack.KeyAttribute("customProfileResourceId")]
		public int customProfileResourceId;

		public UserMysekaiCustomFixtureCollectionLayout()
		{
		}

		

		public UserMysekaiCustomFixtureCollectionLayout Clone()
		{
			UserMysekaiCustomFixtureCollectionLayout userMysekaiCustomFixtureCollectionLayout = new UserMysekaiCustomFixtureCollectionLayout();
			userMysekaiCustomFixtureCollectionLayout.position = position.Clone();
			int num = rotation;
			int num2 = mysekaiCustomFixtureId;
			userMysekaiCustomFixtureCollectionLayout.rotation = num;
			userMysekaiCustomFixtureCollectionLayout.mysekaiCustomFixtureId = num2;
			userMysekaiCustomFixtureCollectionLayout.mysekaiUniqueId = mysekaiUniqueId;
			int num3 = ornamentRotation;
			int num4 = customProfileResourceId;
			userMysekaiCustomFixtureCollectionLayout.ornamentRotation = num3;
			userMysekaiCustomFixtureCollectionLayout.customProfileResourceId = num4;
			return userMysekaiCustomFixtureCollectionLayout;
		}
	}
}
