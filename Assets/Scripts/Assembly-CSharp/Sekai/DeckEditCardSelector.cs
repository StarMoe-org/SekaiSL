using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class DeckEditCardSelector : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private DeckEditCardSelectDialog selectDialog;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		private bool isFirstOpen = true;

		private IDeckEditCardSelectViewModel dialogData;

		public bool IsInitialized { get; private set; }

		public void Initialize()
		{
			isFirstOpen = true;
			IsInitialized = true;
		}

		private void Awake()
		{
			if (selectDialog != null && selectDialog.gameObject.activeSelf)
			{
				selectDialog.gameObject.SetActive(value: false);
			}
		}

		public void Open(IDeckEditCardSelectViewModel data)
		{
			dialogData = data;
			selectDialog.Wakeup();
			selectDialog.Initialize(string.Empty, OnCloseSelectDialog, allowCloseExternal: true);
			selectDialog.Open();
			selectDialog.SetData(dialogData);
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateUserCard += OnUpdateUserCard;
			DeckEditCardSelectDialog deckEditCardSelectDialog = selectDialog;
			if (isFirstOpen)
			{
				deckEditCardSelectDialog.Setup();
				isFirstOpen = false;
			}
			else
			{
				deckEditCardSelectDialog.SetupContinue();
			}
		}

		private void OnUpdateUserCard()
		{
			if (selectDialog.CurrentState != DialogState.Show)
			{
				return;
			}
			try
			{
				if (dialogData.Data.ExistsMasterCard)
				{
					UserCard userCard = CardUtility.GetUserCard(dialogData.Data.MasterCard);
					dialogData.Data.UpdateUserCard(userCard);
				}
				IDeckEditCardSelectViewModel deckEditCardSelectViewModel = dialogData;
				int num = 0;
				long num2 = 0L;
				while (num < deckEditCardSelectViewModel.MemberDataArray.Length)
				{
					CardDeckCutOutViewDataBase cardDeckCutOutViewDataBase = dialogData.MemberDataArray[(nint)num2];
					if (cardDeckCutOutViewDataBase.CardId != 0)
					{
						MasterCard masterCard = cardDeckCutOutViewDataBase.MasterCard;
						if (masterCard != null)
						{
							cardDeckCutOutViewDataBase.UpdateUserCard(CardUtility.GetUserCard(masterCard));
						}
					}
					deckEditCardSelectViewModel = dialogData;
					num2 = (uint)(num + 1);
					num++;
				}
				selectDialog.SetData(dialogData);
				selectDialog.Refresh();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnCloseSelectDialog()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateUserCard -= OnUpdateUserCard;
		}

		public void Close()
		{
			selectDialog.Close();
		}

		public void CloseImmediate()
		{
			selectDialog.Destroy();
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateUserCard -= OnUpdateUserCard;
		}
	}
}
