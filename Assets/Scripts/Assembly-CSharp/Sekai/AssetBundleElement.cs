using System;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class AssetBundleElement : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("bundleName")]
		public string bundleName;

		[global::MessagePack.KeyAttribute("cacheFileName")]
		public string cacheFileName;

		[global::MessagePack.KeyAttribute("cacheDirectoryName")]
		public string cacheDirectoryName;

		[global::MessagePack.KeyAttribute("hash")]
		public string hash;

		[global::MessagePack.KeyAttribute("category")]
		public string category;

		[global::MessagePack.KeyAttribute("crc")]
		public uint crc;

		[global::MessagePack.KeyAttribute("fileSize")]
		public long fileSize;

		[global::MessagePack.KeyAttribute("dependencies")]
		public string[] dependencies;

		[global::MessagePack.KeyAttribute("paths")]
		public string[] paths;

		[global::MessagePack.KeyAttribute("isBuiltin")]
		public bool isBuiltin;

		[global::MessagePack.KeyAttribute("isRelocate")]
		public bool isRelocate;

		public AssetBundleElement()
		{
		}

		public AssetBundleElement(AssetBundleElement element)
		{
			Copy(element);
		}

		public void Copy(AssetBundleElement element)
		{
			bundleName = element.bundleName;
			cacheFileName = element.cacheFileName;
			cacheDirectoryName = element.cacheDirectoryName;
			hash = element.hash;
			category = element.category;
			crc = element.crc;
			fileSize = element.fileSize;
			string[] array = element.dependencies;
			if (array != null)
			{
				int num = array.Length;
				if (num != 0)
				{
					dependencies = new string[num];
					string[] array2 = element.dependencies;
					long num2 = 0L;
					while (true)
					{
						int num3 = array2.Length;
						if (num2 >= num3)
						{
							break;
						}
						if ((uint)num2 >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						string[] array3 = dependencies;
						if ((uint)num2 >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array3[(nint)num2] = array2[(nint)num2];
						array2 = element.dependencies;
						num2++;
					}
				}
			}
			paths = element.paths;
			isBuiltin = element.isBuiltin;
			isRelocate = element.isRelocate;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			paths = null;
			string text = category;
			category = ((text == null) ? null : string.Intern(text));
		}
	}
}
