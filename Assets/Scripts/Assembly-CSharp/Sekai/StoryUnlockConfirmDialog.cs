using System;
using System.Collections.Generic;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;

using Sekai.UI;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class StoryUnlockConfirmDialog : Common2ButtonDialog
	{
		public enum ReleaseMethod
		{
			Item,
			Ticket
		}

		private ReleaseMethod releaseMethod;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsReleaseConditionsBalloon releaseConditionBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsReleaseConditionsBalloon jumpToCrystalShopBalloon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup itemLayout;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup ticketLayout;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject itemPrefab;

		

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup toggleGroup;

		

		private global::System.Threading.CancellationTokenSource cancellationTokenSource;

		private bool meetsRequireItem;

		private bool meetsRequireTicket;

		

		private global::System.Action<string> onClickDecide;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		

		protected override void OnClosed()
		{
			
		}

		private string GetReleaseType()
		{
			ReleaseMethod releaseMethod = this.releaseMethod;
			switch (releaseMethod)
			{
			case ReleaseMethod.Item:
				
			default:
				global::CP.LogUtility.LogError($"SideStoryReleaseType -> InvalidType : {releaseMethod}");
				return string.Empty;
			
				
			}
		 return default; }

		

		

		private void LoadItems(UserResource[] resources)
		{
			meetsRequireItem = true;
			int num = resources.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				bool flag = true;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.UI.HorizontalLayoutGroup horizontalLayoutGroup = itemLayout;
					if (horizontalLayoutGroup is null)
					{
						throw new global::System.NullReferenceException();
					}
					bool flag2 = CreateItems(resource: resources[(nint)num2], parent: horizontalLayoutGroup.transform);
					meetsRequireItem = flag2 && flag;
					int num4 = resources.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					long num5 = num2 + 1L;
					flag = flag2 && flag;
					num3 = (uint)num4;
					num2 = num5;
				}
			}
			meetsRequireTicket = CreateItems(ticketLayout.transform, global::Sekai.Utility.UserResourceUtility.CreateSideStoryReleaseTicketUserResource());
		}

		private bool CreateItems(global::UnityEngine.Transform parent, UserResource resource)
		{
			global::UnityEngine.GameObject prefab = itemPrefab;
			UserResourcePriceCell userResourcePriceCell;
			try
			{
				userResourcePriceCell = global::CP.GameObjectUtility.Instantiate<UserResourcePriceCell>(prefab, parent);
				userResourcePriceCell.Setup(resource);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return false;
			}
			return userResourcePriceCell.IsValid;
		}

		private void SetupPartsCell()
		{
			string up = WordingManager.Get("WORD_USE_ITEM_UNLOCK");
			
			string up2 = WordingManager.Get("WORD_USE_SIDE_STORY_RELEASE_TICKET_UNLOCK");
			
		}

		protected override void CloseAnimation()
		{
			base.CloseAnimation();
			global::System.Threading.CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				global::System.Threading.CancellationTokenSource cancellationTokenSource2 = this.cancellationTokenSource;
				if (cancellationTokenSource2 == null)
				{
					this.cancellationTokenSource = null;
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			this.cancellationTokenSource = null;
		}

		private void UpdatePositiveButton()
		{
			bool active;
			{
				positiveButton.enabled = false;
				active = false;
			}
			SetupShopTransition(active);
		}

		private void SetupShopTransition(bool active)
		{
			jumpToCrystalShopBalloon.gameObject.SetActive(active);
		}

		protected override void OnClickOK()
		{
			onClickDecide?.Invoke(GetReleaseType());
			base.OnClickOK();
		}

		private void OnSelectedIndexChanged(int index)
		{
			releaseMethod = (ReleaseMethod)index;
			UpdatePositiveButton();
		}

		private void OnJumpToShop()
		{
			
			ScreenManager.Instance.PushUIScreen(MenuScreenType.CrystalShop);
			Close();
		}
	}
}
