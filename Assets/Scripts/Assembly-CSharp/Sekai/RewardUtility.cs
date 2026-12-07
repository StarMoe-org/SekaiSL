using System.Collections.Generic;
using CP;
using Sekai.Utility;

namespace Sekai
{
	public static class RewardUtility
	{
		public static string GetDialogRewardMessage(global::System.Collections.Generic.List<global::Sekai.UserResource> resources, int startIndex, int endIndex)
		{
			string text = string.Empty;
			if (startIndex < endIndex)
			{
				int num = startIndex;
				while (true)
				{
					string text2 = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resources[num]);
					string resourceType = resources[num].resourceType;
					uint num2 = _003CPrivateImplementationDetails_003E.ComputeStringHash(resourceType);
					string text3;
					string text4;
					if (num2 <= 1747941547)
					{
						if (num2 != 615530015)
						{
							if (num2 != 621594317)
							{
								if (num2 != 1747941547)
								{
									text += $"{text2} ×{resources[num].quantity}\n";
									goto IL_0509;
								}
								text3 = "bonds_honor_word";
							}
							else
							{
								text3 = "costume_3d";
							}
							goto IL_0347;
						}
						if (resourceType == "challenge_slot")
						{
							text2 = WordingManager.Get("WORD_CHALLENGE_LIVE_SLOT");
							text4 = "+1\n";
							text = text + text2 + text4;
							goto IL_0509;
						}
					}
					else if (num2 <= 2544534927u)
					{
						if (num2 == 2284280159u)
						{
							text3 = "card";
							goto IL_0347;
						}
						if (num2 == 2544534927u && resourceType == "character_rank_exp")
						{
							MasterGameCharacter masterGameCharacter = CharacterUtility.GetMasterGameCharacter(resources[num].resourceId);
							text += string.Format("{0} ×{1}\n", WordingManager.GetFormat("WORD_CHARACTER_RANK_EXP_NAME", masterGameCharacter.givenName), resources[num].quantity);
							goto IL_0509;
						}
					}
					else if (num2 != 2788017830u)
					{
						if (num2 == 3525971074u)
						{
							text3 = "bonds_honor";
							goto IL_0347;
						}
					}
					else if (resourceType == "live_point")
					{
						int num3 = ((!global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasPurchasedAnyColorfulPass()) ? 1 : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterColorfulPass(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ColorfulPass.colorfulPassId).livePointMultiple);
						text += $"{text2} ×{resources[num].quantity * num3}\n";
						goto IL_0509;
					}
					text += $"{text2} ×{resources[num].quantity}\n";
					IL_0509:
					if (endIndex == num + 1)
					{
						break;
					}
					num++;
					continue;
					IL_0347:
					if (!(resourceType == text3))
					{
						text += $"{text2} ×{resources[num].quantity}\n";
						goto IL_0509;
					}
					text4 = "\n";
					text = text + text2 + text4;
					goto IL_0509;
				}
			}
			return text;
		}
	}
}
