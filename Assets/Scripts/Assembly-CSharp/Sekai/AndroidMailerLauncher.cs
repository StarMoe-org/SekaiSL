using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Sekai.PluginBridge;

namespace Sekai
{
	public sealed class AndroidMailerLauncher : IMailerLauncher
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass2_0
		{
			public AndroidMailerLauncher _003C_003E4__this;

			public string toAddress;

			public string subject;

			public string body;

			public string attachmentFilePath;

			public global::System.Action onError;

			public global::System.Action onSuccess;
		}

		private readonly global::Sekai.PluginBridge.AndroidMailerLaunchPlugin _plugin;

		public AndroidMailerLauncher()
		{
			_plugin = new global::Sekai.PluginBridge.AndroidMailerLaunchPlugin();
		}

		public void Launch(string toAddress, string subject, string body, string attachmentFilePath, global::System.Action onSuccess, global::System.Action onError)
		{
			_003C_003Ec__DisplayClass2_0 obj = new _003C_003Ec__DisplayClass2_0
			{
				_003C_003E4__this = this,
				toAddress = toAddress,
				subject = subject,
				body = body,
				attachmentFilePath = attachmentFilePath,
				onError = onError,
				onSuccess = onSuccess
			};
			_003CLaunch_003Eg__launchMailer_007C2_0(ref obj);
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CLaunch_003Eg__launchMailer_007C2_0(ref _003C_003Ec__DisplayClass2_0 P_0)
		{
			global::System.Action action;
			if (_plugin.LaunchMailer(P_0.toAddress, P_0.subject, P_0.body, P_0.attachmentFilePath))
			{
				action = P_0.onSuccess;
				if (action == null)
				{
					return;
				}
			}
			else
			{
				action = P_0.onError;
				if (action == null)
				{
					return;
				}
			}
			action();
		}
	}
}
