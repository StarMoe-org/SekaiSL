using System.Collections.Generic;
using UnityEngine;

namespace CP
{
	public class TweenProcessor : global::UnityEngine.MonoBehaviour
	{
		private static int DefaultBufferSize = 256;

		private static int DefaultReserveBufferSize = 64;

		private static TweenProcessor instantce = null;

		private global::System.Collections.Generic.HashSet<global::CP.Tween> tweens;

		private global::System.Collections.Generic.HashSet<global::CP.Tween> addReserve;

		private global::System.Collections.Generic.HashSet<global::CP.Tween> removeReserve;

		private bool isUpdating;

		private static TweenProcessor Instance
		{
			get
			{
				if (instantce == null)
				{
					global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(typeof(TweenProcessor).Name);
					instantce = gameObject.AddComponent<TweenProcessor>();
					instantce.Init();
					gameObject.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
				}
				return instantce;
			}
		}

		public static void Add(Tween tween)
		{
			TweenProcessor instance = Instance;
			((!instance.isUpdating) ? instance.tweens : instance.addReserve).Add(tween);
		}

		private void Init()
		{
			tweens = new global::System.Collections.Generic.HashSet<global::CP.Tween>(new Tween[DefaultBufferSize]);
			tweens.Clear();
			Tween[] collection = new Tween[DefaultReserveBufferSize];
			addReserve = new global::System.Collections.Generic.HashSet<global::CP.Tween>(collection);
			addReserve.Clear();
			removeReserve = new global::System.Collections.Generic.HashSet<global::CP.Tween>(collection);
			removeReserve.Clear();
			isUpdating = false;
		}

		private void Update()
		{
			isUpdating = true;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			foreach (Tween tween in tweens)
			{
				tween.Update(deltaTime);
			}
			global::System.Collections.Generic.HashSet<global::CP.Tween> hashSet = addReserve;
			isUpdating = false;
			if (hashSet.Count >= 1)
			{
				foreach (Tween item in hashSet)
				{
					bool flag = tweens.Add(item);
				}
				addReserve.Clear();
			}
			foreach (Tween tween2 in tweens)
			{
				if (tween2.State == TweenState.Done)
				{
					bool flag2 = removeReserve.Add(tween2);
				}
			}
			global::System.Collections.Generic.HashSet<global::CP.Tween> hashSet2 = removeReserve;
			if (hashSet2.Count <= 0)
			{
				return;
			}
			foreach (Tween item2 in hashSet2)
			{
				bool flag3 = tweens.Remove(item2);
			}
			removeReserve.Clear();
		}
	}
}
