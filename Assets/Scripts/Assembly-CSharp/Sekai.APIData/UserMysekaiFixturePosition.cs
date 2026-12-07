using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiFixturePosition
	{
		[global::MessagePack.KeyAttribute("x")]
		public int x;

		[global::MessagePack.KeyAttribute("y")]
		public int y;

		[global::MessagePack.KeyAttribute("z")]
		public int z;

		

		public UserMysekaiFixturePosition Clone()
		{
			UserMysekaiFixturePosition userMysekaiFixturePosition = new UserMysekaiFixturePosition();
			int num = x;
			int num2 = y;
			userMysekaiFixturePosition.x = num;
			userMysekaiFixturePosition.y = num2;
			userMysekaiFixturePosition.z = z;
			return userMysekaiFixturePosition;
		}
	}
}
