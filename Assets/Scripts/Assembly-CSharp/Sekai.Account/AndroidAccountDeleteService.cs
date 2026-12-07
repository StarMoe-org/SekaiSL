using System;
using CP;

namespace Sekai.Account
{
	public sealed class AndroidAccountDeleteService : AccountDeleteServiceBase
	{
		public AndroidAccountDeleteService(global::System.Action onSucceeded, global::System.Action onFailed)
			: base(onSucceeded, onFailed)
		{
		}

		protected override void PrepareLinkedAccountConfirmation(global::System.Action<bool> onFinish)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SocialManager>.Instance.GetSignature(onFinish.Invoke);
		}
	}
}
