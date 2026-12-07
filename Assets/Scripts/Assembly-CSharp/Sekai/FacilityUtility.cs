using System;
using System.Text;
using CP;

namespace Sekai
{
	public static class FacilityUtility
	{
		private static MasterReleaseCondition[] GetReleaseCondition(string facilityType)
		{
			MasterFacility masterFacilityByType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFacilityByType(facilityType);
			MasterReleaseCondition[] array;
			if (masterFacilityByType == null)
			{
				array = null;
			}
			else
			{
				MasterReleaseCondition masterReleaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterFacilityByType.releaseConditionId);
				MasterReleaseCondition masterReleaseCondition2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(masterFacilityByType.andReleaseConditionId);
				if (masterReleaseCondition2 != null)
				{
					array = new MasterReleaseCondition[2];
					if (masterReleaseCondition != null && !(masterReleaseCondition is MasterReleaseCondition))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = masterReleaseCondition;
					if (!(masterReleaseCondition2 is MasterReleaseCondition))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = masterReleaseCondition2;
				}
				else
				{
					array = new MasterReleaseCondition[1];
					if (masterReleaseCondition != null)
					{
						if (!(masterReleaseCondition is MasterReleaseCondition))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[0] = masterReleaseCondition;
					}
					else
					{
						array[0] = masterReleaseCondition;
					}
				}
			}
			return array;
		}

		public static string GetReleaseConditionsText(string facilityType)
		{
			MasterReleaseCondition[] releaseCondition = GetReleaseCondition(facilityType);
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			if (releaseCondition.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					MasterReleaseCondition masterReleaseCondition = releaseCondition[(nint)num];
					if (masterReleaseCondition != null)
					{
						global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(masterReleaseCondition.sentence + "\n");
					}
					if (num + 1L >= releaseCondition.Length)
					{
						break;
					}
					num++;
				}
				return stringBuilder.ToString();
			}
			return stringBuilder.ToString();
		}

		public static void GenerateReleaseConditionsDialog(string facilityType)
		{
			ScreenManager.Instance.Show1ButtonDialog<ReleaseConditionsDialog>(DialogType.ReleaseConditionsDialog, null).Setup("", GetReleaseConditionsText(facilityType));
		}

		public static bool CheckReleased(string facilityType)
		{
			MasterReleaseCondition[] releaseCondition = GetReleaseCondition(facilityType);
			if (releaseCondition != null)
			{
				return CheckReleased(releaseCondition);
			}
			return false;
		}

		private static bool CheckReleased(MasterReleaseCondition[] conditions)
		{
			int num = conditions.Length;
			if (num < 1)
			{
				return num <= 0;
			}
			bool flag = num > 0;
			int num2 = 0;
			long num3 = 0L;
			int num4;
			while (true)
			{
				MasterReleaseCondition masterReleaseCondition = conditions[(nint)num3];
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetReleaseCondition(masterReleaseCondition.id) == null)
				{
					return !flag;
				}
				num4 = conditions.Length;
				if (num2 + 1 >= num4)
				{
					break;
				}
				ulong num5 = (uint)(num2 + 1);
				int num6 = num2 + 1;
				flag = num2 + 1 < num4;
				num2 = num6;
				num3 = (long)num5;
			}
			return num2 + 1 >= num4;
		}
	}
}
