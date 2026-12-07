namespace Sekai.Timeline.Common
{
	public interface IDeepCopy<out T>
	{
		T DeepCopy();
	}
}
