using UnityEngine;

namespace Sekai
{
	public class CharacterFilterDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private CharacterFilterContent filterContent;

		public void Setup(int[] enableCharacterIds, int[] fixedCharacterIds = null, bool isOtherChecked = true)
		{
			filterContent.Setup(enableCharacterIds, fixedCharacterIds, isOtherChecked);
		}

		public void HideUnit()
		{
			filterContent.HideUnit();
		}

		public int[] GetCheckedIds()
		{
			return filterContent.GetCheckedIds();
		}

		public bool GetOtherChecked()
		{
			return filterContent.GetOtherChecked();
		}
	}
}
