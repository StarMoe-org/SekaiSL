using System;
using CP;

namespace Sekai
{
	public class UserPlatformAccountLinkageModel
	{
		public enum ProviderType
		{
			unknown,
			apple,
			google
		}

		private readonly UserPlatforms _userData;

		public ProviderType Provider { get; }

		public UserPlatformAccountLinkageModel(UserPlatforms userData)
		{
			_userData = userData;
			Provider = ParseProviderType();
		}

		private ProviderType ParseProviderType()
		{
			if (global::System.Enum.TryParse<ProviderType>(_userData.provider, out var result))
			{
				return result;
			}
			global::CP.LogUtility.LogError("不正な種別です > provider : " + _userData.provider);
			return ProviderType.unknown;
		}
	}
}
