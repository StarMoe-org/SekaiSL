#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
namespace CriWare
{
	public class CriFsInstallRequestLegacy : CriFsInstallRequest
	{
		private CriFsInstaller installer;

		public override void Stop()
		{
			installer?.Stop();
		}

		public CriFsInstallRequestLegacy(CriFsBinder srcBinder, string srcPath, string dstPath, DoneDelegate doneDelegate, int installBufferSize)
		{
			sourcePath = srcPath;
			destinationPath = dstPath;
			base.doneDelegate = doneDelegate;
			progress = 0f;
			installer = new CriFsInstaller();
			installer.Copy(srcBinder, srcPath, dstPath, installBufferSize);
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Fs);
		}

		public override void Update()
		{
			CriFsInstaller criFsInstaller = installer;
			if (criFsInstaller != null)
			{
				float num = criFsInstaller.GetProgress();
				CriFsInstaller criFsInstaller2 = installer;
				progress = num;
				switch (criFsInstaller2.GetStatus())
				{
				case CriFsInstaller.Status.Busy:
					return;
				case CriFsInstaller.Status.Error:
					progress = -1f;
					error = "Error occurred.";
					break;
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
			CriFsInstaller criFsInstaller = installer;
			if (criFsInstaller != null)
			{
				criFsInstaller.Dispose();
				installer = null;
			}
		}
	}
}

#endif
