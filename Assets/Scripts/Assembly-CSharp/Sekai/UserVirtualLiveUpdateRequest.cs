using System;
using System.Collections.Generic;
using System.Linq;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveUpdateRequest
	{
		[global::MessagePack.KeyAttribute("requestId")]
		public string requestId;

		

		[global::MessagePack.KeyAttribute("privateRoomMemberCount")]
		public int privateRoomMemberCount;

		[global::MessagePack.KeyAttribute("userVirtualLiveAction")]
		public UserVirtualLiveAction userVirtualLiveAction;

		[global::MessagePack.KeyAttribute("virtualLiveTransactionId")]
		public string virtualLiveTransactionId;

		[global::MessagePack.KeyAttribute("virtualLiveRoomId")]
		public string virtualLiveRoomId;

		[global::MessagePack.KeyAttribute("virtualLivePlatformName")]
		public string virtualLivePlatformName;

		[global::MessagePack.KeyAttribute("musicPlays")]
		public MusicPlay[] musicPlays;

		[global::MessagePack.KeyAttribute("loadingTimes")]
		public LoadingTime[] loadingTimes;

		[global::MessagePack.KeyAttribute("streamingLiveChapterId")]
		public int? streamingLiveChapterId;

		public void DeepCopy(UserVirtualLiveUpdateRequest target)
		{
			
			requestId = target.requestId;
			musicPlays = null;
			loadingTimes = null;
			this.userVirtualLiveAction = null;
			
			
			{
				
			}
			
			MusicPlay[] array3 = target.musicPlays;
			if (array3 != null)
			{
				musicPlays = new MusicPlay[array3.Length];
				MusicPlay[] array4 = musicPlays;
				int num = 0;
				long num2 = 0L;
				while (num < array4.Length)
				{
					MusicPlay musicPlay = new MusicPlay();
					MusicPlay[] array5 = target.musicPlays;
					if ((uint)num >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MusicPlay musicPlay2 = array5[(nint)num2];
					musicPlay.musicId = musicPlay2.musicId;
					musicPlay.musicTrackType = musicPlay2.musicTrackType;
					MusicPlay[] array6 = target.musicPlays;
					if ((uint)num >= (uint)array6.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					musicPlay.playStartAt = array6[(nint)num2].playStartAt;
					object obj = musicPlay;
					if (((!array4.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) != null)
					{
						if ((uint)num >= (uint)array4.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array4[(nint)num2] = musicPlay;
						array4 = musicPlays;
						num++;
						num2++;
						continue;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			LoadingTime[] array7 = target.loadingTimes;
			if (array7 != null)
			{
				loadingTimes = new LoadingTime[array7.Length];
				LoadingTime[] array8 = loadingTimes;
				int num3 = 0;
				long num4 = 0L;
				while (num3 < array8.Length)
				{
					LoadingTime loadingTime = new LoadingTime();
					LoadingTime[] array9 = target.loadingTimes;
					if ((uint)num3 >= (uint)array9.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					LoadingTime loadingTime2 = array9[(nint)num4];
					long startAt = loadingTime2.startAt;
					long endAt = loadingTime2.endAt;
					loadingTime.startAt = startAt;
					loadingTime.endAt = endAt;
					object obj2 = loadingTime;
					if (((!array8.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					if ((uint)num3 >= (uint)array8.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array8[(nint)num4] = loadingTime;
					array8 = loadingTimes;
					num3++;
					num4++;
				}
			}
			if (target.userVirtualLiveAction != null)
			{
				this.userVirtualLiveAction = new UserVirtualLiveAction();
				UserVirtualLiveAction userVirtualLiveAction = target.userVirtualLiveAction;
				UserVirtualLiveAction userVirtualLiveAction2 = this.userVirtualLiveAction;
				int jumpCount = userVirtualLiveAction.jumpCount;
				int commentCount = userVirtualLiveAction.commentCount;
				userVirtualLiveAction2.jumpCount = jumpCount;
				userVirtualLiveAction2.commentCount = commentCount;
				userVirtualLiveAction2.stampUsages = new global::System.Collections.Generic.List<global::Sekai.UserStampUsage>(userVirtualLiveAction.stampUsages);
				UserVirtualLiveAction userVirtualLiveAction3 = target.userVirtualLiveAction;
				this.userVirtualLiveAction.avatarMotionUsages = new global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionUsage>(userVirtualLiveAction3.avatarMotionUsages);
				UserVirtualLiveAction userVirtualLiveAction4 = target.userVirtualLiveAction;
				this.userVirtualLiveAction.penlightColorChangeUsages = new global::System.Collections.Generic.List<global::Sekai.UserPenlightColorUsage>(userVirtualLiveAction4.penlightColorChangeUsages);
			}
			virtualLiveTransactionId = target.virtualLiveTransactionId;
			virtualLiveRoomId = target.virtualLiveRoomId;
			virtualLivePlatformName = target.virtualLivePlatformName;
			privateRoomMemberCount = target.privateRoomMemberCount;
		}
	}
}
