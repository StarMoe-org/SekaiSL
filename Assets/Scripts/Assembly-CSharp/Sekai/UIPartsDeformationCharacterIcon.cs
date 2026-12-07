using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsDeformationCharacterIcon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage iconImage;

		[global::UnityEngine.SerializeField]
		private int characterId;

		public int CharacterId
		{
			get
			{
				return characterId;
			}
			set
			{
				characterId = value;
				UpdateIcon();
			}
		}

		private void Awake()
		{
			UpdateIcon();
		}

		public void Empty()
		{
			iconImage.SpriteName = "chr_ts_empty";
		}

		private void UpdateIcon()
		{
			if (characterId != 0)
			{
				bool existsInstance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.ExistsInstance;
				global::Sekai.UI.CustomImage customImage = iconImage;
				if (existsInstance)
				{
					customImage.SpriteName = $"chr_il_{(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterResourceName(characterId))}";
				}
				else
				{
					customImage.SpriteName = $"chr_il_{characterId}";
				}
			}
			else
			{
				Empty();
			}
		}
	}
}
