using Beebyte.Obfuscator;

namespace Sekai
{
	public static class SnippetMasterCacheUtility
	{
		public static T LoadFromStorage<T>(string loadPath) where T : new()
		{
			T val = PersistentDataUtility.LoadFromCustomPath<T>(loadPath);
			if (val != null)
			{
				return val;
			}
			return new T();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage<T>(T data, string savePath)
		{
			PersistentDataUtility.SaveToCustomPath(data, savePath);
		}
	}
}
