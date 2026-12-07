using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP.Extensions;
using Sekai.Constants;

namespace Sekai.Menu.Data
{
	public abstract class InventoryItemDataBase
	{
		public class Setting
		{
			public class ExtensionSetting
			{
				public bool IsClick { get; set; } = true;

				public bool IsEffect { get; set; }

				public bool ShowsZoomIcon { get; set; }
			}

			public readonly global::Sekai.UserResource Resource;

			public readonly global::Sekai.Constants.ResourceType ResourceType;

			public readonly string ItemName;

			public readonly int Amount;

			public readonly string Description;

			public readonly ExtensionSetting Extensions;

			public global::Sekai.MasterMaterialModel MaterialModel;

			public readonly bool CanUse;

			public readonly bool IsRelease;

			public Setting(global::Sekai.UserResource userResource, global::Sekai.Constants.ResourceType resourceType, string itemName, int amount, string description, ExtensionSetting extensions, long checkTime = 0L)
			{
				Resource = userResource;
				ResourceType = resourceType;
				ItemName = itemName;
				Amount = amount;
				Description = description;
				Extensions = extensions;
				global::Sekai.MasterMaterialModel masterMaterialModel = new global::Sekai.MasterMaterialModel(userResource.resourceId);
				MaterialModel = ((!masterMaterialModel.IsExist) ? null : masterMaterialModel);
				global::Sekai.MasterMaterialModel materialModel = MaterialModel;
				bool isRelease;
				if (materialModel != null)
				{
					bool canUse = materialModel.CanUse;
					global::Sekai.MasterMaterialModel materialModel2 = MaterialModel;
					CanUse = canUse;
					if (materialModel2 != null)
					{
						long changeFlavorTextAt = materialModel2.ChangeFlavorTextAt;
						isRelease = checkTime >= 1L && changeFlavorTextAt >= 1L && global::Sekai.TimeUtility.IsPassedTime(checkTime, changeFlavorTextAt);
					}
					else
					{
						isRelease = false;
					}
				}
				else
				{
					CanUse = false;
					isRelease = false;
				}
				IsRelease = isRelease;
			}
		}

		protected global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> Settings;

		public abstract global::System.Collections.Generic.List<global::Sekai.Menu.Data.InventoryItemDataBase.Setting> Create();

		[MethodImpl((MethodImplOptions)256)]
		protected void AddData(global::Sekai.UserResource userResource, global::Sekai.Constants.ResourceType resourceType, int amount, string itemName, string description, Setting.ExtensionSetting extensionSetting = null, long checkTime = 0L)
		{
			Setting item = new Setting(userResource, resourceType, itemName.Replace(" ", "\u00a0"), amount, description, (extensionSetting == null) ? CreateExtensionSetting(description) : extensionSetting, checkTime);
			Settings.Add(item);
		}

		protected internal Setting.ExtensionSetting CreateExtensionSetting(string description, bool isEffect = false, bool showsZoomIcon = false)
		{
			Setting.ExtensionSetting extensionSetting = new Setting.ExtensionSetting();
			bool flag = description.IsNullOrEmpty();
			extensionSetting.IsEffect = isEffect;
			extensionSetting.IsClick = !flag;
			extensionSetting.ShowsZoomIcon = showsZoomIcon;
			return extensionSetting;
		}
	}
}
