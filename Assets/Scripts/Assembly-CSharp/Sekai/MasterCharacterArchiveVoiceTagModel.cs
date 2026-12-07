using System;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public sealed class MasterCharacterArchiveVoiceTagModel
	{
		private readonly global::Sekai.ApiData.MasterCharacterArchiveVoiceTag _master;

		public int Id => _master.id;

		public int Seq => _master.seq;

		

		public string TagName => _master.name;

		public MasterCharacterArchiveVoiceTagModel(int tagId)
		{
			global::Sekai.ApiData.MasterCharacterArchiveVoiceTag masterCharacterArchiveVoiceTag = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterArchiveVoiceTag(tagId);
			if (masterCharacterArchiveVoiceTag != null)
			{
				_master = masterCharacterArchiveVoiceTag;
				
			}
			else
			{
				global::CP.LogUtility.LogError("MasterCharacterArchiveVoiceTagModelがnullです");
			}
		}

		
	}
}
