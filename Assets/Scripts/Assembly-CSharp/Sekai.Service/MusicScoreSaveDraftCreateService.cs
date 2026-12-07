using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class MusicScoreSaveDraftCreateService : MusicScoreSaveDraftServiceBase<global::Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest>
	{
		public MusicScoreSaveDraftCreateService(int slotNo, global::Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest request)
			: base(slotNo, request)
		{
		}

		protected override global::Sekai.APICaller<global::Sekai.ApiData.UserCustomMusicScoreDraftCreateRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse> CreateApi(long userId, int slotNo)
		{
			return new global::Sekai.Api.PostUserCustomMusicScoreDraftApi(userId, slotNo, _request);
		}
	}
}
