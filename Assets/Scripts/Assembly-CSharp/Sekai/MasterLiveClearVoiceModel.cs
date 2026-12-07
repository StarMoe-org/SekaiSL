using System;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public sealed class MasterLiveClearVoiceModel
	{
		private readonly global::Sekai.ApiData.MasterLiveClearVoice _master;

		public int Id => _master.id;

		public int GameCharacterUnitId => _master.gameCharacterUnitId;

		public LiveClearVoiceType VoiceType { get; }

		public string VoiceFileName => _master.voiceFileName;

		public bool IsNextGrade => _master.isNextGrade;

		public MasterLiveClearVoiceModel(int liveClearVoiceId)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLiveClearVoice(liveClearVoiceId))
		{
		}

		public MasterLiveClearVoiceModel(global::Sekai.ApiData.MasterLiveClearVoice master)
		{
			if (master != null)
			{
				_master = master;
				VoiceType = ConvertVoiceType();
			}
			else
			{
				global::CP.LogUtility.LogError("MasterLiveClearVoiceがnullです");
			}
		}

		private LiveClearVoiceType ConvertVoiceType()
		{
			if (global::System.Enum.TryParse<LiveClearVoiceType>(_master.liveClearVoiceType, ignoreCase: true, out var result))
			{
				return result;
			}
			global::CP.LogUtility.LogError("不正なタグ種別です > " + _master.liveClearVoiceType);
			return LiveClearVoiceType.rank_d;
		}
	}
}
