#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
namespace CriWare.CriMana
{
	public enum AlphaType
	{
		CompoOpaq,
		CompoAlphaFull,
		CompoAlpha3Step,
		CompoAlpha32Bit
	}
}

#endif
