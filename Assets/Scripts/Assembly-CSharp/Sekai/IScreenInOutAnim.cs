using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public interface IScreenInOutAnim
	{
		void Play(global::System.Action callback);

		global::Cysharp.Threading.Tasks.UniTask Play(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken));

		void Setup(global::UnityEngine.GameObject obj);

		void SetVector(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 end);

		void SetValue(float start, float end);

		void Destory();
	}
}
