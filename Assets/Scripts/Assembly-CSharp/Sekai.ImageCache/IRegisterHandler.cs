namespace Sekai.ImageCache
{
	public interface IRegisterHandler
	{
		void RegisterHandler(string assetName, IImageDownloadHandler handler);
	}
}
