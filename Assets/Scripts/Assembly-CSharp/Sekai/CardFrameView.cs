using System.Text;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CardFrameView : global::UnityEngine.MonoBehaviour
	{
		public enum SizeType
		{
			Undefined = -1,
			S,
			M,
			L,
			MSlim
		}

		[global::UnityEngine.SerializeField]
		private SizeType frameSizeType;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameMaskImage;

		public bool IsLargeSize => frameSizeType == SizeType.L;

		public void SetActiveFrame(bool active)
		{
			if (!(frameImage == null) && frameImage.gameObject.activeSelf != active)
			{
				frameImage.gameObject.SetActive(active);
				if (frameMaskImage != null)
				{
					frameMaskImage.enabled = active;
				}
			}
		}

		public void Refresh(MasterCard card)
		{
			RefreshFrame(card.RarityType);
		}

		public void RefreshFrame(CardRarityType rarity)
		{
			if (frameImage == null)
			{
				return;
			}
			if (rarity != CardRarityType.undefined)
			{
				if (frameSizeType != SizeType.Undefined)
				{
					global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
					if (frameSizeType == SizeType.L)
					{
						global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append("Common/Frame/");
					}
					global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append("cardFrame");
					global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append(GetSizeSuffixName(frameSizeType));
					global::System.Text.StringBuilder stringBuilder5 = stringBuilder.Append(GetFrameSuffixName(rarity));
					SizeType sizeType = frameSizeType;
					global::Sekai.UI.CustomImage customImage = frameImage;
					string text = stringBuilder.ToString();
					if (sizeType == SizeType.L)
					{
						customImage.sprite = global::UnityEngine.Resources.Load<global::UnityEngine.Sprite>(text);
					}
					else
					{
						customImage.SpriteName = text;
					}
				}
				else
				{
					SetActiveFrame(active: false);
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"無効なレアリティです 枠画像を取得できません[{CardRarityType.undefined}]");
			}
		}

		private static string GetSizeSuffixName(SizeType size)
		{
			return ((uint)size >= 4u) ? string.Empty : (size switch
			{
				SizeType.S => "_S", 
				SizeType.M => "_M", 
				SizeType.L => "_L", 
				_ => "_MSlim", 
			});
		}

		private static string GetFrameSuffixName(CardRarityType rarityType)
		{
			return ((uint)(rarityType + -1) >= 5u) ? string.Empty : (rarityType switch
			{
				CardRarityType.rarity_1 => "_1", 
				CardRarityType.rarity_2 => "_2", 
				CardRarityType.rarity_3 => "_3", 
				CardRarityType.rarity_4 => "_4", 
				_ => "_bd", 
			});
		}
	}
}
