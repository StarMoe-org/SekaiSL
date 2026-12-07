using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai
{
	public class MasterSubGameCharacterPenlightColorModel
	{
		private global::Sekai.ApiData.MasterSubGameCharacterPenlightColor master;

		public int Id => master.id;

		public int GroupId => master.groupId;

		public string PenlightColorDisplayPositionType => master.penlightColorDisplayPositionType;

		public int PenlightColorDisplayPositionTypeId => master.penlightColorDisplayPositionTypeId;

		public int Seq => master.seq;

		public string uiColorCode => master.uiColorCode;

		public string penlightColorCode => master.penlightColorCode;

		public int Character2dId => master.character2dId;

		public string AssetbundleName => master.assetbundleName;

		

		public global::UnityEngine.Color UIColor { get; }

		public global::UnityEngine.Color PenlightColor { get; }

		public string SmallIconName { get; }

		public string PenlightIconName { get; }

		public bool IsExist => master != null;

		public MasterSubGameCharacterPenlightColorModel(global::Sekai.ApiData.MasterSubGameCharacterPenlightColor master)
		{
			this.master = master;
			if (master != null)
			{
				UIColor = ColorUtility.Create(master.uiColorCode);
				PenlightColor = ColorUtility.Create(master.penlightColorCode);
				
				SmallIconName = GetCharacterSmallIconSpriteName(master);
				PenlightIconName = GetPenlightIconSpriteName();
			}
		}

		

		private string GetPenlightIconSpriteName()
		{
			global::Sekai.ApiData.MasterSubGameCharacterPenlightColor masterSubGameCharacterPenlightColor = master;
			if (masterSubGameCharacterPenlightColor.character2dId != 0)
			{
				MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(master.character2dId);
				if (masterCharacter2D != null)
				{
					return $"chr_ts_sub_{masterCharacter2D.characterId}_penlight";
				}
				object[] array = new object[1];
				object obj = master.character2dId;
				if (obj != null)
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("Character2D is null. character2dId:{0}", array);
				}
				else
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("Character2D is null. character2dId:{0}", array);
				}
				return string.Empty;
			}
			if (string.IsNullOrEmpty(masterSubGameCharacterPenlightColor.assetbundleName))
			{
				return string.Empty;
			}
			return master.assetbundleName + "_penlight";
		}

		private string GetCharacterSmallIconSpriteName(global::Sekai.ApiData.MasterSubGameCharacterPenlightColor data)
		{
			if (data.character2dId != 0)
			{
				MasterCharacter2D masterCharacter2D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(data.character2dId);
				if (masterCharacter2D != null)
				{
					return $"chr_ts_sub_{masterCharacter2D.characterId}";
				}
				object[] array = new object[1];
				object obj = data.character2dId;
				if (obj != null)
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("Character2D is null. character2dId:{0}", array);
				}
				else
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("Character2D is null. character2dId:{0}", array);
				}
				return string.Empty;
			}
			if (string.IsNullOrEmpty(data.assetbundleName))
			{
				return string.Empty;
			}
			return data.assetbundleName;
		}
	}
}
