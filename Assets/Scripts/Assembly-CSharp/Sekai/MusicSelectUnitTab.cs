using System;
using System.Linq;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class MusicSelectUnitTab : global::Sekai.UI.ListViewItem
	{
		public enum Status
		{
			off,
			on
		}

		private enum Kind
		{
			icon,
			text
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage iconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _tabText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect[] _tapEffectList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		private string spriteBaseName;

		private Status currentStatus;

		public CategoryTabType CategoryTabType { get; private set; }

		private global::System.Action<global::Sekai.CategoryTabType> onClickTab { get; set; }

		public void Setup(CategoryTabType tabType, global::System.Action<global::Sekai.CategoryTabType> onClick)
		{
			onClickTab = onClick;
			CategoryTabType = tabType;
			currentStatus = Status.off;
			global::UnityEngine.UI.MaskableGraphic tabText;
			if ((uint)(tabType + -1) <= 5u)
			{
				iconImage.SpriteName = GetSpriteName(tabType, Status.off);
				iconImage.SetActive(active: true);
				_tabText.SetActive(value: false);
				tabText = iconImage;
			}
			else
			{
				SetTabText(GetText(tabType));
				iconImage.SetActive(active: false);
				_tabText.SetActive(value: true);
				tabText = _tabText;
			}
			button = tabText.GetComponent<global::Sekai.UI.CustomButton>();
			button.RemoveAllAndAddListener(OnClickTab);
			iconImage.SetNativeSize();
			_tapEffectList?.Where((global::Sekai.UI.GraphicButtonTapEffect x) => !global::CP.GameObjectUtility.IsNull(x)).ForEach((global::Sekai.UI.GraphicButtonTapEffect x) =>
			{
				x.RefreshColor();
			});
		}

		private void OnClickTab()
		{
			onClickTab?.Invoke(CategoryTabType);
		}

		public void SwitchActive(Status status)
		{
			CategoryTabType categoryTabType = CategoryTabType;
			currentStatus = status;
			if ((uint)(categoryTabType + -1) <= 5u)
			{
				iconImage.SpriteName = GetSpriteName(categoryTabType, status);
				return;
			}
			global::Sekai.UI.GraphicButtonTapEffect[] tapEffectList = _tapEffectList;
			Status status2;
			if (tapEffectList == null)
			{
				status2 = status;
			}
			else
			{
				tapEffectList.Where((global::Sekai.UI.GraphicButtonTapEffect x) => !global::CP.GameObjectUtility.IsNull(x)).ForEach((global::Sekai.UI.GraphicButtonTapEffect x) =>
				{
					x.KillFadeTween();
				});
				status2 = currentStatus;
			}
			global::Sekai.UI.CustomTextMesh tabText = _tabText;
			global::UnityEngine.Color cOLOR_TAP_GN_ = ColorUtility.COLOR_TAP_GN_1;
			global::UnityEngine.Color fONT_COLOR_WHITE = ColorUtility.FONT_COLOR_WHITE;
			tabText.color = ((status2 != Status.on) ? fONT_COLOR_WHITE : cOLOR_TAP_GN_);
		}

		public void UpdateText(string text)
		{
			if ((uint)(CategoryTabType + -1) >= 6u)
			{
				SetTabText(text);
			}
			else
			{
				global::CP.LogUtility.LogError("not text tab");
			}
		}

		private void SetTabText(string text)
		{
			_tabText.SetText(text);
			global::Sekai.UI.CustomTextMesh tabText = _tabText;
			int length = text.Length;
			tabText.FontSize = ((length <= 3) ? 28f : ((length != 4) ? 22f : 26f));
		}

		public string GetText()
		{
			if ((uint)(CategoryTabType + -1) >= 6u)
			{
				return _tabText.text;
			}
			global::CP.LogUtility.LogError("not text tab");
			return string.Empty;
		}

		private Kind GetKind(CategoryTabType type)
		{
			return (Kind)((((uint)(type + -1) > 5u) ? 1 : 0) & 1);
		}

		private string GetText(CategoryTabType type)
		{
			string text = string.Empty;
			if ((uint)type <= 17u)
			{
				string key;
				switch (type)
				{
				case CategoryTabType.BGM:
					key = "WORD_BGM";
					goto IL_01c4;
				case CategoryTabType.LIMITED:
					key = "WORD_MUSIC_CATEGORY_LIMITED";
					goto IL_01c4;
				case CategoryTabType.MY_LIST_1:
				case CategoryTabType.MY_LIST_2:
				case CategoryTabType.MY_LIST_3:
				case CategoryTabType.MY_LIST_4:
				case CategoryTabType.MY_LIST_5:
					text = MusicUtility.GetMyList((int)(type + -9))?.name;
					if (text == null)
					{
						text = $"マイリスト{(int)(type + -9)}";
					}
					break;
				case CategoryTabType.TOURNAMENT:
					key = "WORD_TOURNAMENT_MUSIC";
					goto IL_01c4;
				case CategoryTabType.OTHER:
					key = "WORD_MUSIC_CATEGORY_OTHER";
					goto IL_01c4;
				default:
					key = "WORD_MUSIC_CATEGORY_ALL";
					goto IL_01c4;
				case CategoryTabType.VOCALOID:
				case CategoryTabType.LIGHT_MUSIC_CLUB:
				case CategoryTabType.IDOL:
				case CategoryTabType.STREET:
				case CategoryTabType.THEME_PARK:
				case CategoryTabType.SCHOOL_REFUSAL:
				case CategoryTabType.MY_LIST_START:
				case CategoryTabType.ADD_MY_LIST:
					break;
					IL_01c4:
					return WordingManager.Get(key);
				}
			}
			return text;
		}

		private string GetSpriteName(CategoryTabType tabType, Status status)
		{
			string text;
			if ((uint)tabType > 17u)
			{
				global::CP.LogUtility.LogError($"不正なタブ種別です > {tabType}");
			}
			else
			{
				switch (tabType)
				{
				case CategoryTabType.BGM:
					break;
				case CategoryTabType.OTHER:
					text = "other";
					goto IL_01b2;
				case CategoryTabType.SCHOOL_REFUSAL:
					text = "unit_25";
					goto IL_01b2;
				case CategoryTabType.THEME_PARK:
					text = "unit_ws";
					goto IL_01b2;
				case CategoryTabType.STREET:
					text = "unit_vb";
					goto IL_01b2;
				case CategoryTabType.IDOL:
					text = "unit_mj";
					goto IL_01b2;
				case CategoryTabType.LIGHT_MUSIC_CLUB:
					text = "unit_ln";
					goto IL_01b2;
				case CategoryTabType.VOCALOID:
					text = "unit_vs";
					goto IL_01b2;
				default:
					text = "all";
					goto IL_01b2;
				case CategoryTabType.MY_LIST_START:
				case CategoryTabType.MY_LIST_1:
				case CategoryTabType.MY_LIST_2:
				case CategoryTabType.MY_LIST_3:
				case CategoryTabType.MY_LIST_4:
				case CategoryTabType.MY_LIST_5:
				case CategoryTabType.ADD_MY_LIST:
				case CategoryTabType.LIMITED:
					global::CP.LogUtility.LogError($"不正なタブ種別です > {tabType}");
					text = "";
					goto IL_01b2;
				case CategoryTabType.TOURNAMENT:
					text = "";
					goto IL_01b2;
				}
				text = "bgm";
				goto IL_01b2;
			}
			text = "";
			IL_01b2:
			return "icon_tab_" + text + "_" + status switch
			{
				Status.on => "on", 
				Status.off => "off", 
				_ => string.Empty, 
			};
		}
	}
}
