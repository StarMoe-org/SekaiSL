using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCanvasLayout
	{
		[global::MessagePack.KeyAttribute("position")]
		public UserMysekaiFixturePosition position;

		[global::MessagePack.KeyAttribute("rotation")]
		public int rotation;

		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("isSpecialTraining")]
		public bool isSpecialTraining;

		[global::MessagePack.KeyAttribute("mysekaiUniqueId")]
		public string mysekaiUniqueId;

		public UserMysekaiCanvasLayout()
		{
		}

		

		public UserMysekaiCanvasLayout Clone()
		{
			UserMysekaiCanvasLayout userMysekaiCanvasLayout = new UserMysekaiCanvasLayout();
			userMysekaiCanvasLayout.position = position.Clone();
			int num = rotation;
			int num2 = mysekaiFixtureId;
			userMysekaiCanvasLayout.rotation = num;
			userMysekaiCanvasLayout.mysekaiFixtureId = num2;
			userMysekaiCanvasLayout.cardId = cardId;
			userMysekaiCanvasLayout.isSpecialTraining = isSpecialTraining;
			userMysekaiCanvasLayout.mysekaiUniqueId = mysekaiUniqueId;
			return userMysekaiCanvasLayout;
		}
	}
}
