namespace UnityEngine.Rendering.Universal
{
	public class SekaiAdditionalCameraData : global::UnityEngine.MonoBehaviour
	{
		public bool IsFinalCamera { get; private set; }

		public void Setup(int cameraIndex, int cameraCount)
		{
			IsFinalCamera = cameraCount + -1 == cameraIndex;
		}
	}
}
