using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai.Extensions.Mixin
{
	public static class CharacterRankExtentions
	{
		public struct Setting
		{
			public int Number { get; set; }

			public bool IsCheckDisplay { get; set; }
		}

		public static int CharacterRankBadgeSum(this CharacterRankMixin self)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.MasterGameCharacter> ie = from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList()
				where x.UnitType != global::Sekai.UnitType.none
				select x;
			int count = 0;
			
			ie.ForEach((global::Sekai.MasterGameCharacter character) =>
			{
				
			});
			return count;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<int> CharacterRankBadgeSumAsync(this CharacterRankMixin self, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			int count = default;
			try
			{
				count = 0;
				global::System.Collections.Generic.IEnumerable<global::Sekai.MasterGameCharacter> enumerable = from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList()
					where x.UnitType != global::Sekai.UnitType.none
					select x;
				int interval = 0;
				
				foreach (global::Sekai.MasterGameCharacter item2 in enumerable)
				{
					
					int num = interval;
					interval = num + 1;
					if (num + 1 >= 3)
					{
						await global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			return count;
		}

		public static global::Sekai.ReadHistoryData LoadReadHistory(this CharacterRankMixin self)
		{
			return global::Sekai.ReadHistoryData.LoadFromStorage();
		}

		public static bool CheckHistory(this CharacterRankMixin self, global::Sekai.ReadHistoryData historyData, Setting setting)
		{
			global::Sekai.CharacterRankBadgeSetting characterRankBadge = historyData.CharacterRankBadge;
			int badgeSum = characterRankBadge.BadgeSum;
			if ((setting.IsCheckDisplay ? 1uL : 0uL) << 32 == 0L)
			{
				return (badgeSum < setting.Number) | ((setting.IsCheckDisplay ? 1uL : 0uL) << 32 != 0L);
			}
			if (badgeSum < setting.Number)
			{
				return (badgeSum < setting.Number) | ((setting.IsCheckDisplay ? 1uL : 0uL) << 32 != 0L);
			}
			return characterRankBadge.IsDisplay;
		}

		public static void SaveHistory(this CharacterRankMixin self, global::Sekai.ReadHistoryData historyData, Setting setting)
		{
			global::Sekai.CharacterRankBadgeSetting characterRankBadge = historyData.CharacterRankBadge;
			int badgeSum = characterRankBadge.BadgeSum;
			characterRankBadge.BadgeSum = setting.Number;
			characterRankBadge.IsDisplay = badgeSum < setting.Number;
			global::Sekai.ReadHistoryData.SaveToStorage(historyData);
		}

		public static global::Sekai.ReadHistoryData AlreadyReadHistory(this CharacterRankMixin self, global::Sekai.ReadHistoryData historyData)
		{
			int number = self.CharacterRankBadgeSum();
			if (((CharacterRankMixin)null).CheckHistory(historyData, new Setting
			{
				Number = number,
				IsCheckDisplay = true
			}))
			{
				((CharacterRankMixin)null).SaveHistory(historyData, new Setting
				{
					Number = number,
					IsCheckDisplay = true
				});
			}
			return global::Sekai.ReadHistoryData.LoadFromStorage();
		}
	}
}
