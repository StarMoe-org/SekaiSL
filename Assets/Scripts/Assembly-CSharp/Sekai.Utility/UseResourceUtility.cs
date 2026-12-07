using System;
using CP;
using Sekai.Constants;
using Sekai.CustomProfile;
using Sekai.UI.Dialog;

namespace Sekai.Utility
{
	public static class UseResourceUtility
	{
		public static string GetCostResourceName(Sekai.Constants.ResourceType costResourceType)
		{
			return global::Sekai.WordingManager.Get((costResourceType != Sekai.Constants.ResourceType.virtual_coin) ? "WORD_BOOST_RECOVER_METHOD_JEWEL" : "WORD_VIRTUAL_COIN");
		}

		public static global::Sekai.UseCurrencyDialog ShowDialog(global::Sekai.MasterGacha master, global::Sekai.MasterGachaBehavior behavior, global::System.Action<bool, bool, global::Sekai.MasterGachaBehavior> onClickOk = null)
		{
			global::Sekai.UseCurrencyDialog useCurrencyDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.UseCurrencyDialog>(global::Sekai.DialogType.UseCurrencyDialog, "WORD_CONFIRM", string.Empty, "WORD_PULL", "WORD_CANCEL", () =>
			{
				global::Sekai.DialogBase activeDialog = global::Sekai.ScreenManager.Instance.GetActiveDialog("UseCurrencyDialog");
				global::Sekai.UseCurrencyDialog useCurrencyDialog2 = ((activeDialog is null) ? null : (activeDialog as global::Sekai.UseCurrencyDialog));
				if (useCurrencyDialog2 == null)
				{
					global::CP.LogUtility.LogError("UseCurrencyDialog is not found.");
				}
				else
				{
					onClickOk?.Invoke(useCurrencyDialog2.IsPriorityPaidJewelGacha, useCurrencyDialog2.IsExecutable, useCurrencyDialog2.CurrentGachaBehavor);
				}
			}, null);
			useCurrencyDialog.gameObject.name = "UseCurrencyDialog";
			useCurrencyDialog.Setup(master, behavior);
			return useCurrencyDialog;
		}

		public static void ShowFreeGachaConfirmDialog(global::Sekai.MasterGacha master, global::Sekai.MasterGachaBehavior behavior, global::System.Action<bool, global::Sekai.MasterGachaBehavior> onClickOk = null)
		{
			
		}

		public static global::Sekai.SelectedCardUseResourceConfirmDialog ShowSelectedCardUseResourceConfirmDialog(global::Sekai.MasterGacha master, global::Sekai.MasterGachaBehavior behavior, global::System.Action<bool, bool, global::Sekai.MasterGachaBehavior> onClickOk = null)
		{
			global::Sekai.SelectedCardUseResourceConfirmDialog dialog = null;
			dialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.SelectedCardUseResourceConfirmDialog>(global::Sekai.DialogType.SelectedCardUseResourceConfirmDialog, "WORD_CONFIRM", string.Empty, "WORD_PULL", "WORD_CANCEL", () =>
			{
				if (dialog == null)
				{
					global::CP.LogUtility.LogError("SelectedCardUseCurrencyDialog is not found.");
				}
				else
				{
					global::System.Action<bool, bool, global::Sekai.MasterGachaBehavior> action = onClickOk;
					if (action != null)
					{
						global::Sekai.SelectedCardUseResourceConfirmDialog selectedCardUseResourceConfirmDialog = dialog;
						action(selectedCardUseResourceConfirmDialog.IsPriorityPaidJewelGacha, selectedCardUseResourceConfirmDialog.IsExecutable, selectedCardUseResourceConfirmDialog.CurrentGachaBehavor);
					}
				}
			}, null);
			dialog.Setup(master, behavior);
			return dialog;
		}

