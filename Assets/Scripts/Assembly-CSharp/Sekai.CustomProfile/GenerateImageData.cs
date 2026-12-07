using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GenerateImageData
	{
		[global::MessagePack.KeyAttribute(0)]
		public int id;

		[global::MessagePack.KeyAttribute(1)]
		public string assetBundleName;

		[global::MessagePack.KeyAttribute(2)]
		public string fileName;

		[global::MessagePack.KeyAttribute(3)]
		public string viewName;

		public GenerateImageData(int id, string assetBundleName, string fileName, string viewName)
		{
			this.id = id;
			this.assetBundleName = assetBundleName;
			this.fileName = fileName;
			this.viewName = viewName;
		}

		public GenerateImageData()
		{
			id = 0;
			assetBundleName = string.Empty;
			fileName = string.Empty;
			viewName = string.Empty;
		}
	}
}
