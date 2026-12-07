using Sekai.Api;
using Sekai.ApiData;

namespace Sekai.Service
{
	public sealed class MusicScoreSaveDraftDeleteService : MusicScoreSaveDraftServiceBase<global::Sekai.EmptyRequest>
	{
		public MusicScoreSaveDraftDeleteService(int slotNo)
			: base(slotNo, new global::Sekai.EmptyRequest())
		{
		}

		protected override global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserCustomMusicScoreDraftListResponse> CreateApi(long userId, int slotNo)
		{
			return new global::Sekai.Api.DeleteUserCustomMusicScoreDraftApi(userId, slotNo);
		}
	}
}
