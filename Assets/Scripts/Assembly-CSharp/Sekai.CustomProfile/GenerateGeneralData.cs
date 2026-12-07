using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GenerateGeneralData
	{
		[global::MessagePack.KeyAttribute(0)]
		public string resourceFolderPath;

		[global::MessagePack.KeyAttribute(1)]
		public string fileName;

		[global::MessagePack.KeyAttribute(2)]
		public string viewName;

		[global::MessagePack.KeyAttribute(3)]
		public int resourceID;

		public GenerateGeneralData(string resourceFolderPath, string fileName, string viewName, int resourceID)
		{
			this.resourceFolderPath = resourceFolderPath;
			this.fileName = fileName;
			this.viewName = viewName;
			this.resourceID = resourceID;
		}

		public GenerateGeneralData()
		{
			resourceFolderPath = string.Empty;
			fileName = string.Empty;
			viewName = string.Empty;
			resourceID = 0;
		}
	}
}
