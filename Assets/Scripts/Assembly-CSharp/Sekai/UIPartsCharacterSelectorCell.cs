using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class UIPartsCharacterSelectorCell : global::Sekai.UI.UIPartsSelectorCellBase<global::Sekai.UIPartsCharacterSelectorCell.ViewData>
	{
		public sealed class ViewData : global::Sekai.UI.UIPartsSelectorCellBase<global::Sekai.UIPartsCharacterSelectorCell.ViewData>.ViewDataBase
		{
			public int? CharacterId { get; set; }

			public UnitType? UnitType { get; set; }

			public global::UnityEngine.Color BackgroundColor { get; set; }

			public bool IsPiapro
			{
				get
				{
					UnitType? unitType = UnitType;
					return unitType.HasValue && (long)(uint)unitType.GetValueOrDefault() == 1L;
				}
			}

			public ViewData(int index)
				: base(index)
			{
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _characterImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _unitImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh titleText;

		private MasterGameCharacter _masterGameCharacter;

		public override void Setup(ViewData viewData)
		{
			ViewData viewData2 = viewData;
			if (viewData2.CharacterId.HasValue)
			{
				_masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(viewData.CharacterId.Value);
				viewData2 = viewData;
			}
			base.Setup(viewData2);
			global::Cysharp.Threading.Tasks.UniTask.Void(async () =>
			{
				_characterImage.gameObject.SetActive(value: false);
				_unitImage.gameObject.SetActive(value: false);
				ViewData viewData3 = viewData;
				int? characterId = viewData3.CharacterId;
				if (!characterId.HasValue)
				{
					UnitType? unitType = viewData3.UnitType;
					if (unitType.HasValue)
					{
						UIPartsCharacterSelectorCell uIPartsCharacterSelectorCell = this;
						if ((long)(uint)unitType.GetValueOrDefault() == 0L)
						{
							uIPartsCharacterSelectorCell._unitImage.gameObject.SetActive(value: false);
						}
						else
						{
							await uIPartsCharacterSelectorCell.LoadUnitImageAsync(unitType.Value);
							_unitImage.gameObject.SetActive(value: true);
						}
					}
				}
				else
				{
					await LoadCharacterSDImageAsync(characterId.Value);
					_characterImage.gameObject.SetActive(value: true);
				}
			});
			onSetSelected = OnSetSelectedCallback;
		}

		protected override global::UnityEngine.Color GetTextColor(bool isSelected)
		{
			float r;
			float g;
			float b;
			float a;
			if (isSelected)
			{
				if (!_viewData.IsPiapro)
				{
					UnitType? unitType = _viewData.UnitType;
					if ((long)(uint)unitType.GetValueOrDefault() != 0L || !unitType.HasValue)
					{
						goto IL_00e8;
					}
				}
				r = ColorUtility.FONT_COLOR_BLACK.r;
				g = ColorUtility.FONT_COLOR_BLACK.g;
				b = ColorUtility.FONT_COLOR_BLACK.b;
				a = ColorUtility.FONT_COLOR_BLACK.a;
				return new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}
			IL_00e8:
			r = ColorUtility.FONT_COLOR_WHITE.r;
			g = ColorUtility.FONT_COLOR_WHITE.g;
			b = ColorUtility.FONT_COLOR_WHITE.b;
			a = ColorUtility.FONT_COLOR_WHITE.a;
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}

		private void OnSetSelectedCallback(bool isSelected)
		{
			SetSelectedImageColor(isSelected);
			SwitchTitleLabel(isSelected);
			_unitImage.color = GetUnitImageColor(isSelected);
		}

		private global::UnityEngine.Color GetUnitImageColor(bool isSelected)
		{
			float r;
			float g;
			float b;
			float a;
			if (isSelected && _viewData.IsPiapro)
			{
				r = ColorUtility.FONT_COLOR_BLACK.r;
				g = ColorUtility.FONT_COLOR_BLACK.g;
				b = ColorUtility.FONT_COLOR_BLACK.b;
				a = ColorUtility.FONT_COLOR_BLACK.a;
			}
			else
			{
				r = ColorUtility.WHITE_ALPHA_1.r;
				g = ColorUtility.WHITE_ALPHA_1.g;
				b = ColorUtility.WHITE_ALPHA_1.b;
				a = ColorUtility.WHITE_ALPHA_1.a;
			}
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}

		private void SetSelectedImageColor(bool isSelected)
		{
			global::Sekai.UI.CustomImage component = selectedObj.GetComponent<global::Sekai.UI.CustomImage>();
			if (isSelected)
			{
				component.color = _viewData.BackgroundColor;
			}
			else
			{
				component.color = ColorUtility.FONT_COLOR_BLACK;
			}
		}

		protected override void SetTitle()
		{
			ViewData viewData = _viewData;
			if (viewData.CharacterId.HasValue)
			{
				MasterGameCharacter masterGameCharacter = _masterGameCharacter;
				if (masterGameCharacter != null)
				{
					numberText.text = masterGameCharacter.FullName;
					goto IL_0178;
				}
			}
			if (viewData.UnitType.HasValue)
			{
				if (string.IsNullOrEmpty(viewData.Title))
				{
					numberText.text = string.Empty;
				}
				else
				{
					ViewData viewData2 = _viewData;
					numberText.text = viewData2.Title;
				}
			}
			else
			{
				numberText.text = string.Empty;
			}
			IL_0178:
			global::Sekai.UI.CustomTextMesh customTextMesh = numberText;
			titleText.text = customTextMesh.text;
		}

		private global::Cysharp.Threading.Tasks.UniTask LoadCharacterSDImageAsync(int characterId)
		{
			
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private global::Cysharp.Threading.Tasks.UniTask LoadUnitImageAsync(UnitType unitType)
		{
			_unitImage.SpriteName = UnitUtility.GetUnitNonLineIconSpriteName(unitType);
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private void SwitchTitleLabel(bool isSelected)
		{
			titleText.color = GetTextColor(isSelected);
			ViewData viewData = _viewData;
			global::Sekai.UI.CustomTextMesh customTextMesh = titleText;
			bool hasValue = viewData.UnitType.HasValue;
			global::UnityEngine.GameObject gameObject = customTextMesh.gameObject;
			if (gameObject is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.GameObject gameObject2;
			bool active;
			if (hasValue)
			{
				gameObject.SetActive(value: true);
				gameObject2 = numberText.gameObject;
				active = false;
			}
			else
			{
				gameObject.SetActive(!isSelected);
				gameObject2 = numberText.gameObject;
				active = isSelected;
			}
			gameObject2.SetActive(active);
		}
	}
}
