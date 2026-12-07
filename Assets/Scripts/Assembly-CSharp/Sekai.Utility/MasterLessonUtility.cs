using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai.Utility
{
	public static class MasterLessonUtility
	{
		public static global::System.Collections.Generic.Dictionary<int, int> GetCostQuantityTable(global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterLessonCost> masterLessonCostList)
		{
			global::System.Collections.Generic.Dictionary<int, int> dictionary = new global::System.Collections.Generic.Dictionary<int, int>();
			using global::System.Collections.Generic.IEnumerator<global::Sekai.MasterLessonCost> enumerator = masterLessonCostList.GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext())
			{
				global::Sekai.MasterLessonCost current = enumerator.Current;
				int quantity = current.quantity;
				dictionary.Add(current.id, quantity + num);
				num = quantity + num;
			}
			return dictionary;
		}

		public static global::System.Collections.Generic.IEnumerable<int> GetMasterLessonCostIds(global::System.Collections.Generic.IReadOnlyDictionary<int, int> costQuantityTable, int value)
		{
			return from x in costQuantityTable
				where value >= x.Value
				select x.Key;
		}

		public static int GetMasterLessonCostCount(global::System.Collections.Generic.IReadOnlyDictionary<int, int> costQuantityTable, int value)
		{
			return costQuantityTable.Count((global::System.Collections.Generic.KeyValuePair<int, int> x) => value >= x.Value);
		}

		public static int GetMaxCostCount(global::System.Collections.Generic.IReadOnlyDictionary<int, int> costQuantityTable, int value)
		{
			return costQuantityTable.Count((global::System.Collections.Generic.KeyValuePair<int, int> x) => value >= x.Value);
		}

		public static int GetIncrementCostQuantity(global::System.Collections.Generic.IReadOnlyDictionary<int, int> costQuantityTable, int value)
		{
			global::System.Linq.IOrderedEnumerable<int> source = from x in costQuantityTable.Values
				where value < x
				orderby x
				select x;
			if (source.Any())
			{
				return source.FirstOrDefault();
			}
			return costQuantityTable.LastOrDefault().Value;
		}

		public static int GetDecrementCostQuantity(global::System.Collections.Generic.IReadOnlyDictionary<int, int> costQuantityTable, int value)
		{
			global::System.Linq.IOrderedEnumerable<int> source = from x in costQuantityTable.Values
				where value > x
				orderby x descending
				select x;
			if (source.Any())
			{
				return source.FirstOrDefault();
			}
			return 0;
		}

		public static int GetTotalCost(global::System.Collections.Generic.IReadOnlyDictionary<int, int> costQuantityTable, int count)
		{
			return costQuantityTable.Take(count).LastOrDefault().Value;
		}

		public static int GetNearestCost(global::System.Collections.Generic.IReadOnlyDictionary<int, int> costQuantityTable, int value)
		{
			if (value >= 1)
			{
				return costQuantityTable.Select((global::System.Collections.Generic.KeyValuePair<int, int> x) => x.Value).Nearest(value);
			}
			return 0;
		}

		public static string GetConfirmationText(global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.IEnumerable<global::Sekai.MasterLessonCost>> costDictionary, global::System.Collections.Generic.IReadOnlyList<int> selectedCostIds)
		{
			global::System.Collections.Generic.Dictionary<string, int> dictionary = new global::System.Collections.Generic.Dictionary<string, int>();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.IEnumerable<global::Sekai.MasterLessonCost>> item in costDictionary)
			{
				int num = global::System.Linq.Enumerable.Count(predicate: (global::Sekai.MasterLessonCost x) => selectedCostIds.Any((int y) => x.id == y), source: item.Value);
				if (num >= 1)
				{
					global::Sekai.MasterLessonCost masterLessonCost = item.Value.FirstOrDefault();
					dictionary.Add(ResourceBoxUtility.GetResourceName(masterLessonCost.resourceId, masterLessonCost.ResourceType), masterLessonCost.quantity * num);
				}
			}
			string text = string.Empty;
			foreach (var item2 in dictionary.Select((global::System.Collections.Generic.KeyValuePair<string, int> pair, int index) => new { pair, index }))
			{
				text += string.Format(arg0: item2.pair.Key, format: global::Sekai.WordingManager.Get("MSG_MASTER_LESSON_EXECUTE_CONFIRMATION_ITEM"), arg1: item2.pair.Value, arg2: "#ff55AA");
				if (item2.index < dictionary.Count + -1)
				{
					text += global::Sekai.WordingManager.Get("WORD_COMMA");
				}
			}
			return string.Format(global::Sekai.WordingManager.Get("MSG_MASTER_LESSON_EXECUTE_CONFIRMATION"), text);
		}
	}
}
