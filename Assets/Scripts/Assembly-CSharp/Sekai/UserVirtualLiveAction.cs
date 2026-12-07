using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserVirtualLiveAction
	{
		[global::MessagePack.KeyAttribute("stampUsages")]
		public global::System.Collections.Generic.List<global::Sekai.UserStampUsage> stampUsages;

		[global::MessagePack.KeyAttribute("avatarMotionUsages")]
		public global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionUsage> avatarMotionUsages;

		[global::MessagePack.KeyAttribute("penlightColorChangeUsages")]
		public global::System.Collections.Generic.List<global::Sekai.UserPenlightColorUsage> penlightColorChangeUsages;

		[global::MessagePack.KeyAttribute("jumpCount")]
		public int jumpCount;

		[global::MessagePack.KeyAttribute("commentCount")]
		public int commentCount;

		public bool Equals(UserVirtualLiveAction target)
		{
			global::System.Collections.Generic.List<global::Sekai.UserStampUsage> list = stampUsages;
			global::System.Collections.Generic.List<global::Sekai.UserStampUsage> list2 = target.stampUsages;
			int count = list.Count;
			if (count == list2.Count)
			{
				if (count < 1)
				{
					goto IL_011e;
				}
				int num = 0;
				while (list[num].Equals(target.stampUsages[num]))
				{
					list = stampUsages;
					if (num + 1 >= list.Count)
					{
						goto IL_011e;
					}
					num++;
				}
			}
			return false;
			IL_011e:
			global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionUsage> list3 = avatarMotionUsages;
			global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionUsage> list4 = target.avatarMotionUsages;
			int count2 = list3.Count;
			if (count2 == list4.Count)
			{
				if (count2 < 1)
				{
					goto IL_023c;
				}
				int num2 = 0;
				while (list3[num2].Equals(target.avatarMotionUsages[num2]))
				{
					list3 = avatarMotionUsages;
					if (num2 + 1 >= list3.Count)
					{
						goto IL_023c;
					}
					num2++;
				}
			}
			return false;
			IL_035a:
			if (jumpCount != target.jumpCount)
			{
				return false;
			}
			return commentCount == target.commentCount;
			IL_023c:
			global::System.Collections.Generic.List<global::Sekai.UserPenlightColorUsage> list5 = penlightColorChangeUsages;
			global::System.Collections.Generic.List<global::Sekai.UserPenlightColorUsage> list6 = target.penlightColorChangeUsages;
			int count3 = list5.Count;
			if (count3 == list6.Count)
			{
				if (count3 < 1)
				{
					goto IL_035a;
				}
				int num3 = 0;
				while (list5[num3].Equals(target.penlightColorChangeUsages[num3]))
				{
					list5 = penlightColorChangeUsages;
					if (num3 + 1 >= list5.Count)
					{
						goto IL_035a;
					}
					num3++;
				}
			}
			return false;
		}
	}
}
