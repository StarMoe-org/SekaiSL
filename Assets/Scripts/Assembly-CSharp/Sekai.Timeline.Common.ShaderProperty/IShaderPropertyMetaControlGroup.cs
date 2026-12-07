namespace Sekai.Timeline.Common.ShaderProperty
{
	public interface IShaderPropertyMetaControlGroup
	{
		int GetControlGroupCount();

		IShaderPropertyControlGroup GetControlGroup(int index);
	}
}
