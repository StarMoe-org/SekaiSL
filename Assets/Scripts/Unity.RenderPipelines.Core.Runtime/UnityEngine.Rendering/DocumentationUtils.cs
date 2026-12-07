using System;
using System.Linq;
using System.Reflection;

namespace UnityEngine.Rendering
{
	public static class DocumentationUtils
	{
		public static string GetHelpURL<TEnum>(TEnum mask = default(TEnum)) where TEnum : struct, global::System.IConvertible
		{
			object obj = mask.GetType().GetCustomAttributes(typeof(global::UnityEngine.HelpURLAttribute), inherit: false).FirstOrDefault();
			if (obj != null)
			{
				if (!(obj is global::UnityEngine.HelpURLAttribute))
				{
					throw new global::System.InvalidCastException();
				}
				return $"{(obj as global::UnityEngine.HelpURLAttribute).URL}#{mask}";
			}
			return string.Empty;
		}

		public static bool TryGetHelpURL(global::System.Type type, out string url)
		{
			global::UnityEngine.HelpURLAttribute customAttribute = type.GetCustomAttribute<global::UnityEngine.HelpURLAttribute>(inherit: false);
			url = customAttribute?.URL;
			return customAttribute != null;
		}
	}
}
