using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class SoloSkillTextViewGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private SkillTextView skillTextViewPrefab;

		private readonly global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.Live.SkillTextView> skillTextViewMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.Live.SkillTextView>();

		private const float THUMBNAIL_SIZE = 0.72f;

		public void Setup(global::Sekai.LiveDeckMember[] members, global::Sekai.SkillData[] skillDatas, int eventId)
		{
			if (members.Length < 1)
			{
				return;
			}
			long num = 0L;
			global::Sekai.SkillData[] array = skillDatas;
			while (true)
			{
				if ((uint)num >= (uint)members.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.LiveDeckMember member = members[(nint)num];
				if (array == null)
				{
					array = null;
				}
				else
				{
					global::Sekai.SkillData skillData = array.FirstOrDefault((global::Sekai.SkillData skill) =>
					{
						global::Sekai.LiveDeckMember liveDeckMember3 = member;
						return skill.CardId == liveDeckMember3.CardId;
					});
					if (skillData != null)
					{
						SkillTextView skillTextView = UnityEngine.Object.Instantiate(skillTextViewPrefab, transform);
						global::Sekai.LiveDeckMember liveDeckMember = member;
						global::Sekai.UserCard userCard = liveDeckMember.UserCard;
						if (userCard == null)
						{
							throw new global::System.NullReferenceException();
						}
						skillTextView.Setup(liveDeckMember.CardId, liveDeckMember.FormationIndex, liveDeckMember.IsIllustNormal, 0, userCard.userId.ToString(), skillData, eventId);
						global::Sekai.LiveDeckMember liveDeckMember2 = member;
						skillTextViewMap.Add(liveDeckMember2.CardId, skillTextView);
						array = skillDatas;
					}
				}
				if (num + 1L >= members.Length)
				{
					break;
				}
				num++;
			}
		}

		public void Load()
		{
			foreach (SkillTextView value in skillTextViewMap.Values)
			{
				global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(value.CardId);
				global::UnityEngine.Texture2D texture2D = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetCharacterThumbnailName(), global::Sekai.AssetBundleNames.GetCardAssetBundleName(masterCard.assetbundleName, !value.IsNormalIllust));
				value.SetThumbnail(global::UnityEngine.Sprite.Create(texture2D, new global::UnityEngine.Rect(0f, 0f, texture2D.width, texture2D.height), new global::UnityEngine.Vector2
				{
					x = 0.5f,
					y = 0.5f
				}), masterCard.RarityType, 0.72f);
				if (value.ReferenceSkillTargetCardId.HasValue)
				{
					global::Sekai.MasterCard masterCard2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(value.ReferenceSkillTargetCardId.Value);
					global::UnityEngine.Texture2D texture2D2 = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetCharacterThumbnailName(), global::Sekai.AssetBundleNames.GetCardAssetBundleName(masterCard2.assetbundleName, !value.IsReferenceSkillTargetIllustNormal.Value));
					global::UnityEngine.Sprite sprite = global::UnityEngine.Sprite.Create(texture2D2, new global::UnityEngine.Rect(0f, 0f, texture2D2.width, texture2D2.height), new global::UnityEngine.Vector2
					{
						x = 0.5f,
						y = 0.5f
					});
					global::Sekai.MasterCard masterCard3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(value.ReferenceSkillTargetCardIdForEncore.Value);
					global::UnityEngine.Texture2D texture2D3 = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetCharacterThumbnailName(), global::Sekai.AssetBundleNames.GetCardAssetBundleName(masterCard3.assetbundleName, !value.IsReferenceSkillTargetIllustNormalForEncore.Value));
					value.SetReferenceThumbnail(sprite, global::UnityEngine.Sprite.Create(texture2D3, new global::UnityEngine.Rect(0f, 0f, texture2D3.width, texture2D3.height), new global::UnityEngine.Vector2
					{
						x = 0.5f,
						y = 0.5f
					}), masterCard2.RarityType, 0.72f);
				}
			}
		}

		public void Execute(int index, LiveScore score, bool isEncore = false)
		{
			if (skillTextViewMap.ContainsKey(index))
			{
				skillTextViewMap[index].Execute(score, isEncore);
			}
			else
			{
				global::UnityEngine.Debug.LogError($"cardId: {index} のスキル情報が登録されていません");
			}
		}

		public void Clear()
		{
			foreach (SkillTextView value in skillTextViewMap.Values)
			{
				value.Clear();
			}
		}

		public void Dispose()
		{
			skillTextViewMap.Clear();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(global::Sekai.AssetBundleNames.GetCharacterThumbnailName());
		}
	}
}
