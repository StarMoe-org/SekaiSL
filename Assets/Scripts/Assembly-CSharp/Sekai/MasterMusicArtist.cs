using System.Collections.Generic;
using System.Globalization;
using CP.Extensions;
using MessagePack;
using Sekai.Extensions;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicArtist
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("pronunciation")]
		public string pronunciation;

		public bool ContainsWord(string word, global::System.Globalization.CompareOptions options)
		{
			if (string.IsNullOrEmpty(word))
			{
				return false;
			}
			string source = name.RemoveSpace();
			string source2 = pronunciation.RemoveSpace();
			if (source.ContainsOptions(word, options))
			{
				return true;
			}
			return source2.ContainsOptions(word, options);
		}

		public global::System.Collections.Generic.IEnumerable<string> GetFilteredElementsByWord(string word, global::System.Globalization.CompareOptions options)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (!word.IsNullOrEmpty())
			{
				if (name.RemoveSpace().ContainsOptions(word, options))
				{
					list.Add(name);
				}
				if (!pronunciation.RemoveSpace().ContainsOptions(word, options))
				{
					return list;
				}
				list.Add(pronunciation);
			}
			return list;
		}
	}
}
