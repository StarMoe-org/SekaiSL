using System;
using System.Collections;
using UnityEngine;

namespace Sekai
{
	public interface IMapResourceCacheData
	{
		void Init(int id);

		void Init(string id);

		void Destroy();

		bool LoadBundle();

		global::System.Collections.IEnumerator LoadBundleAsync(global::UnityEngine.MonoBehaviour parent, global::System.Action onError);

		bool LoadResource();

		global::System.Collections.IEnumerator LoadResourceAsync(global::UnityEngine.MonoBehaviour parent, global::System.Action onError);
	}
}
