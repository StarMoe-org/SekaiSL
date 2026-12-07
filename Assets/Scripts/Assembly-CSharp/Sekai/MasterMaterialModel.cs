using System;
using CP;

namespace Sekai
{
	public class MasterMaterialModel
	{
		private const string VOCAL_CARD_ICON_RESOURCE_FORMAT = "icon_vocalTicket_{0}";

		private const string ICON_GACHA_CEIL_TICKET = "icon_gachaCeilTicket";

		private const string ICON_GACHA_CEIL_TICKET_LIMITED = "icon_gachaCeilTicket_Limited";

		private MasterMaterial _master;

		public int Id => _master.id;

		public int Seq => _master.seq;

		public string Name => _master.name;

		public string FlavorText => _master.flavorText;

		public string FlavorText2 => _master.flavorText2;

		public long ChangeFlavorTextAt => _master.changeFlavorTextAt;

		public bool CanUse => _master.canUse;

		public MaterialType MaterialType { get; }

		public bool IsExist => _master != null;

		public MasterMaterialModel(int id)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(id))
		{
		}

		public MasterMaterialModel(MasterMaterial master)
		{
			if (master != null)
			{
				_master = master;
				MaterialType = ConvertMaterialType();
			}
			else
			{
				global::CP.LogUtility.LogError("MasterMaterialが存在しません");
			}
		}

		private MaterialType ConvertMaterialType()
		{
			if (global::System.Enum.TryParse<MaterialType>(_master.materialType, ignoreCase: true, out var result))
			{
				return result;
			}
			global::CP.LogUtility.LogError("不正なタグ種別です > " + _master.materialType);
			return MaterialType.common;
		}

		public static string GetIconName(int resourceId)
		{
			return $"icon_vocalTicket_{resourceId}";
		}

		public static string GetGachaCeilTicketMaterialIconSpriteName(int resourceId)
		{
			if (resourceId != 48)
			{
				if (resourceId != 47)
				{
					global::CP.LogUtility.LogError($"不正なリソースIDです > {resourceId}");
				}
				return "icon_gachaCeilTicket";
			}
			return "icon_gachaCeilTicket_Limited";
		}

		public bool IsPassChangeTextTime(long checkTime)
		{
			long changeFlavorTextAt = _master.changeFlavorTextAt;
			if (changeFlavorTextAt >= 1L)
			{
				return TimeUtility.IsPassedTime(checkTime, changeFlavorTextAt);
			}
			return false;
		}
	}
}
