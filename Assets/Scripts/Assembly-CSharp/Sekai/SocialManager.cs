using System;
using CP;

namespace Sekai
{
	public class SocialManager : global::CP.SingletonMonoBehaviour<global::Sekai.SocialManager>
	{
		private global::CP.SocialController controller;

		public global::CP.SocialController Controller => controller;

		public override void OnInitialize()
		{
			controller = new AndroidSocialController();
			controller.Initialize();
		}

		public void Login(global::System.Action<bool> onFinished)
		{
			controller.Login(onFinished);
		}

		public void Logout(global::System.Action<bool> onFinished)
		{
			controller.Logout(onFinished);
		}

		public void GetSignature(global::System.Action<bool> onFinished)
		{
			controller.GetSignature(onFinished);
		}

		public string GetInheritVerifyToken()
		{
			return controller.GetInheritVerifyToken();
		}
	}
}
