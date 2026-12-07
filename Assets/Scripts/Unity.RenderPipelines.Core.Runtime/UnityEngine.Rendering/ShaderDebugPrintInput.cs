namespace UnityEngine.Rendering
{
	public struct ShaderDebugPrintInput
	{
		public global::UnityEngine.Vector2 pos { get; set; }

		public bool leftDown { get; set; }

		public bool rightDown { get; set; }

		public bool middleDown { get; set; }

		public string String()
		{
			object[] array = new object[5] { pos.x, pos.y, leftDown, rightDown, null };
			object obj = middleDown;
			if (obj != null)
			{
				array[4] = obj;
				return string.Format("Mouse: {0}x{1}  Btns: Left:{2} Right:{3} Middle:{4} ", array);
			}
			array[4] = obj;
			return string.Format("Mouse: {0}x{1}  Btns: Left:{2} Right:{3} Middle:{4} ", array);
		}
	}
}
