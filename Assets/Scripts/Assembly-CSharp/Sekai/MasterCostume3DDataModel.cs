using System;
using CP;

namespace Sekai
{
	public class MasterCostume3DDataModel
	{
		public enum CostumeType
		{
			NORMAL,
			DEFAULT,
			DISTRIBUTION
		}

		public enum Rarity
		{
			normal,
			rare
		}

		private const int NONE_ACCESSORY_GROUP_MAX = 100;

		private const int DEFAULT_GROUPID_CONVERT_NUM = 100;

		private const int DEFAULT_GROUP_ID_MAX = 1000;

		private MasterCostume3D _masterCostume3D;

		public int Id => _masterCostume3D.id;

		public int Seq => _masterCostume3D.seq;

		public int Costume3dGroupId => _masterCostume3D.costume3dGroupId;

		public CostumeType Costume3dType { get; }

		public string Name => _masterCostume3D.name;

		public CostumePartType CostumePartType => _masterCostume3D.CostumePartType;

		public int ColorId => _masterCostume3D.colorId;

		public string ColorName => _masterCostume3D.colorName;

		public int CharacterId => _masterCostume3D.characterId;

		public Rarity Costume3dRarity { get; }

		public string HowToObtain => _masterCostume3D.howToObtain;

		public string AssetBundleName => _masterCostume3D.assetbundleName;

		public string Designer => _masterCostume3D.designer;

		public long PublishedAt => _masterCostume3D.publishedAt;

		public long ArchivePublishedAt => _masterCostume3D.archivePublishedAt;

		public ArchiveDisplayType ArchiveDisplayType
		{
			get
			{
				if (string.IsNullOrEmpty(_masterCostume3D.archiveDisplayType))
				{
					return ArchiveDisplayType.normal;
				}
				return global::CP.TextUtility.StringToEnum(_masterCostume3D.archiveDisplayType, ArchiveDisplayType.normal);
			}
		}

		public bool IsUnset
		{
			get
			{
				MasterCostume3D masterCostume3D = _masterCostume3D;
				if (masterCostume3D.CostumePartType == CostumePartType.head)
				{
					return masterCostume3D.costume3dGroupId < 101;
				}
				return false;
			}
		}

		public bool ExistsDesigner
		{
			get
			{
				if (string.IsNullOrEmpty(_masterCostume3D.designer))
				{
					return false;
				}
				return !string.Equals(_masterCostume3D.designer, "-");
			}
		}

		public int GroupIdDigit { get; private set; }

		public int GroupId { get; private set; }

		private bool HaveAccessoryDefaultGroup
		{
			get
			{
				MasterCostume3D masterCostume3D = _masterCostume3D;
				if (masterCostume3D.CostumePartType == CostumePartType.head)
				{
					return false;
				}
				return (uint)(masterCostume3D.costume3dGroupId + -1) < 100u;
			}
		}

		public MasterCostume3DDataModel()
		{
			_masterCostume3D = new MasterCostume3D();
		}

		public MasterCostume3DDataModel(int id)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(id))
		{
		}

		public MasterCostume3DDataModel(MasterCostume3D masterCostume3D)
		{
			if (masterCostume3D != null)
			{
				_masterCostume3D = masterCostume3D;
				GroupIdDigit = ConvertGroupIdDigit();
				GroupId = ConvertGroupId();
				Costume3dRarity = ConvertRarityType();
				Costume3dType = ConvertCostume3dType();
			}
			else
			{
				global::CP.LogUtility.LogError("MasterCostume3Dが存在しません");
			}
		}

		private int ConvertGroupId()
		{
			MasterCostume3D masterCostume3D = _masterCostume3D;
			int num = masterCostume3D.costume3dGroupId;
			if (num < 1001)
			{
				if ((uint)(num + -1) <= 99u)
				{
					if (masterCostume3D.CostumePartType == CostumePartType.head)
					{
						return num;
					}
					num += 100;
					GroupIdDigit = num.ToString().Length;
				}
			}
			else
			{
				num = (int)((ulong)((long)(uint)num * 274877907L) >> 38);
			}
			return num;
		}

		private int ConvertGroupIdDigit()
		{
			return ((int)_masterCostume3D.costume3dGroupId).ToString().Length;
		}

		private Rarity ConvertRarityType()
		{
			if (global::System.Enum.TryParse<Rarity>(_masterCostume3D.costume3dRarity, ignoreCase: true, out var result))
			{
				return result;
			}
			global::CP.LogUtility.LogError("不正なタグ種別です > " + _masterCostume3D.costume3dRarity);
			return Rarity.normal;
		}

		private CostumeType ConvertCostume3dType()
		{
			if (global::System.Enum.TryParse<CostumeType>(_masterCostume3D.costume3dType, ignoreCase: true, out var result))
			{
				return result;
			}
			global::CP.LogUtility.LogError("不正なタグ種別です > " + _masterCostume3D.costume3dType);
			return CostumeType.NORMAL;
		}
	}
}
