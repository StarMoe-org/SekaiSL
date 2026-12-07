using System;
using CP;
using Sekai.Extensions;

namespace Sekai
{
	public class BlockUserViewData
	{
		public string Name { get; }

		public string Comment { get; }

		public CardThumbnailViewDataBase LeaderCardInfo { get; }

		public UserProfileHonor[] HonorInfoes { get; }

		public UserHonorMission[] UserHonorMissions { get; }

		public long UserId { get; }

		public PlayerFrameModel PlayerFrameModel { get; }

		public BlockUserViewData(UserBlockData data)
		{
			UserId = data.opponentUserId;
			Name = data.opponentUserFriendProfile.name;
			Comment = data.opponentUserFriendProfile.userProfile.word;
			UserCard userCard = data.opponentUserFriendProfile.userCard;
			LeaderCardInfo = ((!global::CP.GameObjectUtility.IsNull(userCard)) ? new CardThumbnailViewDataBase(userCard) : null);
			HonorInfoes = ((!data.opponentUserFriendProfile.userProfileHonors.IsNullOrEmpty()) ? data.opponentUserFriendProfile.userProfileHonors : global::System.Array.Empty<UserProfileHonor>());
			UserHonorMissions = data.opponentUserFriendProfile.userHonorMissions;
			PlayerFrameModel = ((!data.opponentUserFriendProfile.userPlayerFrames.IsNullOrEmpty()) ? new PlayerFrameModel(data.opponentUserFriendProfile.userPlayerFrames[0]) : new PlayerFrameModel(0, PlayerFrameAttachStatus.none));
		}
	}
}
