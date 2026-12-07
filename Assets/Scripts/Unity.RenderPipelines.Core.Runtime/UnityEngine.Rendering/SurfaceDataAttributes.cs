using System;

namespace UnityEngine.Rendering
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Field)]
	public class SurfaceDataAttributes : global::System.Attribute
	{
		public string[] displayNames;

		public bool isDirection;

		public bool sRGBDisplay;

		public FieldPrecision precision;

		public bool checkIsNormalized;

		public string preprocessor;

		public SurfaceDataAttributes(string displayName = "", bool isDirection = false, bool sRGBDisplay = false, FieldPrecision precision = FieldPrecision.Default, bool checkIsNormalized = false, string preprocessor = "")
		{
			displayNames = new string[1];
			displayNames[0] = displayName;
			this.preprocessor = preprocessor;
			this.isDirection = isDirection;
			this.sRGBDisplay = sRGBDisplay;
			this.precision = precision;
			this.checkIsNormalized = checkIsNormalized;
		}

		public SurfaceDataAttributes(string[] displayNames, bool isDirection = false, bool sRGBDisplay = false, FieldPrecision precision = FieldPrecision.Default, bool checkIsNormalized = false, string preprocessor = "")
		{
			this.displayNames = displayNames;
			this.preprocessor = preprocessor;
			this.isDirection = isDirection;
			this.sRGBDisplay = sRGBDisplay;
			this.precision = precision;
			this.checkIsNormalized = checkIsNormalized;
		}
	}
}
