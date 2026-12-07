#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System.IO;

namespace CriWare
{
	public class CriFsWebInstallRequest : CriFsInstallRequest
	{
		private CriFsWebInstaller installer;

		private uint crc32;

		private bool crc32_set;

		public override void Stop()
		{
			installer?.Stop();
		}

		public bool GetCRC32(out uint ret_val)
		{
			ret_val = crc32;
			return crc32_set;
		}

		public CriFsWebInstallRequest(string srcPath, string dstPath, DoneDelegate doneDelegate)
		{
			global::System.IO.File.Delete(dstPath);
			sourcePath = srcPath;
			destinationPath = dstPath;
			base.doneDelegate = doneDelegate;
			progress = 0f;
			CriFsWebInstaller criFsWebInstaller = (installer = new CriFsWebInstaller());
			CriFsWebInstaller criFsWebInstaller2 = installer;
			criFsWebInstaller.Copy(srcPath, dstPath);
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Fs);
		}

		public override void Update()
		{
			CriFsWebInstaller criFsWebInstaller = installer;
			if (criFsWebInstaller == null)
			{
				return;
			}
			CriFsWebInstaller.StatusInfo statusInfo = criFsWebInstaller.GetStatusInfo();
			progress = (float)statusInfo.receivedSize / ((statusInfo.contentsSize <= 0L) ? 1f : ((float)statusInfo.contentsSize));
			if (statusInfo.status != CriFsWebInstaller.Status.Busy)
			{
				if (statusInfo.status == CriFsWebInstaller.Status.Error)
				{
					progress = -1f;
					error = "[CriFsWebInstallerError]" + statusInfo.error;
				}
				if (statusInfo.status == CriFsWebInstaller.Status.Complete && CriFsWebInstaller.isCrcEnabled)
				{
					crc32_set = installer.GetCRC32(out crc32);
				}
				installer.Dispose();
				installer = null;
				DoneDelegate doneDelegate = base.doneDelegate;
				Done();
			}
		}

		protected override void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			CriFsWebInstaller criFsWebInstaller = installer;
			if (criFsWebInstaller != null)
			{
				criFsWebInstaller.Dispose();
				installer = null;
			}
		}
	}
}

#endif
