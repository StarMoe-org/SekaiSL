using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCustomFixtureHonorLayout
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

		[global::MessagePack.KeyAttribute("honorId")]
		public int honorId;

		[global::MessagePack.KeyAttribute("isFullSize")]
		public bool isFullSize;

		[global::MessagePack.KeyAttribute("honorBackgroundId")]
		public int? honorBackgroundId;

		[global::MessagePack.KeyAttribute("honorWordId")]
		public int? honorWordId;

		public UserMysekaiCustomFixtureHonorLayout()
		{
		}

		

		public UserMysekaiCustomFixtureHonorLayout Clone()
		{
			UserMysekaiCustomFixtureHonorLayout userMysekaiCustomFixtureHonorLayout = new UserMysekaiCustomFixtureHonorLayout();
			userMysekaiCustomFixtureHonorLayout.position = position.Clone();
			int num = rotation;
			int num2 = mysekaiCustomFixtureId;
			userMysekaiCustomFixtureHonorLayout.rotation = num;
			userMysekaiCustomFixtureHonorLayout.mysekaiCustomFixtureId = num2;
			userMysekaiCustomFixtureHonorLayout.mysekaiUniqueId = mysekaiUniqueId;
			int num3 = ornamentRotation;
			int num4 = honorId;
			userMysekaiCustomFixtureHonorLayout.ornamentRotation = num3;
			userMysekaiCustomFixtureHonorLayout.honorId = num4;
			userMysekaiCustomFixtureHonorLayout.isFullSize = isFullSize;
			userMysekaiCustomFixtureHonorLayout.honorBackgroundId = honorBackgroundId;
			userMysekaiCustomFixtureHonorLayout.honorWordId = honorWordId;
			return userMysekaiCustomFixtureHonorLayout;
		}
	}
}
