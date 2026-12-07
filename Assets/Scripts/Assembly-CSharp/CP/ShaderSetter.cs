using UnityEngine;

namespace CP
{
	public class ShaderSetter : global::UnityEngine.MonoBehaviour
	{
		public enum SetTiming
		{
			None,
			Awake,
			OnEnable,
			Start
		}

		[global::UnityEngine.SerializeField]
		private string shaderName;

		[global::UnityEngine.SerializeField]
		private SetTiming setTiming;

		private void Awake()
		{
			if (setTiming == SetTiming.Awake)
			{
				SetShader(shaderName);
			}
		}

		private void OnEnable()
		{
			if (setTiming == SetTiming.OnEnable)
			{
				SetShader(shaderName);
			}
		}

		private void Start()
		{
			if (setTiming == SetTiming.Start)
			{
				SetShader(shaderName);
			}
		}

		public void SetShader(string shader)
		{
			shaderName = shader;
			global::UnityEngine.Renderer component = gameObject.GetComponent<global::UnityEngine.Renderer>();
			if (!(component == null))
			{
				component.material.shader = global::UnityEngine.Shader.Find(shaderName);
			}
		}

		public void SetShader(global::UnityEngine.Shader shader)
		{
			global::UnityEngine.Renderer component = gameObject.GetComponent<global::UnityEngine.Renderer>();
			if (!(component == null))
			{
				component.material.shader = shader;
			}
		}
	}
}
