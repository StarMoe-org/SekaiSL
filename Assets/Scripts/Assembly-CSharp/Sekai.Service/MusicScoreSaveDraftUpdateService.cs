using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class MusicScoreSaveDraftUpdateService : MusicScoreSaveDraftServiceBase<global::Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest>
	{
		public MusicScoreSaveDraftUpdateService(int slotNo, global::Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest request)
			: base(slotNo, request)
		{
		}

		protected override global::Sekai.APICaller<global::Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse> CreateApi(long userId, int slotNo)
		{
			return new global::Sekai.Api.PatchUserCustomMusicScoreDraftScoreUpdateApi(userId, slotNo, _request);
		}
	}
}
