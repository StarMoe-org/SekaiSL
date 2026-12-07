using UnityEngine;

public class CustomLabelAttribute : global::UnityEngine.PropertyAttribute
{
	public readonly string Value;

	public CustomLabelAttribute(string value)
	{
		Value = value;
	}
}
