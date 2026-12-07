using System;
using System.Collections.Generic;
using UnityEngine;

namespace CP.Updatable
{
	public class UpdatableManager : global::UnityEngine.MonoBehaviour
	{
		private static UpdatableManager instance;

		private global::System.Collections.Generic.Dictionary<global::CP.Updatable.UpdateType, global::System.Collections.Generic.List<global::CP.Updatable.IUpdatable>> updatableProperties;

		private static bool isQuit;

		private static UpdatableManager Instance
		{
			get
			{
				if (!(instance != null))
				{
					instance = new global::UnityEngine.GameObject("UpdatableManager").AddComponent<UpdatableManager>();
					instance.Initialize();
				}
				return instance;
			}
		}

		private bool IsEmpty
		{
			get
			{
				int num;
				using (global::System.Collections.Generic.Dictionary<global::CP.Updatable.UpdateType, global::System.Collections.Generic.List<global::CP.Updatable.IUpdatable>>.ValueCollection.Enumerator enumerator = updatableProperties.Values.GetEnumerator())
				{
					while (true)
					{
						if (!enumerator.MoveNext())
						{
							num = 5;
							break;
						}
						if (enumerator.Current.Count < 1)
						{
							continue;
						}
						num = 4;
						break;
					}
				}
				return num != 4;
			}
		}

		private void Initialize()
		{
			updatableProperties = new global::System.Collections.Generic.Dictionary<global::CP.Updatable.UpdateType, global::System.Collections.Generic.List<global::CP.Updatable.IUpdatable>>();
			foreach (object value in global::System.Enum.GetValues(typeof(UpdateType)))
			{
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				UpdateType key = (UpdateType)value;
				updatableProperties[key] = new global::System.Collections.Generic.List<global::CP.Updatable.IUpdatable>();
			}
			UnityEngine.Object.DontDestroyOnLoad(this);
		}

		public static void Register(IUpdatable updatable)
		{
			if (!isQuit)
			{
				Instance.updatableProperties[updatable.UpdateType].Add(updatable);
			}
		}

		public static void Unregister(IUpdatable updatable)
		{
			if (!isQuit)
			{
				bool flag = Instance.updatableProperties[updatable.UpdateType].Remove(updatable);
				if (Instance.IsEmpty)
				{
					UnityEngine.Object.Destroy(Instance.gameObject);
					instance = null;
				}
			}
		}

		private void UpdateProperty(IUpdatable updatable)
		{
			if (updatable.IsUpdate())
			{
				updatable.OnUpdate();
			}
		}

		private void Update()
		{
			foreach (IUpdatable item in updatableProperties[UpdateType.Update])
			{
				UpdateProperty(item);
			}
		}

		private void LateUpdate()
		{
			foreach (IUpdatable item in updatableProperties[UpdateType.LateUpdate])
			{
				UpdateProperty(item);
			}
		}

		private void OnApplicationQuit()
		{
			isQuit = true;
		}
	}
}
