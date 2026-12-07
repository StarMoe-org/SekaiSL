#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
namespace CriWare
{
	public class CriFsLoadFileRequest : CriFsRequest
	{
		private enum Phase
		{
			Stop,
			Bind,
			Load,
			Done,
			Error
		}

		private Phase phase;

		private CriFsBinder refBinder;

		private CriFsBinder newBinder;

		private uint bindId;

		private CriFsLoader loader;

		private int readUnitSize;

		private long fileSize;

		public string path { get; private set; }

		public byte[] bytes { get; private set; }

		public CriFsLoadFileRequest(CriFsBinder srcBinder, string path, DoneDelegate doneDelegate, int readUnitSize)
		{
			this.path = path;
			base.doneDelegate = doneDelegate;
			this.readUnitSize = readUnitSize;
			Phase phase;
			if (srcBinder != null)
			{
				newBinder = null;
				refBinder = srcBinder;
				phase = (((ulong)(fileSize = srcBinder.GetFileSize(path)) >> 63 << 63 != 0L) ? Phase.Error : Phase.Load);
			}
			else
			{
				newBinder = new CriFsBinder();
				refBinder = newBinder;
				bindId = newBinder.BindFile(null, path);
				phase = Phase.Bind;
			}
			this.phase = phase;
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Fs);
		}

		protected override void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			CriFsLoader criFsLoader = loader;
			if (criFsLoader != null)
			{
				criFsLoader.Dispose();
				loader = null;
			}
			CriFsBinder criFsBinder = newBinder;
			if (criFsBinder != null)
			{
				criFsBinder.Dispose();
				newBinder = null;
			}
			bytes = null;
		}

		public override void Stop()
		{
			if (phase == Phase.Load)
			{
				loader?.Stop();
			}
		}

		public override void Update()
		{
			Phase phase = this.phase;
			if (phase == Phase.Bind)
			{
				UpdateBinder();
				phase = this.phase;
			}
			if (phase == Phase.Load)
			{
				UpdateLoader();
				phase = this.phase;
			}
			if (phase == Phase.Error)
			{
				OnError();
			}
		}

		private void UpdateBinder()
		{
			Phase phase;
			switch (CriFsBinder.GetStatus(bindId))
			{
			case CriFsBinder.Status.Analyze:
				return;
			case CriFsBinder.Status.Complete:
				phase = (((ulong)(fileSize = refBinder.GetFileSize(path)) >> 63 << 63 == 0L) ? Phase.Load : Phase.Error);
				break;
			default:
				fileSize = -1L;
				phase = Phase.Error;
				break;
			}
			this.phase = phase;
		}

		private void UpdateLoader()
		{
			CriFsLoader criFsLoader = loader;
			if (criFsLoader == null)
			{
				loader = new CriFsLoader();
				loader.SetReadUnitSize(readUnitSize);
				bytes = new byte[(int)fileSize];
				loader.Load(loadSize: fileSize, path: path, buffer: bytes, binder: refBinder, fileOffset: 0L);
				criFsLoader = loader;
			}
			CriFsLoader.Status status = criFsLoader.GetStatus();
			if (status != CriFsLoader.Status.Error)
			{
				switch (status)
				{
				case CriFsLoader.Status.Loading:
					return;
				case CriFsLoader.Status.Stop:
					bytes = null;
					break;
				}
				CriFsLoader criFsLoader2 = loader;
				phase = Phase.Done;
				criFsLoader2.Dispose();
				loader = null;
				CriFsBinder criFsBinder = newBinder;
				if (criFsBinder != null)
				{
					criFsBinder.Dispose();
					newBinder = null;
				}
				DoneDelegate doneDelegate = base.doneDelegate;
				Done();
			}
			else
			{
				phase = Phase.Error;
			}
		}

		private void OnError()
		{
			bytes = null;
			error = "Error occurred.";
			refBinder = null;
			CriFsBinder criFsBinder = newBinder;
			if (criFsBinder != null)
			{
				criFsBinder.Dispose();
				newBinder = null;
			}
			CriFsLoader criFsLoader = loader;
			if (criFsLoader != null)
			{
				criFsLoader.Dispose();
				loader = null;
			}
			DoneDelegate doneDelegate = base.doneDelegate;
			phase = Phase.Done;
			Done();
		}
	}
}

#endif
