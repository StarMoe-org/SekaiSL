using System;
using System.Collections.Generic;
using CP;

using Sekai.ApiData;
using UnityEngine.SocialPlatforms;

namespace Sekai
{
	public static class GoogleAchievementUtility
	{
		public static void ReportAchievementsByUserRank()
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "GoogleAchievement: ReportAchievementsByUserRank start.");
			{
				global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "GoogleAchievement: [return] not authenticated. skip.");
			}
		}
	}
}
