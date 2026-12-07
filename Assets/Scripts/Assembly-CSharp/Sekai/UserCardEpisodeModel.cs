using System;
using CP;

namespace Sekai
{
	public class UserCardEpisodeModel
	{
		private UserCardEpisode userData;

		private bool _IsLockedScenario;

		public int CardEpisodeId => userData?.cardEpisodeId ?? 0;

		public bool IsSkipped
		{
			get
			{
				
				return false;
			}
		}

		

		

		

		

		public bool IsLockedScenario => _IsLockedScenario;

		public UserCardEpisodeModel(UserCardEpisode userData)
		{
			this.userData = userData;
			if (userData == null)
			{
				return;
			}
			string scenarioStatus = userData.scenarioStatus;
			
			string[] scenarioStatusReasons = userData.scenarioStatusReasons;
			
			if (scenarioStatusReasons != null)
			{
				
				if (scenarioStatusReasons == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			else
			{
				
			}
			
			UserResource[] array2 = ((userData.cardEpisodeId == 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardEpisode(userData.cardEpisodeId)?.costs);
			
			{
				_IsLockedScenario = true;
			}
		}
	}
}
