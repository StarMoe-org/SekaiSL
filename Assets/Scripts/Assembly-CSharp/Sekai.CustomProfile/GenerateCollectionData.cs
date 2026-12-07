using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GenerateCollectionData
	{
		[global::MessagePack.KeyAttribute(0)]
		public int id;

		[global::MessagePack.KeyAttribute(1)]
		public int targetId;

		public GenerateCollectionData()
		{
			id = 0;
			targetId = 0;
		}

		public GenerateCollectionData(CollectionData data)
		{
			int num = data.id;
			int num2 = data.targetId;
			id = num;
			targetId = num2;
		}

		public GenerateCollectionData(GenerateCollectionData data)
		{
			int num = data.id;
			int num2 = data.targetId;
			id = num;
			targetId = num2;
		}

		public GenerateCollectionData(int id, int targetId)
		{
			this.id = id;
			this.targetId = targetId;
		}
	}
}
