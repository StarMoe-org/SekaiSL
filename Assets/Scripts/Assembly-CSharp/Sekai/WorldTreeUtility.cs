using System;
using System.Linq;
using UnityEngine;

namespace Sekai
{
	public static class WorldTreeUtility
	{
		public static MasterAreaSpiritWorldTreeReactionLottery GetRandomLottery(MasterAreaSpiritWorldTree masterTree)
		{
			MasterAreaSpiritWorldTreeReactionLottery[] areaSpiritWorldTreeReactionLotteries = masterTree.areaSpiritWorldTreeReactionLotteries;
			float num = UnityEngine.Random.Range(0f, areaSpiritWorldTreeReactionLotteries.Sum((MasterAreaSpiritWorldTreeReactionLottery lottery) => lottery.weight));
			int num2 = areaSpiritWorldTreeReactionLotteries.Length;
			MasterAreaSpiritWorldTreeReactionLottery masterAreaSpiritWorldTreeReactionLottery;
			if (num2 >= 1)
			{
				int num3 = 0;
				long num4 = 0L;
				float num5 = 0f;
				while (true)
				{
					if (num2 == num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					masterAreaSpiritWorldTreeReactionLottery = areaSpiritWorldTreeReactionLotteries[(nint)num4];
					float weight = masterAreaSpiritWorldTreeReactionLottery.weight;
					if (num5 + weight > num)
					{
						break;
					}
					if (num2 != num3 + 1)
					{
						num4 = (uint)(num3 + 1);
						num3++;
						num5 += weight;
						continue;
					}
					masterAreaSpiritWorldTreeReactionLottery = null;
					break;
				}
			}
			else
			{
				masterAreaSpiritWorldTreeReactionLottery = null;
			}
			return masterAreaSpiritWorldTreeReactionLottery;
		}
	}
}
