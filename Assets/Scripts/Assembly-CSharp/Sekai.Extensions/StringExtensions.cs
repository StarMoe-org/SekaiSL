using System.Globalization;
using System.IO;
using System.Text;

namespace Sekai.Extensions
{
	public static class StringExtensions
	{
		public static string AddBreakLine(this string self, int count = 1)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(self);
			if (count >= 1)
			{
				int num = count;
				while (true)
				{
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.AppendLine();
					if (num == 1)
					{
						break;
					}
					num += -1;
				}
				return stringBuilder.ToString();
			}
			return stringBuilder.ToString();
		}

		public static string TrimStartLine(this string self)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			global::System.IO.StringReader stringReader = new global::System.IO.StringReader(self);
			while (true)
			{
				string text = stringReader.ReadLine();
				if (text == null)
				{
					break;
				}
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(text.TrimStart());
				global::System.Text.StringBuilder stringBuilder3 = stringBuilder.AppendLine();
			}
			return stringBuilder.ToString();
		}

		public static bool ContainsOptions(this string source, string value, global::System.Globalization.CompareOptions options = global::System.Globalization.CompareOptions.Ordinal)
		{
			if (source.IsNullOrEmpty())
			{
				return false;
			}
			return (uint)global::System.Globalization.CultureInfo.CurrentCulture.CompareInfo.IndexOf(source, value, options) >> 31 == 0;
		}

		public static string EllipsisUnder(this string message, int limitCount)
		{
			string text = message.Remove(limitCount, message.Length - limitCount);
			return message + global::Sekai.WordingManager.Get("WORD_THREE_POINT_LEADER");
		}
	}
}
