using System;
using System.Collections.Generic;

namespace Sekai
{
	public class MenuSettingData
	{
		public enum MenuTransitionType
		{
			UnDefined,
			Shop,
			Exchange,
			Honor,
			MyList,
			Information,
			CharacterArchive,
			VirtualLiveSetting,
			StampSetting,
			Inventory,
			WaitingRoom,
			Option,
			Migration,
			Support,
			Notation,
			Title,
			Home
		}

		public enum CellSizeType
		{
			UnDefined,
			Normal,
			Small,
			Big
		}

		public class Setting
		{
			public class Argument
			{
				public int Id { get; set; }
			}

			public MenuTransitionType Type { get; set; }

			public CellSizeType CellType { get; set; }

			public string IconSpriteName { get; set; } = "";

			public string Name { get; set; } = string.Empty;

			public bool IsBadge { get; set; }

			public Argument ArgumentData { get; set; }
		}

		private const int BIG_CELL_COUNT = 4;

		private const int NORMAL_CELL_COUNT = 8;

		private global::System.Collections.Generic.Dictionary<global::Sekai.MenuSettingData.MenuTransitionType, string> nameSettings = new global::System.Collections.Generic.Dictionary<global::Sekai.MenuSettingData.MenuTransitionType, string>
		{
			{
				MenuTransitionType.Shop,
				"WORD_CURRENCY_SHOP_NL"
			},
			{
				MenuTransitionType.Exchange,
				"WORD_MASTER_LESSON_MATERIAL_EXCHANGE"
			},
			{
				MenuTransitionType.Honor,
				"WORD_HONOR_AND_PROFILE"
			},
			{
				MenuTransitionType.Information,
				"WORD_NEWS"
			},
			{
				MenuTransitionType.CharacterArchive,
				"WORD_CHARACTER_ARCHIVE_BR"
			},
			{
				MenuTransitionType.VirtualLiveSetting,
				"WORD_VIRTUAL_LIVE_AVATAR_NL"
			},
			{
				MenuTransitionType.StampSetting,
				"WORD_STAMP"
			},
			{
				MenuTransitionType.Inventory,
				"WORD_INVENTORY"
			},
			{
				MenuTransitionType.WaitingRoom,
				"WORD_WAITING_ROOM"
			},
			{
				MenuTransitionType.Option,
				"WORD_OPTION"
			},
			{
				MenuTransitionType.Migration,
				"WORD_MIGRATION_NL"
			},
			{
				MenuTransitionType.Support,
				"WORD_SUPPORT"
			},
			{
				MenuTransitionType.Notation,
				"WORD_NOTATION"
			},
			{
				MenuTransitionType.Title,
				"WORD_TITLE"
			},
			{
				MenuTransitionType.Home,
				"WORD_HOME"
			},
			{
				MenuTransitionType.MyList,
				"WORD_MY_LIST"
			}
		};

		private global::System.Collections.Generic.Dictionary<global::Sekai.MenuSettingData.MenuTransitionType, string> iconSettings = new global::System.Collections.Generic.Dictionary<global::Sekai.MenuSettingData.MenuTransitionType, string>
		{
			{
				MenuTransitionType.Shop,
				"Icon_crystalShop"
			},
			{
				MenuTransitionType.Exchange,
				"Icon_changeRoom"
			},
			{
				MenuTransitionType.Honor,
				"Icon_playerProfile"
			},
			{
				MenuTransitionType.Information,
				"Icon_information"
			},
			{
				MenuTransitionType.CharacterArchive,
				"icon_characterArchive"
			},
			{
				MenuTransitionType.VirtualLiveSetting,
				"Icon_virtualLiveAvatar"
			},
			{
				MenuTransitionType.StampSetting,
				"Icon_stamp"
			},
			{
				MenuTransitionType.Inventory,
				"Icon_inventory"
			},
			{
				MenuTransitionType.WaitingRoom,
				"Icon_waitingRoom"
			},
			{
				MenuTransitionType.Option,
				"Icon_option"
			},
			{
				MenuTransitionType.Migration,
				"Icon_migration"
			},
			{
				MenuTransitionType.Support,
				"Icon_support"
			},
			{
				MenuTransitionType.Notation,
				"Icon_notation"
			},
			{
				MenuTransitionType.Title,
				"Icon_title"
			},
			{
				MenuTransitionType.Home,
				"Icon_home"
			},
			{
				MenuTransitionType.MyList,
				"Icon_mylist"
			}
		};

		private global::System.Collections.Generic.Dictionary<global::Sekai.MenuSettingData.MenuTransitionType, global::Sekai.MenuSettingData.Setting> settings = new global::System.Collections.Generic.Dictionary<global::Sekai.MenuSettingData.MenuTransitionType, global::Sekai.MenuSettingData.Setting>();

		public global::System.Collections.Generic.Dictionary<global::Sekai.MenuSettingData.MenuTransitionType, global::Sekai.MenuSettingData.Setting> Initialize()
		{
			foreach (object value in global::System.Enum.GetValues(typeof(MenuTransitionType)))
			{
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				MenuTransitionType menuTransitionType = (MenuTransitionType)value;
				if (menuTransitionType == MenuTransitionType.UnDefined)
				{
					continue;
				}
				if (menuTransitionType > MenuTransitionType.MyList)
				{
					global::System.Collections.Generic.Dictionary<global::Sekai.MenuSettingData.MenuTransitionType, global::Sekai.MenuSettingData.Setting> dictionary = settings;
					if (menuTransitionType > MenuTransitionType.StampSetting)
					{
						Setting setting = new Setting();
						setting.CellType = CellSizeType.Small;
						setting.ArgumentData = new Setting.Argument();
						dictionary.Add(menuTransitionType, setting);
					}
					else
					{
						Setting setting2 = new Setting();
						setting2.CellType = CellSizeType.Normal;
						setting2.ArgumentData = new Setting.Argument();
						dictionary.Add(menuTransitionType, setting2);
						if (menuTransitionType == MenuTransitionType.Information)
						{
							global::System.Collections.Generic.KeyValuePair<global::Sekai.MenuSettingData.MenuTransitionType, global::Sekai.MenuSettingData.Setting> keyValuePair = settings.Last();
							
							
						}
					}
				}
				else
				{
					global::System.Collections.Generic.Dictionary<global::Sekai.MenuSettingData.MenuTransitionType, global::Sekai.MenuSettingData.Setting> dictionary2 = settings;
					Setting setting3 = new Setting();
					setting3.CellType = CellSizeType.Big;
					setting3.ArgumentData = new Setting.Argument();
					dictionary2.Add(menuTransitionType, setting3);
				}
				settings[menuTransitionType].Type = menuTransitionType;
				settings[menuTransitionType].Name = nameSettings[menuTransitionType];
				settings[menuTransitionType].IconSpriteName = iconSettings[menuTransitionType];
			}
			return settings;
		}
	}
}
