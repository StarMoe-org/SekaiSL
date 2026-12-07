using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class ProfileRankAndStage : global::UnityEngine.MonoBehaviour
	{
		public enum Mode
		{
			CharacterRank,
			CharracgeStage
		}

		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon icon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh num;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage imageBase;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage imageCircle;

		public int CharacterId => icon.CharacterId;

		public void Setup(int value, Mode mode)
		{
			icon.ApplySerializeFieldIconSettings();
			global::Sekai.UI.CustomImage customImage = imageBase;
			global::Sekai.UI.CustomTextMesh customTextMesh;
			string value2;
			if (mode != Mode.CharacterRank)
			{
				customImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_gr);
				imageCircle.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_gr);
				customTextMesh = num;
				value2 = ((int)value).ToString();
			}
			else
			{
				customImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.rank_chr);
				imageCircle.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.rank_chr);
				customTextMesh = num;
				value2 = ((int)value).ToString();
			}
			customTextMesh.SetText(value2);
		}
	}
}
