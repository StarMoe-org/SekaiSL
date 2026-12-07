using CP;
using UnityEngine;

namespace Sekai
{
	public class ChallengeLiveUnlockSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon characterIcon;

		public void Setup(int characterId, bool unlockSupportMember)
		{
			characterIcon.Setup(characterId, UIPartsCharacterIcon.Size.L);
			string fullName = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(characterId).FullName;
			messageBodyText.SetWordingText((!unlockSupportMember) ? "MSG_CHALLENGE_LIVE_UNLOCK" : "MSG_CHALLENGE_LIVE_SUPPORT_MEMBER_UNLOCK", new object[1] { fullName });
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_REWARD_DIALOG_OPEN");
		}
	}
}
