using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterRankMatchTier
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("rankMatchGradeId")]
		public int rankMatchGradeId;

		[global::MessagePack.KeyAttribute("rankMatchClassId")]
		public int rankMatchClassId;

		[global::MessagePack.KeyAttribute("tier")]
		public int tier;

		[global::MessagePack.KeyAttribute("totalMusicDifficulty")]
		public int totalMusicDifficulty;

		[global::MessagePack.KeyAttribute("point")]
		public int point;

		[global::MessagePack.KeyAttribute("gradeAssetbundleName")]
		public string gradeAssetbundleName;

		[global::MessagePack.KeyAttribute("tierAssetbundleName")]
		public string tierAssetbundleName;
	}
}
