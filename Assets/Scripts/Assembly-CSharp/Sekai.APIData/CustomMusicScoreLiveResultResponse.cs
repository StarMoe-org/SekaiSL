using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class CustomMusicScoreLiveResultResponse
	{
		[global::MessagePack.KeyAttribute("userCustomMusicScoreLiveResult")]
		public UserCustomMusicScoreLiveResultResponse userCustomMusicScoreLiveResult;

		[global::MessagePack.KeyAttribute("officialMusicScoreLiveResult")]
		public OfficialMusicScoreLiveResultResponse officialMusicScoreLiveResult;

		public string GetCustomScoreId()
		{
			UserCustomMusicScoreLiveResultResponse userCustomMusicScoreLiveResultResponse = userCustomMusicScoreLiveResult;
			string customMusicScoreId;
			if (userCustomMusicScoreLiveResultResponse != null)
			{
				customMusicScoreId = userCustomMusicScoreLiveResultResponse.customMusicScoreId;
				if (customMusicScoreId != null)
				{
					return customMusicScoreId;
				}
			}
			OfficialMusicScoreLiveResultResponse officialMusicScoreLiveResultResponse = officialMusicScoreLiveResult;
			if (officialMusicScoreLiveResultResponse == null)
			{
				return null;
			}
			customMusicScoreId = officialMusicScoreLiveResultResponse.customMusicScoreId;
			return customMusicScoreId;
		}
	}
}
