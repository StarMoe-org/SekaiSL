#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
namespace CriWare.CriMana
{
	public static class Settings
	{
		public static void SetDecodeSkippingEnabled(bool enabled)
		{
			global::CriWare.CriManaPlugin.CRIWAREEB04B642(enabled);
		}
	}
}

#endif
