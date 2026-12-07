using CP.Extensions;
using MessagePack;




namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserProfileHonor
	{
		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("profileHonorType")]
		public string profileHonorType = string.Empty;

		[global::MessagePack.KeyAttribute("honorId")]
		public int honorId;

		[global::MessagePack.KeyAttribute("bondsHonorViewType")]
		public string bondsHonorViewType = string.Empty;

		[global::MessagePack.KeyAttribute("bondsHonorWordId")]
		public int bondsHonorWordId;

		[global::MessagePack.KeyAttribute("honorLevel")]
		public int honorLevel;

		[global::MessagePack.KeyAttribute("honorBackgroundId")]
		public int? honorBackgroundId;

		[global::MessagePack.KeyAttribute("honorWordId")]
		public int? honorWordId;

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		public bool useUnitVirtualSinger
		{
			get
			{
				
				
				
			 return default; }
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsEmpty
		{
			get
			{
				if (string.IsNullOrEmpty(profileHonorType))
				{
					return true;
				}
				return honorId == 0;
			}
		}

		public UserProfileHonor()
		{
			seq = 0;
			profileHonorType = string.Empty;
			honorId = 0;
			bondsHonorWordId = 0;
			
		}

		public UserProfileHonor(int seq, int honorId, int honorLevel, int? honorBackgroundId = null, int? honorWordId = null)
		{
			this.seq = seq;
			this.honorId = honorId;
			
			
			this.honorLevel = honorLevel;
			this.honorBackgroundId = honorBackgroundId;
			this.honorWordId = honorWordId;
		}

		public UserProfileHonor(int seq)
		{
			this.seq = seq;
			honorId = 0;
			profileHonorType = string.Empty;
			
			honorLevel = 0;
		}

		

		

		

		public UserProfileHonor(UserBondsHonor profileDataUserHonor)
		{
			
			honorId = profileDataUserHonor.bondsHonorId;
			honorLevel = profileDataUserHonor.level;
		}

		public UserProfileHonor(int seq, int honorId, int honorLevel, int wordId, bool reverse, bool useUnitVirtualSinger)
		{
			this.seq = seq;
			this.honorId = honorId;
			this.honorLevel = honorLevel;
			
			
			bondsHonorWordId = wordId;
		}
	}
}
