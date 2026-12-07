using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DanceFormationCharacterIcon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon icon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText numberText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectingObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject numberObject;

		[global::UnityEngine.SerializeField]
		private bool visibleFrame;

		[global::UnityEngine.SerializeField]
		private bool visibleFormationNumber;

		private int formationNumber;

		private int cardId;

		public bool VisibleFrame
		{
			get
			{
				return visibleFrame;
			}
			set
			{
				global::Sekai.UI.CustomImage customImage = frameImage;
				visibleFrame = value;
				customImage.enabled = value;
			}
		}

		public bool VisibleFormationNumber
		{
			get
			{
				return visibleFormationNumber;
			}
			set
			{
				global::UnityEngine.GameObject gameObject = numberObject;
				visibleFormationNumber = value;
				gameObject.gameObject.SetActive(visibleFormationNumber);
			}
		}

		public bool IsSelected
		{
			get
			{
				return selectingObject.activeSelf;
			}
			set
			{
				selectingObject.SetActive(value);
				button.enabled = !value;
			}
		}

		public int CardId
		{
			get
			{
				return cardId;
			}
			set
			{
				cardId = value;
				if (value != 0)
				{
					try
					{
						MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
						if (masterCard != null)
						{
							MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
							UIPartsCharacterIcon uIPartsCharacterIcon = icon;
							if (masterGameCharacter != null)
							{
								uIPartsCharacterIcon.CharacterId = masterGameCharacter.id;
							}
							else
							{
								uIPartsCharacterIcon.CharacterId = 0;
							}
						}
						else
						{
							icon.CharacterId = 0;
						}
						return;
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
						return;
					}
				}
				icon.CharacterId = 0;
			}
		}

		public global::System.Action<global::Sekai.DanceFormationCharacterIcon> OnClick { get; set; }

		public int FormationNumber
		{
			get
			{
				return formationNumber;
			}
			set
			{
				formationNumber = value;
				numberText.text = formationNumber.ToString();
			}
		}

		public UIPartsCharacterIcon CharacterIcon => icon;

		private void OnValidate()
		{
			VisibleFrame = visibleFrame;
			VisibleFormationNumber = visibleFormationNumber;
		}

		public void Setup(int characterId, int formationNumber, global::System.Action<global::Sekai.DanceFormationCharacterIcon> onClick)
		{
			button.onClick.AddListener(OnClickIcon);
			FormationNumber = formationNumber;
			icon.CharacterId = characterId;
			OnClick = onClick;
			VisibleFormationNumber = true;
			IsSelected = false;
		}

		private void OnClickIcon()
		{
			global::CP.SystemUtility.SafeCallback(OnClick, this);
		}
	}
}
