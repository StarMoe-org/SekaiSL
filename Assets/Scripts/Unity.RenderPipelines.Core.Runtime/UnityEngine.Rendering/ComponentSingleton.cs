namespace UnityEngine.Rendering
{
	public static class ComponentSingleton<TType> where TType : global::UnityEngine.Component
	{
		private static TType s_Instance;

		public static TType instance
		{
			get
			{
				if (s_Instance == null)
				{
					global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("Default " + typeof(TType).Name);
					gameObject.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
					global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
					gameObject.SetActive(value: false);
					s_Instance = gameObject.AddComponent<TType>();
				}
				return s_Instance;
			}
		}

		public static void Release()
		{
			if (s_Instance != null)
			{
				TType val = s_Instance;
				CoreUtils.Destroy(val.gameObject);
				s_Instance = null;
			}
		}
	}
}
