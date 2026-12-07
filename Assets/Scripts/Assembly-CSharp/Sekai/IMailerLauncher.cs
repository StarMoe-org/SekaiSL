using System;

namespace Sekai
{
	public interface IMailerLauncher
	{
		void Launch(string toAddress, string subject, string body, string attachmentFilePath, global::System.Action onSuccess, global::System.Action onError);
	}
}
