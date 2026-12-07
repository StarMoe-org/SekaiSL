using System;
using System.Collections.Generic;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.RectTransform), typeof(CustomButton), typeof(CommonButtonTapEffect))]
	public class UIPartsCommonButton : global::UnityEngine.MonoBehaviour
	{
		private enum ButtonTypeEnum
		{
			Main,
			Sub
		}

		public enum DisplayTypeEnum
		{
			Normal,
			Primary,
			Special
		}

		public enum SizeEnum
		{
			S,
			M,
			L
		}

		private static class ButtonTypeData
		{
			public static readonly global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.ButtonTypeEnum, string> SpriteNameDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.ButtonTypeEnum, string>
			{
				{
					ButtonTypeEnum.Main,
					"80"
				},
				{
					ButtonTypeEnum.Sub,
					"56"
				}
			};

			public static readonly global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.ButtonTypeEnum, float> HeightDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.ButtonTypeEnum, float>
			{
				{
					ButtonTypeEnum.Main,
					96f
				},
				{
					ButtonTypeEnum.Sub,
					72f
				}
			};

			public static readonly global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.ButtonTypeEnum, float> FontSizeDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.ButtonTypeEnum, float>
			{
				{
					ButtonTypeEnum.Main,
					32f
				},
				{
					ButtonTypeEnum.Sub,
					28f
				}
			};
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform rectTransform;

		[global::UnityEngine.SerializeField]
		private CustomImage baseImage;

		[global::UnityEngine.SerializeField]
		private CustomImage coverImage;

		[global::UnityEngine.SerializeField]
		private CustomButton customButton;

		[global::UnityEngine.SerializeField]
		private bool adjustButtonSetting = true;

		[global::UnityEngine.SerializeField]
		private bool adjustTextSize = true;

		[global::UnityEngine.SerializeField]
		private bool changeSprite = true;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh customTextMesh;

		[global::UnityEngine.SerializeField]
		private ButtonTypeEnum buttonType;

		[global::UnityEngine.SerializeField]
		private DisplayTypeEnum displayType;

		[global::UnityEngine.SerializeField]
		private SizeEnum size;

		[global::UnityEngine.SerializeField]
		private CommonButtonTapEffect tapEffect;

		private const float MAIN_S_WIDTH = 256f;

		private const float MAIN_M_WIDTH = 280f;

		private const float MAIN_L_WIDTH = 336f;

		private const float SUB_S_WIDTH = 176f;

		private const float SUB_M_WIDTH = 216f;

		private const float SUB_L_WIDTH = 296f;

		private static readonly global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.DisplayTypeEnum, global::System.Lazy<global::UnityEngine.Color>> GlowImageColorDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.DisplayTypeEnum, global::System.Lazy<global::UnityEngine.Color>>
		{
			{
				DisplayTypeEnum.Normal,
				new global::System.Lazy<global::UnityEngine.Color>(() => global::Sekai.ColorUtility.Create("#A1F4EB"))
			},
			{
				DisplayTypeEnum.Primary,
				new global::System.Lazy<global::UnityEngine.Color>(() => global::Sekai.ColorUtility.Create("#E4FCF8"))
			},
			{
				DisplayTypeEnum.Special,
				new global::System.Lazy<global::UnityEngine.Color>(() => global::Sekai.ColorUtility.Create("#E4FCF8"))
			}
		};

		private static readonly global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.DisplayTypeEnum, global::System.Lazy<global::UnityEngine.Color>> GlowTextColorDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.DisplayTypeEnum, global::System.Lazy<global::UnityEngine.Color>>
		{
			{
				DisplayTypeEnum.Normal,
				new global::System.Lazy<global::UnityEngine.Color>(() => global::Sekai.ColorUtility.Create("#FFFFFF"))
			},
			{
				DisplayTypeEnum.Primary,
				new global::System.Lazy<global::UnityEngine.Color>(() => global::Sekai.ColorUtility.Create("#77EEDD"))
			},
			{
				DisplayTypeEnum.Special,
				new global::System.Lazy<global::UnityEngine.Color>(() => global::Sekai.ColorUtility.Create("#77EEDD"))
			}
		};

		private static readonly global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.DisplayTypeEnum, string> DisplayTypeDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.UI.UIPartsCommonButton.DisplayTypeEnum, string>
		{
			{
				DisplayTypeEnum.Normal,
				"wh"
			},
			{
				DisplayTypeEnum.Primary,
				"gn"
			},
			{
				DisplayTypeEnum.Special,
				"or"
			}
		};

		public CustomImage BaseImage => baseImage;

		public CustomButton CustomButton => customButton;

		private string ButtonTypeName => ButtonTypeData.SpriteNameDictionary[buttonType];

		private void Awake()
		{
			SetDisableCover();
			if (tapEffect == null)
			{
				tapEffect = GetComponent<CommonButtonTapEffect>();
			}
			SetGlowCoverColor();
		}

		private string GetSpriteName()
		{
			return string.Concat(str3: DisplayTypeDictionary[displayType], str0: "btn_round_h", str1: ButtonTypeName, str2: "_");
		}

		private global::UnityEngine.Vector2 GetSizeDelta()
		{
			global::UnityEngine.Vector2 sizeDelta = rectTransform.sizeDelta;
			float x;
			float y;
			switch (buttonType)
			{
			default:
				x = sizeDelta.x;
				break;
			case ButtonTypeEnum.Main:
			{
				SizeEnum sizeEnum2 = size;
				if ((uint)sizeEnum2 >= 3u)
				{
					x = sizeDelta.x;
					y = ButtonTypeData.HeightDictionary[buttonType];
					return new global::UnityEngine.Vector2
					{
						x = x,
						y = y
					};
				}
				x = global::System.BitConverter.Int32BitsToSingle(sizeEnum2 switch
				{
					SizeEnum.S => 1132462080, 
					SizeEnum.M => 1133248512, 
					_ => 1135083520, 
				});
				break;
			}
			case ButtonTypeEnum.Sub:
			{
				SizeEnum sizeEnum = size;
				if ((uint)sizeEnum >= 3u)
				{
					x = sizeDelta.x;
					y = ButtonTypeData.HeightDictionary[buttonType];
					return new global::UnityEngine.Vector2
					{
						x = x,
						y = y
					};
				}
				x = global::System.BitConverter.Int32BitsToSingle(sizeEnum switch
				{
					SizeEnum.S => 1127219200, 
					SizeEnum.M => 1129840640, 
					_ => 1133772800, 
				});
				break;
			}
			}
			y = ButtonTypeData.HeightDictionary[buttonType];
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		private float GetFontSize()
		{
			return ButtonTypeData.FontSizeDictionary[buttonType];
		}

		private void SetBaseImage()
		{
			if (changeSprite)
			{
				CustomImage customImage = baseImage;
				customImage.sprite = global::Sekai.SpriteAtlasUtility.GetSprite(customImage.Atlas, GetSpriteName());
			}
		}

		private void SetDisableCover()
		{
			if (!(coverImage == null))
			{
				string spriteName = "bg_base_round_h" + ButtonTypeName + "_wh";
				coverImage.SpriteName = spriteName;
			}
		}

		public void SetGlowCoverColor()
		{
			if (tapEffect != null)
			{
				tapEffect.Setup(ButtonTypeName, GlowImageColorDictionary[displayType].Value, GlowTextColorDictionary[displayType].Value);
			}
		}

		public void SetImage(DisplayTypeEnum displayTypeEnum)
		{
			displayType = displayTypeEnum;
			SetBaseImage();
			SetGlowCoverColor();
		}

		public void SetPrimary()
		{
			displayType = DisplayTypeEnum.Primary;
			SetBaseImage();
			SetGlowCoverColor();
		}

		private void SetSize()
		{
			rectTransform.sizeDelta = GetSizeDelta();
		}

		public void SetSize(SizeEnum size)
		{
			this.size = size;
			SetSize();
		}

		public void SetText(string text)
		{
			CustomTextMesh customTextMesh = this.customTextMesh;
			customTextMesh.UseWordingKey = false;
			customTextMesh.text = text;
		}

		public void SetDefaultFontDB()
		{
			customTextMesh.SetDefaultFontDB();
		}

		public void SetDefaultFontEB()
		{
			customTextMesh.SetDefaultFontEB();
		}

		public void SetWordingKey(string wordingKey)
		{
			CustomTextMesh customTextMesh = this.customTextMesh;
			customTextMesh.UseWordingKey = true;
			customTextMesh.SetWordingText(wordingKey);
		}

		public void RemoveAllAndAddListener(global::System.Action action)
		{
			customButton.RemoveAllAndAddListener(action);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void SetCustomButtonActive(bool isActive)
		{
			customButton.SetActive(isActive);
		}

		public void RemoveTapEffect()
		{
			customButton.SetInteraction(null);
		}

		public void Enable()
		{
			customButton.enabled = true;
		}

		public void Disable()
		{
			customButton.enabled = false;
		}
	}
}
