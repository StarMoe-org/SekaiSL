using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;

namespace Sekai
{
	public static class BlockListUtility
	{
		public static global::System.Collections.Generic.List<global::Sekai.BlockUserViewData> CreateBlockUserDataList()
		{
			global::System.Collections.Generic.List<global::Sekai.UserBlockData> userBlockList = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserBlockList;
			global::System.Collections.Generic.List<global::Sekai.BlockUserViewData> list;
			if (userBlockList.IsNullOrEmpty())
			{
				list = new global::System.Collections.Generic.List<global::Sekai.BlockUserViewData>();
			}
			else
			{
				list = new global::System.Collections.Generic.List<global::Sekai.BlockUserViewData>(userBlockList.Count);
				if (userBlockList.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						list.Add(new BlockUserViewData(userBlockList[num]));
						if (num + 1 >= userBlockList.Count)
						{
							break;
						}
						num++;
					}
				}
			}
			return list.OrderBy((BlockUserViewData v) => v.Name).ToList();
		}
	}
}
