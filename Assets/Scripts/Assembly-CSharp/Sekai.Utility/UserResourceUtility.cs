using System.Collections.Generic;
using CP;
using Sekai.Constants;

namespace Sekai.Utility
{
	public static class UserResourceUtility
	{
		public static bool IsCountNumResource(global::Sekai.Constants.ResourceType resourceType)
		{
			if ((uint)resourceType <= 41u)
			{
				return ((2199023299783uL >> (int)resourceType) & 1L) != 0L;
			}
			return false;
		}

		public static bool IsJewel(global::Sekai.Constants.ResourceType resourceType)
		{
			if (resourceType == global::Sekai.Constants.ResourceType.jewel)
			{
				return true;
			}
			return resourceType == global::Sekai.Constants.ResourceType.paid_jewel;
		}

		public static global::Sekai.UserResource[] DistinctBySameCostume(global::Sekai.UserResource[] userResources)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			global::System.Collections.Generic.List<(string, string, int, string)> list2 = new global::System.Collections.Generic.List<(string, string, int, string)>();
			if (userResources.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.UserResource userResource = userResources[(nint)num];
					if (userResource.ResourceType == global::Sekai.Constants.ResourceType.costume_3d)
					{
						global::Sekai.MasterCostume3D masterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(userResource.resourceId);
						if (masterCostume3D.CostumePartType != global::Sekai.CostumePartType.hair)
						{
							global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCostume3D.characterId);
							int colorId = masterCostume3D.colorId;
							string name = masterCostume3D.name;
							string partType = masterCostume3D.partType;
							string gender = masterGameCharacter.gender;
							(string, string, int, string) tuple = default;
							(string, string, int, string) checkValue = (name, partType, colorId, gender);
							if (!list2.Any(((string, string, int, string) one) =>
							{
								string item = checkValue.Item1;
								if (one.Item1 == item)
								{
									string item2 = checkValue.Item2;
									if (!(one.Item2 == item2))
									{
										return false;
									}
									int item3 = checkValue.Item3;
									if (one.Item3 != item3)
									{
										return false;
									}
									string item4 = checkValue.Item4;
									if (!(one.Item4 == item4))
									{
										if (!(one.Item4 == "female") && !(one.Item4 == "secret"))
										{
											return false;
										}
										if (checkValue.Item4 == "female")
										{
											return true;
										}
										return checkValue.Item4 == "secret";
									}
									return true;
								}
								return false;
							}))
							{
								list.Add(userResource);
								list2.Add(checkValue);
							}
							goto IL_01fa;
						}
					}
					list.Add(userResource);
					IL_01fa:
					if (num2 + 1 >= userResources.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		public static global::Sekai.UserResource CreateSideStoryReleaseTicketUserResource()
		{
			return new global::Sekai.UserResource(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("card_episode_release_ticket_material_id"), global::Sekai.Constants.ResourceType.material, 1, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("card_episode_release_cost_quantity"));
		}

		public static bool IsMysekaiResource(global::Sekai.Constants.ResourceType resourceType)
		{
			return (uint)(resourceType + -39) < 6u;
		}

		public static string GetResourceName(global::Sekai.UserResource userResource)
		{
			return ResourceBoxUtility.GetResourceName(userResource.resourceId, userResource.ResourceType);
		}
	}
}
