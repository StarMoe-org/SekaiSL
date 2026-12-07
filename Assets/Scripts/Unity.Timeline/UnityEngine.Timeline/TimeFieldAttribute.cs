namespace UnityEngine.Timeline
{
	internal class TimeFieldAttribute : global::UnityEngine.PropertyAttribute
	{
		public enum UseEditMode
		{
			None,
			ApplyEditMode
		}

		public UseEditMode useEditMode { get; }

		public TimeFieldAttribute(UseEditMode useEditMode = UseEditMode.ApplyEditMode)
		{
			this.useEditMode = useEditMode;
		}
	}
}
