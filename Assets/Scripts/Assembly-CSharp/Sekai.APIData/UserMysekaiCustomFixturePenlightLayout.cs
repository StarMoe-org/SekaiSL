using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCustomFixturePenlightLayout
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

		[global::MessagePack.KeyAttribute("penlightId")]
		public int penlightId;

		public UserMysekaiCustomFixturePenlightLayout()
		{
		}

		

		public UserMysekaiCustomFixturePenlightLayout Clone()
		{
			UserMysekaiCustomFixturePenlightLayout userMysekaiCustomFixturePenlightLayout = new UserMysekaiCustomFixturePenlightLayout();
			userMysekaiCustomFixturePenlightLayout.position = position.Clone();
			int num = rotation;
			int num2 = mysekaiCustomFixtureId;
			userMysekaiCustomFixturePenlightLayout.rotation = num;
			userMysekaiCustomFixturePenlightLayout.mysekaiCustomFixtureId = num2;
			userMysekaiCustomFixturePenlightLayout.mysekaiUniqueId = mysekaiUniqueId;
			int num3 = ornamentRotation;
			int num4 = penlightId;
			userMysekaiCustomFixturePenlightLayout.ornamentRotation = num3;
			userMysekaiCustomFixturePenlightLayout.penlightId = num4;
			return userMysekaiCustomFixturePenlightLayout;
		}
	}
}
