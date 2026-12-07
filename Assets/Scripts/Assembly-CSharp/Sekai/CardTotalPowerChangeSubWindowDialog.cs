using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CardTotalPowerChangeSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon balloon;

		[global::UnityEngine.SerializeField]
		private UIPartsCardThumbnail cardThumbnail;

		[global::UnityEngine.SerializeField]
		private UIPartsNumberChanger totalPowerNumberChanger;

		public void Setup(CardThumbnailViewDataBase viewData, int beforeTotalPower, int afterTotalPower)
		{
			CardThumbnailViewDataBase cardThumbnailViewDataBase = viewData;
			object[] array;
			string formatMessage;
			if (cardThumbnailViewDataBase.UserCard != null)
			{
				if (cardThumbnailViewDataBase.MasterCard != null)
				{
					balloon.Initialize();
					cardThumbnail.Setup(viewData, (CardThumbnailViewDataBase _) =>
					{
						object[] array2 = new object[2];
						string prefix = viewData.MasterCard.prefix;
						if (prefix != null && !(prefix is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array2[0] = prefix;
						string fullName = viewData.MasterCharacter.FullName;
						if (fullName != null && !(fullName is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array2[1] = fullName;
						string format = WordingManager.GetFormat("WORD_CARD_NAME_FORMAT", array2);
						balloon.Setup(format);
					}, (CardThumbnailViewDataBase _) =>
					{
						cardThumbnail.SetEnableLongPress(isEnable: false);
					});
					cardThumbnail.Interactable = true;
					totalPowerNumberChanger.SetUpChangeAfterColorFormat(beforeTotalPower, afterTotalPower);
					return;
				}
				array = new object[1];
				object obj = viewData.CardId;
				if (obj != null)
				{
					if (!(obj is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj;
					formatMessage = "MasterCardない. cardId.{0}";
				}
				else
				{
					array[0] = obj;
					formatMessage = "MasterCardない. cardId.{0}";
				}
			}
			else
			{
				array = new object[1];
				object obj3 = viewData.CardId;
				if (obj3 != null)
				{
					if (!(obj3 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj3;
					formatMessage = "UserCardない. cardId.{0}";
				}
				else
				{
					array[0] = obj3;
					formatMessage = "UserCardない. cardId.{0}";
				}
			}
			global::CP.LogUtility.LogError(formatMessage, array);
			return;
		}

		public void SetEnableThumbnailLongTap(bool enable)
		{
			cardThumbnail.SetEnableLongPress(enable);
		}
	}
}