		public static global::Sekai.SelectedItemUseResourceConfirmDialog ShowSelectedItemUseResourceConfirmDialog(global::Sekai.MasterGacha master, global::Sekai.MasterGachaBehavior behavior, global::System.Action<bool, bool, global::Sekai.MasterGachaBehavior> onClickOk = null)
		{
			global::Sekai.SelectedItemUseResourceConfirmDialog dialog = null;
			dialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.SelectedItemUseResourceConfirmDialog>(global::Sekai.DialogType.SelectedItemUseResourceConfirmDialog, "WORD_CONFIRM", string.Empty, "WORD_PULL", "WORD_CANCEL", () =>
			{
				if (dialog == null)
				{
					global::CP.LogUtility.LogError("SelectedCardUseCurrencyDialog is not found.");
				}
				else
				{
					global::System.Action<bool, bool, global::Sekai.MasterGachaBehavior> action = onClickOk;
					if (action != null)
					{
						global::Sekai.SelectedItemUseResourceConfirmDialog selectedItemUseResourceConfirmDialog = dialog;
						action(selectedItemUseResourceConfirmDialog.IsPriorityPaidJewelGacha, selectedItemUseResourceConfirmDialog.IsExecutable, selectedItemUseResourceConfirmDialog.CurrentGachaBehavor);
					}
				}
			}, null);
			dialog.Setup(master, behavior);
			return dialog;
		}

		public static void ShowDialog(global::Sekai.CustomProfile.MasterCustomProfileCollectionGacha master, global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior behavior, global::System.Action onClickOk)
		{
			string costResourceName = GetCostResourceName(behavior.CostResourceType);
			string text = string.Format(global::Sekai.WordingManager.Get("MSG_COLLECTION_GACHA_SPIN_CONFIRM"), costResourceName, behavior.costResourceQuantity.ToString(), behavior.spinCount, global::Sekai.UITextUtility.ChangeNonBreakingSpace(master.name));
			string cancelButtonLabel = global::Sekai.WordingManager.Get("WORD_CANCEL");
			string okButtonLabel = global::Sekai.WordingManager.Get("WORD_CUSTOM_PROFILE_COLLECTION_GACHA_OPEN");
			string inSufficientOkButtonLabel = global::Sekai.WordingManager.Get("WORD_CRYSTAL_SHOP");
			string insufficientWarningMessage = string.Format(global::Sekai.WordingManager.Get("MSG_NOT_ENOUGH_RESOURCE"), costResourceName);
			global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior masterCustomProfileCollectionGachaBehavior = behavior;
			int costResourceQuantity = masterCustomProfileCollectionGachaBehavior.costResourceQuantity;
			Sekai.Constants.ResourceType costResourceType = masterCustomProfileCollectionGachaBehavior.CostResourceType;
			int num;
			int? paidCostPossessionAmount;
			if (costResourceType == Sekai.Constants.ResourceType.virtual_coin)
			{
				num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.virtualCoin;
				if (costResourceQuantity <= num)
				{
					paidCostPossessionAmount = null;
				}
				else
				{
					cancelButtonLabel = global::Sekai.WordingManager.Get("WORD_CLOSE");
					paidCostPossessionAmount = null;
				}
			}
			else
			{
				if (!(behavior.costResourceType == "jewel"))
				{
					if (!(behavior.costResourceType == "paid_jewel"))
					{
						global::CP.LogUtility.LogError(behavior.costResourceType + "に対する所持数計算が実装されていません");
						string obj = ((costResourceType != Sekai.Constants.ResourceType.virtual_coin) ? text : null);
						paidCostPossessionAmount = null;
						num = 0;
						text = obj;
						goto IL_051d;
					}
					text = ((costResourceType != Sekai.Constants.ResourceType.virtual_coin) ? text : null);
				}
				num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.Total;
				int paid = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.paid;
				paidCostPossessionAmount = null;
				paidCostPossessionAmount = paid;
			}
			IL_051d:
			global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior masterCustomProfileCollectionGachaBehavior2 = behavior;
			global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog.ViewData viewData = new global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog.ViewData(costResourceId: masterCustomProfileCollectionGachaBehavior2.costResourceId, onInsufficientAction: (masterCustomProfileCollectionGachaBehavior2.costResourceType == "jewel" || behavior.costResourceType == "paid_jewel") ? ((global::System.Action)(() =>
			{
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
			})) : null, bodyMessage: text, cancelButtonLabel: cancelButtonLabel, okButtonLabel: okButtonLabel, inSufficientOkButtonLabel: inSufficientOkButtonLabel, insufficientWarningMessage: insufficientWarningMessage, needCostAmount: costResourceQuantity, costPossessionAmount: num, paidCostPossessionAmount: paidCostPossessionAmount, costResourceType: behavior.CostResourceType, endAt: master.endAt, onConfirmUseAction: onClickOk);
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog>(global::Sekai.DialogType.CollectionUseResourceConfirmDialog, null, null).Setup(viewData, ExternallyAdditionalSetup);
			void ExternallyAdditionalSetup(global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog collectionUseResourceConfirmDialog)
			{
				global::Sekai.UserGamedata userGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata;
				global::Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior masterCustomProfileCollectionGachaBehavior3 = behavior;
				int virtualCoin = userGamedata.virtualCoin;
				if (masterCustomProfileCollectionGachaBehavior3.CostResourceType == Sekai.Constants.ResourceType.virtual_coin && behavior.costResourceQuantity > virtualCoin)
				{
					collectionUseResourceConfirmDialog.DisablePositiveButton();
				}
			}
		}

