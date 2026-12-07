using System.Collections.Generic;

namespace UnityEngine.Rendering.LookDev
{
	public interface IDataProvider
	{
		global::System.Collections.Generic.IEnumerable<string> supportedDebugModes { get; }

		void FirstInitScene(StageRuntimeInterface stage);

		void UpdateSky(global::UnityEngine.Camera camera, Sky sky, StageRuntimeInterface stage);

		void UpdateDebugMode(int debugIndex);

		void GetShadowMask(ref global::UnityEngine.RenderTexture output, StageRuntimeInterface stage);

		void OnBeginRendering(StageRuntimeInterface stage);

		void OnEndRendering(StageRuntimeInterface stage);

		void Cleanup(StageRuntimeInterface SRI);
	}
}
