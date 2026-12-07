using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai
{
	public class LevelUtility : global::UnityEngine.MonoBehaviour
	{
		public static int GetLvMax(string lvType)
		{
			global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterLevel>> masterLevelMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevelMap();
			if (masterLevelMap != null)
			{
				if (masterLevelMap.Values != null)
				{
					if (masterLevelMap.ContainsKey(lvType) && masterLevelMap[lvType].Values != null)
					{
						return masterLevelMap[lvType].OrderBy((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MasterLevel> t) => t.Value.level).LastOrDefault().Value.level;
					}
					object[] array = new object[1];
					string formatMessage;
					if (lvType != null)
					{
						array[0] = lvType;
						formatMessage = "MasterLevelMapがない. lvType.{0}";
					}
					else
					{
						array[0] = lvType;
						formatMessage = "MasterLevelMapがない. lvType.{0}";
					}
					global::CP.LogUtility.LogError(formatMessage, array);
					return 0;
				}
				global::CP.LogUtility.LogError("MasterLevelMapがない");
				return 0;
			}
			global::CP.LogUtility.LogError("MasterLevelMapがない");
			return 0;
		}

		public static int GetLvFromExp(string lvType, int lvMax, int exp)
		{
			int num = 0;
			while (true)
			{
				if ((lvMax & ~((int)((uint)lvMax >> 31 << 31) >> 31)) == num)
				{
					num = lvMax;
					break;
				}
				if (GetNeedsLvUpExp(lvType, num + 1) > exp)
				{
					break;
				}
				num++;
			}
			return num;
		}

		public static int GetNeedsLvUpExp(string lvType, int lv)
		{
			MasterLevel masterLevel = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel(lvType, lv);
			if (masterLevel != null)
			{
				return masterLevel.totalExp;
			}
			object[] array = new object[2] { lvType, null };
			object obj = lv;
			if (obj != null)
			{
				array[1] = obj;
				global::CP.LogUtility.LogError("MasterLevelがない. type.{0} lv.{1}", array);
				return 0;
			}
			array[1] = obj;
			global::CP.LogUtility.LogError("MasterLevelがない. type.{0} lv.{1}", array);
			return 0;
		}

		public static int GetLvFromTotalExp(string levelType, int totalExp)
		{
			return (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLevel(levelType)
				where totalExp >= x.totalExp
				select x.level).Last();
		}
	}
}
