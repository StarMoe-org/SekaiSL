#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using UnityEngine;

namespace CriWare
{
	public class CriFsLoadAssetBundleRequest : CriFsRequest
	{
		private CriFsLoadFileRequest loadFileReq;

		private global::UnityEngine.AssetBundleCreateRequest assetBundleReq;

		public string path { get; private set; }

		public global::UnityEngine.AssetBundle assetBundle { get; private set; }

		public CriFsLoadAssetBundleRequest(CriFsBinder binder, string path, int readUnitSize)
		{
			this.path = path;
			loadFileReq = CriFsUtility.LoadFile(binder, path, readUnitSize);
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Fs);
		}

		public override void Update()
		{
			CriFsLoadFileRequest criFsLoadFileRequest = loadFileReq;
			if (criFsLoadFileRequest != null)
			{
				if (criFsLoadFileRequest.isDone)
				{
					if (criFsLoadFileRequest.error != null)
					{
						error = "Error occurred.";
						DoneDelegate doneDelegate = base.doneDelegate;
						Done();
					}
					else
					{
						assetBundleReq = global::UnityEngine.AssetBundle.LoadFromMemoryAsync(criFsLoadFileRequest.bytes);
					}
					loadFileReq.Dispose();
					loadFileReq = null;
				}
				return;
			}
			global::UnityEngine.AssetBundleCreateRequest assetBundleCreateRequest = assetBundleReq;
			if (assetBundleCreateRequest != null)
			{
				if (assetBundleCreateRequest.isDone)
				{
					assetBundle = assetBundleReq.assetBundle;
					DoneDelegate doneDelegate2 = base.doneDelegate;
					Done();
				}
			}
			else
			{
				DoneDelegate doneDelegate3 = base.doneDelegate;
				Done();
			}
		}

		protected override void Dispose(bool disposing)
		{
			bool flag = CriDisposableObjectManager.Unregister(this);
			CriFsLoadFileRequest criFsLoadFileRequest = loadFileReq;
			if (criFsLoadFileRequest != null)
			{
				criFsLoadFileRequest.Dispose();
				loadFileReq = null;
			}
		}
	}
}

#endif
