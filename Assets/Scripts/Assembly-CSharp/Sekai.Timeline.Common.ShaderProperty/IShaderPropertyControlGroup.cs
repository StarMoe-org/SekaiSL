namespace Sekai.Timeline.Common.ShaderProperty
{
	public interface IShaderPropertyControlGroup
	{
		int GetPropertyCount();

		IShaderProperty GetProperty(int index);
	}
}
