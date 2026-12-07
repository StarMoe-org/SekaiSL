using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsCharacterRankBadge : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh number;

		[global::UnityEngine.SerializeField]
		private UIPartsDeformationCharacterIcon characterIcon;

		public void Setup(int characterRank)
		{
			number.SetText(((int)characterRank).ToString());
			if (characterIcon != null)
			{
				characterIcon.gameObject.SetActive(value: false);
			}
		}

		public void Setup(int characterRank, int characterId, bool isAnimation = false)
		{
			number.SetText(((int)characterRank).ToString());
			if (isAnimation)
			{
				number.transform.localScale = new global::UnityEngine.Vector3
				{
					x = 1.25f,
					y = 1.25f,
					z = 1.25f
				};
				global::DG.Tweening.Tweener tweener = number.transform.DOScale(global::UnityEngine.Vector3.one, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack);
			}
			if (characterIcon != null)
			{
				characterIcon.gameObject.SetActive(value: true);
				characterIcon.CharacterId = characterId;
			}
		}
	}
}
