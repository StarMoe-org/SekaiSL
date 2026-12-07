using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CP;
using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCustomFixtureRecordJacketLayout
	{
		[global::MessagePack.KeyAttribute("position")]
		public UserMysekaiFixturePosition position;

		[global::MessagePack.KeyAttribute("rotation")]
		public int rotation;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureId")]
		public int mysekaiCustomFixtureId;

		[global::MessagePack.KeyAttribute("mysekaiUniqueId")]
		public string mysekaiUniqueId;

		[global::MessagePack.KeyAttribute("mysekaiMusicRecordId")]
		public int mysekaiMusicRecordId;

		[global::MessagePack.KeyAttribute("musicAssetVariantId")]
		public int? musicAssetVariantId;

		

		public UserMysekaiCustomFixtureRecordJacketLayout Clone()
		{
			UserMysekaiCustomFixtureRecordJacketLayout userMysekaiCustomFixtureRecordJacketLayout = new UserMysekaiCustomFixtureRecordJacketLayout();
			userMysekaiCustomFixtureRecordJacketLayout.position = position.Clone();
			int num = rotation;
			int num2 = mysekaiCustomFixtureId;
			userMysekaiCustomFixtureRecordJacketLayout.rotation = num;
			userMysekaiCustomFixtureRecordJacketLayout.mysekaiCustomFixtureId = num2;
			userMysekaiCustomFixtureRecordJacketLayout.mysekaiUniqueId = mysekaiUniqueId;
			userMysekaiCustomFixtureRecordJacketLayout.mysekaiMusicRecordId = mysekaiMusicRecordId;
			userMysekaiCustomFixtureRecordJacketLayout.musicAssetVariantId = musicAssetVariantId;
			return userMysekaiCustomFixtureRecordJacketLayout;
		}
	}
}
