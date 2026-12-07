namespace Sekai
{
	public class AssetBundleNameContainer
	{
		private string bundleName;

		private string fileName;

		public string BundleName
		{
			get
			{
				return bundleName;
			}
			set
			{
				bundleName = value;
			}
		}

		public string FileName
		{
			get
			{
				return fileName;
			}
			set
			{
				fileName = value;
			}
		}

		public AssetBundleNameContainer()
		{
		}

		public AssetBundleNameContainer(string bundleName, string fileName)
		{
			this.bundleName = bundleName;
			this.fileName = fileName;
		}
	}
}
