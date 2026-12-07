using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class AssetBundleResource
	{
		public global::UnityEngine.AssetBundle Bundle;

		public AssetBundleElement Element;

		public string DataPath;

		public global::System.IO.Stream Stream;

		public void Unload(bool unloadLoadedAsset)
		{
			global::UnityEngine.AssetBundle bundle = Bundle;
			try
			{
				if (bundle != null)
				{
					Bundle.Unload(unloadLoadedAsset);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			CloseStream();
		}

		public void CloseStream()
		{
			global::System.IO.Stream stream = Stream;
			if (stream == null)
			{
				return;
			}
			try
			{
				stream.Dispose();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}
	}
}
