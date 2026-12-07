using System;

namespace UnityEngine.Rendering
{
	public class DocumentationInfo
	{
		private const string fallbackVersion = "13.1";

		private const string url = "https://docs.unity3d.com/Packages/{0}@{1}/manual/{2}.html{3}";

		public static string version => "13.1";

		public static string GetPageLink(string packageName, string pageName)
		{
			object[] array = new object[4] { packageName, null, null, null };
			if ("13.1" != null && !("13.1" is object))
			{
				throw new global::System.ArrayTypeMismatchException();
			}
			array[1] = "13.1";
			array[2] = pageName;
			string text;
			if ("" != null)
			{
				if (!("" is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				text = "";
			}
			else
			{
				text = null;
			}
			array[3] = text;
			return string.Format("https://docs.unity3d.com/Packages/{0}@{1}/manual/{2}.html{3}", array);
		}

		public static string GetPageLink(string packageName, string pageName, string pageHash)
		{
			object[] array = new object[4] { packageName, null, null, null };
			if ("13.1" != null && !("13.1" is object))
			{
				throw new global::System.ArrayTypeMismatchException();
			}
			array[1] = "13.1";
			array[2] = pageName;
			if (pageHash != null)
			{
				array[3] = pageHash;
				return string.Format("https://docs.unity3d.com/Packages/{0}@{1}/manual/{2}.html{3}", array);
			}
			array[3] = pageHash;
			return string.Format("https://docs.unity3d.com/Packages/{0}@{1}/manual/{2}.html{3}", array);
		}
	}
}
