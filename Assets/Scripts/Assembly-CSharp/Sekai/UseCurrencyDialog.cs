using System;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Sekai.Constants;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UseCurrencyDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsUseResourceAmount uiPartsUseResourceAmount;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.VerticalLayoutGroup contentLayoutGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject paidOptionConent;

		[global::UnityEngine.SerializeField]
		protected UIPartsCheckBox paidJewelPriorityUsecheck;

		[global::UnityEngine.SerializeField]
		protected UIPartsBalloon limitView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject remainExecutableCountView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh remainExecutableCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton specifiedCommercialTransactionLawArticleButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh notEnoughText;

		private global::UnityEngine.Vector2 windowNormalSize;

		private global::UnityEngine.Vector2 windowBigSize;

		private bool validPaidOption;

		private bool paidJewelPriorityUsecheckBackup;

		protected MasterGacha masterGacha;

		protected MasterGachaBehavior masterBehavior;

		private MasterGachaBehavior jewelBehavior;

		private ApplicationLocalSettings _settings;

		public bool IsExecutable { get; protected internal set; }

		public bool IsEnoughCost { get; private set; }

		public bool IsPriorityPaidJewelGacha { get; private set; }

		public MasterGachaBehavior CurrentGachaBehavor
		{
			get
			{
				MasterGachaBehavior masterGachaBehavior = jewelBehavior;
				while (true)
				{
					if (masterGachaBehavior != null)
					{
						if (!paidJewelPriorityUsecheck.Check)
						{
							masterGachaBehavior = null;
							continue;
						}
						break;
					}
					masterGachaBehavior = masterBehavior;
					break;
				}
				return masterGachaBehavior;
			}
		}

		protected ApplicationLocalSettings LocalSettings
		{
			get
			{
				ApplicationLocalSettings applicationLocalSettings = _settings;
				if (applicationLocalSettings == null)
				{
					applicationLocalSettings = (_settings = ApplicationLocalSettings.LoadFromStorage());
				}
				return applicationLocalSettings;
			}
		}

		public void Setup(MasterGacha masterGacha, MasterGachaBehavior masterBehavior)
		{
			this.masterGacha = masterGacha;
			MasterGachaBehavior[] source = (from x in masterGacha.gachaBehaviors.Where((MasterGachaBehavior x) =>
				{
					MasterGachaBehavior masterGachaBehavior6 = masterBehavior;
					return x.groupId == masterGachaBehavior6.groupId;
				})
				orderby x.priority
				select x).ToArray();
			int paid = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.paid;
			int total = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.Total;
			this.masterBehavior = masterBehavior;
			jewelBehavior = source.FirstOrDefault((MasterGachaBehavior x) => x.CostResourceType == global::Sekai.Constants.ResourceType.jewel);
			bool flag = masterBehavior.IsExecutable();
			if (flag)
			{
				bool existAnyGachaBonus = masterGacha.ExistAnyGachaBonus;
				if (existAnyGachaBonus)
				{
					MasterGachaBehavior masterGachaBehavior = jewelBehavior;
					if (masterGachaBehavior != null)
					{
						int? costResourceQuantity = masterGachaBehavior.costResourceQuantity;
						if (costResourceQuantity.HasValue)
						{
							int spinCount = masterGachaBehavior.spinCount;
							int? num = null;
							int num2 = costResourceQuantity.GetValueOrDefault();
							int num3 = spinCount;
							int num4 = num2;
							num = num3 switch
							{
								0 => 0, 
								-1 => -num4, 
								_ => num4 / num3, 
							};
							if (num.HasValue)
							{
								if (paid < num.GetValueOrDefault())
								{
									((!existAnyGachaBonus) ? null : this).validPaidOption = false;
								}
								else
								{
									MasterGachaBehavior masterGachaBehavior2 = jewelBehavior;
									bool hasValue = ((int?)masterGachaBehavior2.costResourceQuantity).HasValue;
									int valueOrDefault = ((int?)masterGachaBehavior2.costResourceQuantity).GetValueOrDefault();
									validPaidOption = hasValue && total >= valueOrDefault;
								}
							}
							else
							{
								((!existAnyGachaBonus) ? null : this).validPaidOption = false;
							}
						}
						else
						{
							validPaidOption = false;
						}
					}
					else
					{
						((!flag) ? null : this).validPaidOption = false;
					}
				}
				else
				{
					validPaidOption = false;
				}
			}
			else
			{
				validPaidOption = false;
			}
			SetupPaidOption(masterGacha.id);
			MasterGachaBehavior masterGachaBehavior3 = (validPaidOption ? (paidJewelPriorityUsecheck.Check ? jewelBehavior : null) : null);
			if (masterGachaBehavior3 == null)
			{
				masterGachaBehavior3 = this.masterBehavior;
			}
			SetupText(masterGachaBehavior3);
			IsExecutable = IsEnoughCost;
			{
				remainExecutableCountView.SetActive(value: false);
			}
			specifiedCommercialTransactionLawArticleButton.onClick.AddListener(OnClickSpecifiedCommercialTransactionLawArticle12);
			SetBalloon();
			OnSetup(masterGacha, masterBehavior);
		}

		protected virtual void OnSetup(MasterGacha masterGacha, MasterGachaBehavior masterBehavior)
		{
		}

		protected void SetupText(MasterGachaBehavior masterBehavor)
		{
			int useCurrency = ((int?)masterBehavor.costResourceQuantity).GetValueOrDefault();
			int? remainSpinCount;
			{
				remainSpinCount = null;
			}
			
			
			switch (masterBehavor.CostResourceType)
			{
			case global::Sekai.Constants.ResourceType.paid_jewel:
				
				break;
			case global::Sekai.Constants.ResourceType.gacha_ticket:
				
				break;
			case global::Sekai.Constants.ResourceType.jewel:
				
				break;
			}
		}

		private void SetupExecutable(int cost, int current, string resourceName, global::Sekai.Constants.ResourceType resourceType)
		{
			IsEnoughCost = current >= cost;
			notEnoughText.text = string.Format(WordingManager.Get("MSG_GACHA_SHORT_RESOURCE"), resourceName);
			notEnoughText.gameObject.SetActive(!IsEnoughCost);
			if (!IsEnoughCost)
			{
				global::UnityEngine.GameObject gameObject = positiveButton.gameObject;
				if (resourceType == global::Sekai.Constants.ResourceType.gacha_ticket)
				{
					gameObject.SetActive(value: false);
					global::UnityEngine.Transform transform = negativeButton.transform;
					global::UnityEngine.Vector3 localPosition = negativeButton.transform.localPosition;
					transform.localPosition = new global::UnityEngine.Vector3
					{
						y = localPosition.y
					};
				}
				else
				{
					gameObject.SetActive(value: true);
					positiveButton.GetComponent<global::Sekai.UI.UIPartsCommonButton>().SetImage(global::Sekai.UI.UIPartsCommonButton.DisplayTypeEnum.Normal);
					positiveButtonLabelMesh.SetWordingKey("WORD_COLORFUL_PASS_OK");
				}
			}
		}

		private void SetupTextCasePaidJewel(MasterGachaBehavior masterBehavor, string iconSpriteName, int currentCurrency, int useCurrency, int? remainSpinCount)
		{
			string text = WordingManager.Get("WORD_PAID_JEWEL");
			int num = masterBehavor.spinCount;
			if (remainSpinCount.HasValue)
			{
				num = global::System.Math.Min(num, ((int?)remainSpinCount).Value);
			}
			int paid = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.paid;
			SetWordingText("MSG_GACHA_SPIN", text, useCurrency, num, masterGacha.name.Replace(" ", "\u00a0"));
			UIPartsUseResourceAmount uIPartsUseResourceAmount = uiPartsUseResourceAmount;
			global::Sekai.Constants.ResourceType costResourceType = masterBehavor.CostResourceType;
			int costResourceId = masterBehavor.costResourceId;
			int? num2 = null;
			uIPartsUseResourceAmount.Setup(useCurrency, currentCurrency, costResourceType, costResourceId, paid);
			SetupExecutable(useCurrency, currentCurrency, text, masterBehavor.CostResourceType);
		}

		private void SetupTextCaseJewel(MasterGachaBehavior masterBehavor, string iconSpriteName, int currentCurrency, int useCurrency, int? remainSpinCount)
		{
			string text = WordingManager.Get("WORD_JEWEL");
			int num = masterBehavor.spinCount;
			if (remainSpinCount.HasValue)
			{
				num = global::System.Math.Min(num, ((int?)remainSpinCount).Value);
			}
			int paid = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.paid;
			SetWordingText("MSG_GACHA_SPIN", text, useCurrency, num, masterGacha.name.Replace(" ", "\u00a0"));
			UIPartsUseResourceAmount uIPartsUseResourceAmount = uiPartsUseResourceAmount;
			global::Sekai.Constants.ResourceType costResourceType = masterBehavor.CostResourceType;
			int costResourceId = masterBehavor.costResourceId;
			int? num2 = null;
			uIPartsUseResourceAmount.Setup(useCurrency, currentCurrency, costResourceType, costResourceId, paid);
			SetupExecutable(useCurrency, currentCurrency, text, masterBehavor.CostResourceType);
		}

		private void SetupTextCaseTicket(MasterGachaBehavior masterBehavor, int currentCurrency, int useCurrency)
		{
			string text = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetGachaTicket(masterBehavor.costResourceId).name;
			int paid = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.chargedCurrency.paid;
			SetWordingText("MSG_GACHA_TICKET_SPIN", text, useCurrency, useCurrency, masterGacha.name.Replace(" ", "\u00a0"));
			UIPartsUseResourceAmount uIPartsUseResourceAmount = uiPartsUseResourceAmount;
			global::Sekai.Constants.ResourceType costResourceType = masterBehavor.CostResourceType;
			int costResourceId = masterBehavor.costResourceId;
			int? num = null;
			uIPartsUseResourceAmount.Setup(useCurrency, currentCurrency, costResourceType, costResourceId, paid);
			SetupExecutable(useCurrency, currentCurrency, text, masterBehavor.CostResourceType);
		}

		private void SetupPaidOption(int masterGachaId)
		{
			paidOptionConent.SetActive(validPaidOption);
			paidJewelPriorityUsecheck.OnCheckValueChanged = OnClickCheckBox;
			global::UnityEngine.RectOffset padding;
			int top;
			if (validPaidOption)
			{
				paidJewelPriorityUsecheck.Check = LocalSettings.IsPriorityPaidJewelGacha(masterGachaId);
				bool check = paidJewelPriorityUsecheck.Check;
				global::UnityEngine.UI.VerticalLayoutGroup verticalLayoutGroup = contentLayoutGroup;
				paidJewelPriorityUsecheckBackup = check;
				padding = verticalLayoutGroup.padding;
				top = -80;
			}
			else
			{
				padding = contentLayoutGroup.padding;
				top = -16;
			}
			padding.top = top;
		}

		protected override void OnClickOK()
		{
			if (validPaidOption)
			{
				if (this.masterGacha == null)
				{
					IsPriorityPaidJewelGacha = false;
				}
				else
				{
					bool check = paidJewelPriorityUsecheck.Check;
					bool flag = paidJewelPriorityUsecheckBackup;
					IsPriorityPaidJewelGacha = check;
					if (flag != check)
					{
						ApplicationLocalSettings localSettings = LocalSettings;
						MasterGacha masterGacha = this.masterGacha;
						localSettings.SetPriorityPaidJewelGacha(masterGacha.id, paidJewelPriorityUsecheck.Check);
						ApplicationLocalSettings.SaveToStorage(LocalSettings);
					}
				}
			}
			else
			{
				IsPriorityPaidJewelGacha = false;
			}
			base.OnClickOK();
		}

		public virtual void OnClickCheckBox(bool useJewel)
		{
			MasterGachaBehavior masterGachaBehavior = (useJewel ? jewelBehavior : null);
			if (masterGachaBehavior == null)
			{
				masterGachaBehavior = masterBehavior;
			}
			SetupText(masterGachaBehavior);
			IsExecutable = IsEnoughCost;
		}

		protected MasterGachaBehavior GetExecuteGachaBehavior(bool usePaidJewel)
		{
			MasterGachaBehavior masterGachaBehavior = (usePaidJewel ? jewelBehavior : null);
			if (masterGachaBehavior == null)
			{
				masterGachaBehavior = masterBehavior;
			}
			return masterGachaBehavior;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		private void OnClickSpecifiedCommercialTransactionLawArticle12()
		{
			
		}

		protected virtual void SetBalloon()
		{
			limitView.Enable = false;
			MasterGacha masterGacha = this.masterGacha;
			long timestamp = masterGacha.endAt;
			
			if (this.masterGacha.isShowPeriod)
			{
				limitView.Enable = true;
				limitView.MessageText = string.Format(WordingManager.Get("WORD_GACHA_LIMITED_SET_PERIOD"), TimeUtility.TimestampToDateTime(timestamp).ToString("yyyy/MM/dd HH:mm"));
			}
		}

		public UseCurrencyDialog()
		{
			windowNormalSize.x = 1120f;
			windowNormalSize.y = 700f;
			windowBigSize.x = 1120f;
			windowBigSize.y = 820f;
		}
	}
}
