#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;

namespace CriWare
{
	public class CriFsBindRequest : CriFsRequest
	{
		public enum BindType
		{
			Cpk,
			Directory,
			File
		}

		public string path { get; private set; }

		public uint bindId { get; private set; }

		public CriFsBindRequest(BindType type, CriFsBinder targetBinder, CriFsBinder srcBinder, string path)
		{
			this.path = path;
			bindId = type switch
			{
				BindType.Cpk => targetBinder.BindCpk(srcBinder, path), 
				BindType.Directory => targetBinder.BindDirectory(srcBinder, path), 
				BindType.File => targetBinder.BindFile(srcBinder, path), 
				_ => throw new global::System.Exception("Invalid bind type."), 
			};
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Fs);
		}

		public override void Stop()
		{
		}

		public override void Update()
		{
			if (!isDone)
			{
				switch (CriFsBinder.GetStatus(bindId))
				{
				case CriFsBinder.Status.Analyze:
					return;
				case CriFsBinder.Status.Error:
					error = "Error occurred.";
					break;
				}
				DoneDelegate doneDelegate = base.doneDelegate;
				Done();
			}
		}

		protected override void Dispose(bool disposing)
		{
			CriDisposableObjectManager.Unregister(this);
		}
	}
}

#endif
