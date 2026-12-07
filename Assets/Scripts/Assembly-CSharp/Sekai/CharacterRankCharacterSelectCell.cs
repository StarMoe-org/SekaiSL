using CP;
using UnityEngine;

namespace Sekai
{
	public class CharacterRankCharacterSelectCell : CharacterSelectCellBase
	{
		[global::UnityEngine.SerializeField]
		private ImageSize Size;

		[global::UnityEngine.SerializeField]
		private UIPartsCharacterRankBadge rank;

		private UserCharacter userCharacter;

		public override void Setup(MasterGameCharacter master, int index)
		{
			base.index = index;
			this.userCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacter(master.id);
			SetupCharacterInfo(master, ImageSize.S);
			UserCharacter userCharacter = this.userCharacter;
			rank.Setup(userCharacter.characterRank);
			canvasGroup.alpha = 0f;
		}
	}
}