		public static void ShowDialog(string message, string positiveButtonText, int costResourceQuantity, Sekai.Constants.ResourceType costResourceType, int costResourceId, long endAt, global::System.Action onClickOk)
		{
			string cancelButtonLabel = global::Sekai.WordingManager.Get("WORD_CANCEL");
			int num;
			int? num2;
			global::System.Action onInsufficientAction;
			if ((uint)(costResourceType + -6) < 2u)
			{
				num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.Total;
				int paid = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.paid;
				num2 = null;
				num2 = paid;
				onInsufficientAction = () =>
				{
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
				};
			}
			else
			{
				if (costResourceType == Sekai.Constants.ResourceType.virtual_coin)
				{
					num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.virtualCoin;
					if (num < costResourceQuantity)
					{
						cancelButtonLabel = global::Sekai.WordingManager.Get("WORD_CLOSE");
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"{costResourceType}は未対応のタイプです。");
					num = 0;
				}
				onInsufficientAction = null;
				num2 = null;
			}
			global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog.ViewData viewData = new global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog.ViewData(insufficientWarningMessage: string.Format(arg0: GetCostResourceName(costResourceType), format: global::Sekai.WordingManager.Get("MSG_NOT_ENOUGH_RESOURCE")), bodyMessage: message, cancelButtonLabel: cancelButtonLabel, okButtonLabel: positiveButtonText, inSufficientOkButtonLabel: global::Sekai.WordingManager.Get("WORD_CRYSTAL_SHOP"), needCostAmount: costResourceQuantity, costPossessionAmount: num, paidCostPossessionAmount: num2, costResourceType: costResourceType, costResourceId: costResourceId, endAt: endAt, onConfirmUseAction: onClickOk, onInsufficientAction: onInsufficientAction);
			global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog collectionUseResourceConfirmDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.UI.Dialog.CollectionUseResourceConfirmDialog>(global::Sekai.DialogType.CollectionUseResourceConfirmDialog, null, null);
			collectionUseResourceConfirmDialog.Setup(viewData);
			global::Sekai.UserGamedata userGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata;
			if (userGamedata == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (costResourceType == Sekai.Constants.ResourceType.virtual_coin && userGamedata.virtualCoin < costResourceQuantity)
			{
				collectionUseResourceConfirmDialog.DisablePositiveButton();
			}
		}
	}
}
