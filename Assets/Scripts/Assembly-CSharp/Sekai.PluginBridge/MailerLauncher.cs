using System;

namespace Sekai.PluginBridge
{
	public sealed class MailerLauncher
	{
		private readonly global::Sekai.IMailerLauncher _currentMailerLauncher;

		public MailerLauncher(global::Sekai.IMailerLauncher _mailerLauncher)
		{
			_currentMailerLauncher = _mailerLauncher;
		}

		public void Launch(string toAddress, string subject, string body, string attachmentFilePath, global::System.Action onSuccess, global::System.Action onError)
		{
			_currentMailerLauncher.Launch(toAddress, subject, body, attachmentFilePath, onSuccess, onError);
		}
	}
}
