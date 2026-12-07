using System;
using MessagePack;
using UnityEngine;

namespace Sekai.ImageCache
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ImageCache
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public const string DirName = "ImageCache";

		[global::MessagePack.KeyAttribute("ImageData")]
		public byte[] ImageData;

		[global::MessagePack.IgnoreMemberAttribute]
		public string FileName;

		private (int width, int height) GetSizeOfImage()
		{
			byte[] imageData = ImageData;
			int num = imageData.Length;
			long num2 = 0L;
			int num3 = -32;
			long num4 = 0L;
			byte b;
			while (true)
			{
				if ((uint)(num2 + 16L) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				b = imageData[(nint)(num3 + 48L)];
				if (num2 + 1L == 4L)
				{
					break;
				}
				num2++;
				num3++;
				num4 = b | ((num4 & 0xFFFFFFL) << 8);
			}
			long num5 = 0L;
			int num6 = -32;
			long num7 = 0L;
			byte b2;
			while (true)
			{
				if ((uint)(num5 + 20L) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				b2 = imageData[(nint)(num6 + 52L)];
				if (num5 + 1L == 4L)
				{
					break;
				}
				num5++;
				num6++;
				num7 = b2 | ((num7 & 0xFFFFFFL) << 8);
			}
			(int, int) tuple = default;
			return (width: b | ((int)(num4 & 0xFFFFFFL) << 8), height: b2 | ((int)(num7 & 0xFFFFFFL) << 8));
		}

		public void Save()
		{
			global::Sekai.PersistentDataUtility.SaveIntoNewDirectory(this, "ImageCache", FileName);
		}

		public void Delete()
		{
			global::Sekai.PersistentDataUtility.DeleteSpecifiedFile<ImageCache>("ImageCache", FileName);
		}

		public global::UnityEngine.Texture2D ConvertToTex2D()
		{
			(int, int) sizeOfImage = GetSizeOfImage();
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(sizeOfImage.Item1, sizeOfImage.Item2);
			bool flag = texture2D.LoadImage(ImageData);
			return texture2D;
		}
	}
}
