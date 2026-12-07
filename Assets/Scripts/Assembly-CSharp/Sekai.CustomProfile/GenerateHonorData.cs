using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GenerateHonorData
	{
		[global::MessagePack.KeyAttribute(0)]
		public int honorType;

		[global::MessagePack.KeyAttribute(1)]
		public int id;

		[global::MessagePack.KeyAttribute(2)]
		public int level;

		[global::MessagePack.KeyAttribute(3)]
		public bool fullSize;

		[global::MessagePack.KeyAttribute(4)]
		public int wordId;

		[global::MessagePack.KeyAttribute(5)]
		public bool inverse;

		[global::MessagePack.KeyAttribute(6)]
		public bool useUnitVirtualSinger;

		[global::MessagePack.KeyAttribute(7)]
		public int missionProgress;

		[global::MessagePack.KeyAttribute(8)]
		public int honorBackgroundId;

		[global::MessagePack.KeyAttribute(9)]
		public int honorWordId;

		

		public GenerateHonorData(int id, int level, int missionProgress, bool fullSize, int honorBackgroundId = 0, int honorWordId = 0)
		{
			this.id = id;
			this.level = level;
			this.fullSize = fullSize;
			this.missionProgress = missionProgress;
			this.honorBackgroundId = honorBackgroundId;
			honorType = 1;
			this.honorWordId = honorWordId;
		}

		public GenerateHonorData(int id, int level, int missionProgress, int wordId, bool fullSize, bool inverse, bool useUnitVirtualSinger)
		{
			this.id = id;
			this.level = level;
			this.missionProgress = missionProgress;
			this.fullSize = fullSize;
			this.wordId = wordId;
			this.inverse = inverse;
			honorType = 2;
			this.useUnitVirtualSinger = useUnitVirtualSinger;
		}

		public GenerateHonorData()
		{
			missionProgress = 0;
			honorType = 0;
			id = 0;
			level = 0;
			fullSize = false;
		}
	}
}
