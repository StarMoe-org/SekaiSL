namespace Sekai.Rendering
{
	public class EffectDistortionManager
	{
		private static EffectDistortionManager _instance;

		public bool EnableUseEffectDistortion { get; set; }

		public static EffectDistortionManager Instance
		{
			get
			{
				EffectDistortionManager instance = _instance;
				if (instance == null)
				{
					_instance = new EffectDistortionManager();
					instance = _instance;
				}
				return instance;
			}
		}

		public static void Dispose()
		{
			if (_instance != null)
			{
				_instance = null;
			}
		}
	}
}
