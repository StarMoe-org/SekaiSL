using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ChallengeLiveCharacterSelectDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon characterIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh characterName;

		public void Setup(int characterId)
		{
			characterIcon.Setup(characterId, UIPartsCharacterIcon.Size.L);
			characterName.text = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(characterId).FullName;
		}
	}
}
