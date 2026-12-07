using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Text;

namespace Sekai
{
	public static class AreaItemUtility
	{
		public static MasterAreaItemLevel GetMultiUnitEffectLevel(int areaItemId, int level)
		{
			return global::System.Array.Find(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaItemLevels(areaItemId, level), (MasterAreaItemLevel x) => x.targetUnit == "multi_unit");
		}

		public unsafe static string CombineAreaItemSentence(global::System.Collections.Generic.IEnumerable<global::Sekai.MasterAreaItemLevel> levels)
		{
			global::Cysharp.Text.Utf16ValueStringBuilder utf16ValueStringBuilder = default;
			if (levels != null)
			{
				global::System.Collections.Generic.IEnumerable<string> enumerable = from x in levels
					where x != null && !string.IsNullOrEmpty(x.sentence)
					orderby (x.targetUnit == "multi_unit") ? 1 : 0
					select x.sentence;
				utf16ValueStringBuilder = global::Cysharp.Text.ZString.CreateStringBuilder();
				try
				{
					foreach (string item in enumerable)
					{
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
						global::System.ReadOnlySpan<char> value = ((item != null) ? global::System.MemoryExtensions.AsSpan(item, 0, item.Length) : default(global::System.ReadOnlySpan<char>));
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
						utf16ValueStringBuilder.Append(value);
					}
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
					return utf16ValueStringBuilder.ToString();
				}
				finally
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
					utf16ValueStringBuilder.Dispose();
				}
			}
			return string.Empty;
		}
	}
}
