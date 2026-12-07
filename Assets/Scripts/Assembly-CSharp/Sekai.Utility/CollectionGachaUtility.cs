using System;
using System.Collections.Generic;
using CP;
using Sekai.CustomProfile;

namespace Sekai.Utility
{
	public static class CollectionGachaUtility
	{
		public static global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha FindMasterCustomProfileCollectionGachaById(int id)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha> customProfileCollectionGacha = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileCollectionGacha;
			if (customProfileCollectionGacha.ContainsKey(id))
			{
				return customProfileCollectionGacha[id];
			}
			return null;
		}

		public static global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha> FindMasterCustomProfileCollectionGachasByDate(long checkAt)
		{
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha> list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha>();
			foreach (global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha value in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileCollectionGacha.Values)
			{
				long endAt = value.endAt;
				if (endAt == 0L)
				{
					if (!global::Sekai.TimeUtility.IsPassedTime(checkAt, value.startAt))
					{
						continue;
					}
					endAt = value.endAt;
				}
				if (global::Sekai.TimeUtility.IsWithinTime(checkAt, value.startAt, endAt))
				{
					list.Add(value);
				}
			}
			return list;
		}

		public static global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail FindMasterCustomProfileCollectionGachaDetailById(int id)
		{
			global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail masterCustomProfileCollectionGachaDetail;
			using (global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha>.ValueCollection.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileCollectionGacha.Values.GetEnumerator())
			{
				while (true)
				{
					IL_003c:
					if (!enumerator.MoveNext())
					{
						masterCustomProfileCollectionGachaDetail = null;
						break;
					}
					global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail[] customProfileGachaDetails = enumerator.Current.customProfileGachaDetails;
					int num = customProfileGachaDetails.Length;
					if (num < 1)
					{
						continue;
					}
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						masterCustomProfileCollectionGachaDetail = customProfileGachaDetails[(nint)num3];
						if (masterCustomProfileCollectionGachaDetail.id == id)
						{
							break;
						}
						if (num == num2 + 1)
						{
							goto IL_003c;
						}
						num3 = (uint)(num2 + 1);
						num2++;
					}
					break;
				}
			}
			return masterCustomProfileCollectionGachaDetail;
		}

		public static global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail[] FindMasterCustomProfileCollectionGachaDetailByGachaId(int gachaId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha> customProfileCollectionGacha = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileCollectionGacha;
			if (customProfileCollectionGacha.ContainsKey(gachaId))
			{
				return customProfileCollectionGacha[gachaId].customProfileGachaDetails;
			}
			return null;
		}

		public static global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior FindMasterCustomProfileCollectionGachaBehaviourById(int id)
		{
			global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior masterCustomProfileCollectionGachaBehavior;
			using (global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha>.ValueCollection.Enumerator enumerator = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileCollectionGacha.Values.GetEnumerator())
			{
				while (true)
				{
					IL_003c:
					if (!enumerator.MoveNext())
					{
						masterCustomProfileCollectionGachaBehavior = null;
						break;
					}
					global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior[] customProfileGachaBehaviors = enumerator.Current.customProfileGachaBehaviors;
					int num = customProfileGachaBehaviors.Length;
					if (num < 1)
					{
						continue;
					}
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if (num == num2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						masterCustomProfileCollectionGachaBehavior = customProfileGachaBehaviors[(nint)num3];
						if (masterCustomProfileCollectionGachaBehavior.id == id)
						{
							break;
						}
						if (num == num2 + 1)
						{
							goto IL_003c;
						}
						num3 = (uint)(num2 + 1);
						num2++;
					}
					break;
				}
			}
			return masterCustomProfileCollectionGachaBehavior;
		}

		public static global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior[] FindMasterCustomProfileCollectionGachaBehaviourByGachaId(int gachaId)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha> customProfileCollectionGacha = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileCollectionGacha;
			if (customProfileCollectionGacha.ContainsKey(gachaId))
			{
				return customProfileCollectionGacha[gachaId].customProfileGachaBehaviors;
			}
			return null;
		}

		public static int CalcTotalWeight(global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail[] details, int gachaId)
		{
			int num = details.Length;
			int num4;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				num4 = 0;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail masterCustomProfileCollectionGachaDetail = details[(nint)num3];
					if (masterCustomProfileCollectionGachaDetail.customProfileGachaId == gachaId)
					{
						num4 = masterCustomProfileCollectionGachaDetail.weight + num4;
					}
					if (num == num2 + 1)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				num4 = 0;
			}
			return num4;
		}

		public static float CalcGachaPickRate(int totalWeight, int weight)
		{
			return (float)weight / (float)totalWeight * 100f;
		}
	}
}
