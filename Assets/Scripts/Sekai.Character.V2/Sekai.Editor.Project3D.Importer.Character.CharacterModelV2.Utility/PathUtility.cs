using System;
using System.IO;
using Sekai.Editor.Project3D.Importer.Character.CharacterModelV2.Data;
using UnityEngine;

namespace Sekai.Editor.Project3D.Importer.Character.CharacterModelV2.Utility
{
	public static class PathUtility
	{
		public static string GetTextureDirectory(string fbxPath)
		{
			string[] array = fbxPath.Split('/');
			int num = array.Length;
			string text = string.Empty;
			if (num >= 3)
			{
				long num2 = 0L;
				while (true)
				{
					text = text + array[(nint)num2] + "/";
					if (num2 + 1L >= array.Length + -2)
					{
						break;
					}
					num2++;
				}
				return text + global::Sekai.Editor.Project3D.Importer.Character.CharacterModelV2.Data.FolderNameDefine.SourceImages;
			}
			global::UnityEngine.Debug.LogError("FBXのパスが短すぎます : " + fbxPath);
			return text;
		}

		public static string GetPrefabPath(string fbxPath, string prefabName)
		{
			string[] array = fbxPath.Split('/');
			if (array.Length > 2)
			{
				string text = string.Empty;
				long num = 0L;
				while (true)
				{
					text = text + array[(nint)num] + "/";
					if (num + 1L >= array.Length + -2)
					{
						break;
					}
					num++;
				}
				return text + prefabName;
			}
			global::UnityEngine.Debug.LogError("FBXのパスが短すぎます : " + fbxPath);
			return string.Empty;
		}

		public static string GetDirectory(UnityEngine.Object obj, bool adjustToUnitySplitFormat = false)
		{
			string text = ((!global::System.IO.Directory.Exists("")) ? global::System.IO.Path.GetDirectoryName("") : "");
			if (adjustToUnitySplitFormat)
			{
				return ReplaceDelimiter(text);
			}
			return text;
		}

		public static bool ValidateAssetPath(string assetPath, string validationStr)
		{
			return assetPath.Contains(validationStr);
		}

		public static string ReplaceDelimiter(string targetPath)
		{
			return targetPath.Replace("\\", "/");
		}

		public static string ConvertToAssetPath(string fullPath)
		{
			int num = fullPath.IndexOf("Assets/", global::System.StringComparison.Ordinal);
			if (num == -1)
			{
				num = fullPath.IndexOf("Assets\\", global::System.StringComparison.Ordinal);
				if (num != -1)
				{
					return fullPath.Substring(num);
				}
				return string.Empty;
			}
			return fullPath.Substring(num);
		}
	}
}
