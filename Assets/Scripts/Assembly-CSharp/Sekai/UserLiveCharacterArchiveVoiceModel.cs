using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public sealed class UserLiveCharacterArchiveVoiceModel
	{
		private readonly global::Sekai.ApiData.UserLiveCharacterArchiveVoice _data;

		private readonly global::System.Collections.Generic.IReadOnlyDictionary<int, global::System.Collections.Generic.List<int>> _inGameCutInVoiceGroupIds;

		public UserLiveCharacterArchiveVoiceModel()
		{
			_data = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserLiveCharacterArchiveVoice;
			
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterCharacterArchiveVoice> masterCharacterArchiveVoices = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacterArchiveVoices();
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> dictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>();
			if (masterCharacterArchiveVoices != null)
			{
				foreach (global::Sekai.ApiData.MasterCharacterArchiveVoice item in masterCharacterArchiveVoices)
				{
					
				}
			}
			_inGameCutInVoiceGroupIds = dictionary;
		}

		public bool IsAlreadyReadPairCutIn(MasterInGameCutInCharactersModel inGameCutIn)
		{
			if (inGameCutIn.CutInType != MasterInGameCutInCharactersModel.InGameCutInCharacterType.normal)
			{
				MasterIngameCutinCharacters master = inGameCutIn._master;
				if (!_inGameCutInVoiceGroupIds.ContainsKey(master.id))
				{
					return false;
				}
				MasterIngameCutinCharacters master2 = inGameCutIn._master;
				return _inGameCutInVoiceGroupIds[master2.id].All(IsAlreadyRead);
			}
			global::CP.LogUtility.LogError("汎用カットインボイスの判定は行えません");
			return false;
		}

		public bool IsAlreadyRead(MasterCharacterArchiveVoiceModel characterArchiveVoice)
		{
			if (characterArchiveVoice != null)
			{
				return IsAlreadyRead(characterArchiveVoice.GroupId);
			}
			return false;
		}

		public bool IsAlreadyRead(int archiveVoiceGroupId)
		{
			global::Sekai.ApiData.UserLiveCharacterArchiveVoice data = _data;
			if (data != null)
			{
				global::System.Collections.Generic.List<int> characterArchiveVoiceGroupIds = data.characterArchiveVoiceGroupIds;
				if (characterArchiveVoiceGroupIds == null)
				{
					return false;
				}
				bool value = characterArchiveVoiceGroupIds.Contains(archiveVoiceGroupId);
				bool? flag = null;
				flag = value;
				return (uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u;
			}
			return false;
		}
	}
}
