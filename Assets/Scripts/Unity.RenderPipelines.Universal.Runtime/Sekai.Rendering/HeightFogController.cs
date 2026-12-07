using UnityEngine;

namespace Sekai.Rendering
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshFilter))]
	[global::UnityEngine.DefaultExecutionOrder(1)]
	[global::UnityEngine.ExecuteAlways]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshRenderer))]
	public class HeightFogController : global::UnityEngine.MonoBehaviour, IHeightFogController
	{
		private class HeightFogPropertyId
		{
			public readonly int fogAxisOptionId = global::UnityEngine.Shader.PropertyToID("_FogAxisOption");

			public readonly int fogLayersModeId = global::UnityEngine.Shader.PropertyToID("_FogLayersMode");

			public readonly int directionalDirId = global::UnityEngine.Shader.PropertyToID("_DirectionalDir");

			public readonly int fogIntensityId = global::UnityEngine.Shader.PropertyToID("_FogIntensity");

			public readonly int distanceColorStartId = global::UnityEngine.Shader.PropertyToID("_DistanceColorStart");

			public readonly int distanceColorEndId = global::UnityEngine.Shader.PropertyToID("_DistanceColorEnd");

			public readonly int distanceColorDuoId = global::UnityEngine.Shader.PropertyToID("_DistanceColorDuo");

			public readonly int distanceStartId = global::UnityEngine.Shader.PropertyToID("_DistanceStart");

			public readonly int distanceEndId = global::UnityEngine.Shader.PropertyToID("_DistanceEnd");

			public readonly int heightParamsId = global::UnityEngine.Shader.PropertyToID("_HeightParams");

			public readonly int directionalIntensityId = global::UnityEngine.Shader.PropertyToID("_DirectionalIntensity");

			public readonly int noiseParamsId = global::UnityEngine.Shader.PropertyToID("_NoiseParams");

			public readonly int noiseSpeedId = global::UnityEngine.Shader.PropertyToID("_NoiseSpeed");

			public readonly int noiseDistanceEndId = global::UnityEngine.Shader.PropertyToID("_NoiseDistanceEnd");

			public readonly int currentTime = global::UnityEngine.Shader.PropertyToID("_CurrentTime");
		}

		private class HeightFogShaderKeyword
		{
			public readonly string useNoise3D = "_USE_NOISE3D";
		}

		[global::UnityEngine.HeaderAttribute("全体パラメータ")]
		[global::UnityEngine.TooltipAttribute("フォグの強さ")]
		[global::UnityEngine.SerializeField]
		private float fogIntensity = 1f;

		[global::UnityEngine.TooltipAttribute("軸指定")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.SpaceAttribute(10f)]
		private HeightFogEnums.FogAxisMode fogAxisMode = HeightFogEnums.FogAxisMode.YAxis;

		[global::UnityEngine.TooltipAttribute("ブレンドモード 乗算or加算")]
		[global::UnityEngine.SerializeField]
		private HeightFogEnums.FogLayersMode fogLayersMode;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("パラメータ指定モード スクリプト上での直接指定or2つのマテリアルプリセットブレンド")]
		private HeightFogEnums.FogMode fogMode;

		[global::UnityEngine.TooltipAttribute("プリセットブレンド用マテリアル 昼")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material presetDay;

		[global::UnityEngine.TooltipAttribute("プリセットブレンド用マテリアル 夜")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material presetNight;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("プリセットブレンド率")]
		private float timeOfDay;

		[global::UnityEngine.HeaderAttribute("距離フォグパラメータ")]
		[global::UnityEngine.ColorUsageAttribute(false, false)]
		[global::UnityEngine.TooltipAttribute("距離フォグ 手前の色")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color distanceColorStart = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.75f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.ColorUsageAttribute(false, false)]
		[global::UnityEngine.TooltipAttribute("距離フォグ 奥の色")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color distanceColorEnd = new global::UnityEngine.Color
		{
			r = 0.75f,
			g = 1f,
			b = 1.25f,
			a = 1f
		};

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("距離フォグ色 ブレンド率")]
		[global::UnityEngine.SerializeField]
		private float distanceColorDuo;

		[global::UnityEngine.SpaceAttribute(20f)]
		[global::UnityEngine.TooltipAttribute("距離フォグ 開始位置")]
		[global::UnityEngine.SerializeField]
		private float distanceStart;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("距離フォグ 終了位置")]
		private float distanceEnd = 100f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("高さフォグ 開始位置")]
		[global::UnityEngine.HeaderAttribute("高さフォグパラメータ")]
		private float heightStart;

		[global::UnityEngine.TooltipAttribute("高さフォグ 終了位置")]
		[global::UnityEngine.SerializeField]
		private float heightEnd = 100f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("高さフォグ 奥の高さ")]
		[global::UnityEngine.SpaceAttribute(20f)]
		private float farDistanceHeight;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("高さフォグ オフセット")]
		private float farDistanceOffset;

		[global::UnityEngine.TooltipAttribute("DirectionalLightの影響度 補足:カラーはSekaiDirectionalLight.shadowColorに依存します")]
		[global::UnityEngine.RangeAttribute(0f, 5f)]
		[global::UnityEngine.HeaderAttribute("ライトパラメータ")]
		[global::UnityEngine.SerializeField]
		private float directionalIntensity;

		[global::UnityEngine.HeaderAttribute("ノイズパラメータ")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ノイズを使用するか")]
		[global::UnityEngine.HeaderAttribute("注:ノイズパラメータはタイムラインから変更できません")]
		private bool useNoise;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ノイズの強さ")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float noiseIntensity;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("ノイズの最小値")]
		private float noiseMin;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ノイズの最大値")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float noiseMax = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ノイズのサイズ")]
		private float noiseScale = 30f;

		[global::UnityEngine.TooltipAttribute("ノイズのスピード")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 noiseSpeed;

		[global::UnityEngine.SpaceAttribute(20f)]
		[global::UnityEngine.TooltipAttribute("ノイズ終了位置")]
		[global::UnityEngine.SerializeField]
		private float noiseDistanceEnd;

		[global::UnityEngine.HeaderAttribute("その他パラメータ")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ノイズの位置を固定するか")]
		private bool lockPositionAndScale;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("RenderQueue")]
		[global::UnityEngine.RangeAttribute(3000f, 3999f)]
		private int renderPriority;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("インスペクタの値を直接反映する")]
		[global::UnityEngine.HeaderAttribute("動作確認用")]
		private bool useDirectParams;

		private const float Far = 1f;

		private global::UnityEngine.Material _material;

		private global::UnityEngine.Camera _mainCamera;

		private global::UnityEngine.Transform _dirLightTrans;

		private HeightFogPropertyId _propertyId;

		private HeightFogShaderKeyword _keyword;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int version;

		public HeightFogEnums.FogMode FogMode => fogMode;

		public bool UseDirectParams()
		{
			return useDirectParams;
		}

		private void OnEnable()
		{
			ResetCamera();
			global::UnityEngine.MeshFilter component = gameObject.GetComponent<global::UnityEngine.MeshFilter>();
			if (component.sharedMesh == null)
			{
				component.sharedMesh = global::UnityEngine.Resources.GetBuiltinResource<global::UnityEngine.Mesh>("Sphere.fbx");
			}
			if (_material == null)
			{
				_material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Hidden/Sekai/Live/HeightFog"));
				_material.name = "HeightFog";
			}
			gameObject.GetComponent<global::UnityEngine.MeshRenderer>().sharedMaterial = _material;
			gameObject.GetComponent<global::UnityEngine.MeshRenderer>().enabled = true;
		}

		private void OnDisable()
		{
			gameObject.GetComponent<global::UnityEngine.MeshRenderer>().enabled = false;
		}

		private void Update()
		{
			switch (fogMode)
			{
			case HeightFogEnums.FogMode.UseScriptSettings:
				UpdateShaderParams();
				break;
			case HeightFogEnums.FogMode.UseTimeOfDay:
				if (presetDay != null)
				{
					if (presetNight != null)
					{
						_material.Lerp(presetDay, presetNight, timeOfDay);
						break;
					}
					global::UnityEngine.Debug.Log("プリセットがアタッチされていません.");
				}
				else
				{
					global::UnityEngine.Debug.Log("プリセットがアタッチされていません.");
				}
				break;
			}
		}

		private void LateUpdate()
		{
			if (!lockPositionAndScale)
			{
				UpdateFogSphereSize(1f);
				UpdateFogSpherePosition(_mainCamera.transform.position);
			}
		}

		public void OnDestroy()
		{
			bool isPlaying = global::UnityEngine.Application.isPlaying;
			global::UnityEngine.Material material = _material;
			if (isPlaying)
			{
				global::UnityEngine.Object.Destroy(material);
			}
			else
			{
				global::UnityEngine.Object.DestroyImmediate(material);
			}
		}

		public void Setup(global::UnityEngine.Camera camera, global::UnityEngine.Transform dirLightTrans)
		{
			_mainCamera = camera;
			_dirLightTrans = dirLightTrans;
			gameObject.layer = global::UnityEngine.LayerMask.NameToLayer("LiveMV");
			UpdateIntensity(fogIntensity);
			UpdateAxis(HeightFogEnums.FogAxisMode.XAxis);
			UpdateMultiplyDistanceAndHeight(fogLayersMode);
			UpdateLightParams(directionalIntensity);
			UpdateDistanceParams(distanceColorStart, distanceColorEnd, distanceColorDuo, distanceStart, distanceEnd);
			UpdateHeightParams(heightStart, heightEnd, farDistanceHeight, farDistanceOffset);
			UpdateNoiseParams(noiseIntensity, noiseMin, noiseMax, noiseScale, noiseSpeed, noiseDistanceEnd);
			_material.renderQueue = renderPriority;
		}

		public void ResetCamera()
		{
			if (_mainCamera == null)
			{
				_mainCamera = global::UnityEngine.Object.FindObjectOfType<global::UnityEngine.Camera>();
				if (_mainCamera == null)
				{
					global::UnityEngine.Debug.LogError("カメラがアタッチされていません.");
				}
			}
		}

		private void UpdateShaderParams()
		{
			if (useDirectParams)
			{
				UpdateIntensity(fogIntensity);
				UpdateAxis(HeightFogEnums.FogAxisMode.XAxis);
				UpdateMultiplyDistanceAndHeight(fogLayersMode);
				UpdateLightParams(directionalIntensity);
				UpdateDistanceParams(distanceColorStart, distanceColorEnd, distanceColorDuo, distanceStart, distanceEnd);
				UpdateHeightParams(heightStart, heightEnd, farDistanceHeight, farDistanceOffset);
				UpdateNoiseParams(noiseIntensity, noiseMin, noiseMax, noiseScale, noiseSpeed, noiseDistanceEnd);
				_material.renderQueue = renderPriority;
				UpdateTime((!global::UnityEngine.Application.isPlaying) ? global::UnityEngine.Time.realtimeSinceStartup : global::UnityEngine.Time.time);
			}
		}

		private void UpdateFogSphereSize(float size)
		{
			gameObject.transform.localScale = new global::UnityEngine.Vector3
			{
				x = size,
				y = size,
				z = size
			};
		}

		private void UpdateFogSpherePosition(global::UnityEngine.Vector3 position)
		{
			transform.position = position;
		}

		private void UpdateRenderQueue(int queue)
		{
			_material.renderQueue = queue;
		}

		public void UpdateIntensity(float fogIntensity)
		{
			HeightFogPropertyId propertyId = _propertyId;
			_material.SetFloat(propertyId.fogIntensityId, fogIntensity);
		}

		public void UpdateAxis(HeightFogEnums.FogAxisMode fogAxis)
		{
			HeightFogEnums.FogAxisMode fogAxisMode = this.fogAxisMode;
			global::UnityEngine.Material material;
			int fogAxisOptionId;
			float x;
			float y;
			float z;
			if (fogAxisMode != HeightFogEnums.FogAxisMode.ZAxis)
			{
				switch (fogAxisMode)
				{
				default:
					return;
				case HeightFogEnums.FogAxisMode.XAxis:
				{
					HeightFogPropertyId propertyId2 = _propertyId;
					material = _material;
					fogAxisOptionId = propertyId2.fogAxisOptionId;
					x = 1f;
					y = 0f;
					break;
				}
				case HeightFogEnums.FogAxisMode.YAxis:
				{
					HeightFogPropertyId propertyId = _propertyId;
					material = _material;
					fogAxisOptionId = propertyId.fogAxisOptionId;
					x = 0f;
					y = 1f;
					break;
				}
				}
				z = 0f;
			}
			else
			{
				HeightFogPropertyId propertyId3 = _propertyId;
				material = _material;
				fogAxisOptionId = propertyId3.fogAxisOptionId;
				x = 0f;
				y = 0f;
				z = 1f;
			}
			material.SetVector(fogAxisOptionId, new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z
			});
		}

		public void UpdateMultiplyDistanceAndHeight(HeightFogEnums.FogLayersMode layerMode)
		{
			HeightFogPropertyId propertyId = _propertyId;
			_material.SetInt(propertyId.fogLayersModeId, (int)layerMode);
		}

		public void UpdateLightParams(float directionalIntensity)
		{
			HeightFogPropertyId propertyId = _propertyId;
			_material.SetFloat(propertyId.directionalIntensityId, directionalIntensity);
			if (_dirLightTrans != null)
			{
				HeightFogPropertyId propertyId2 = _propertyId;
				global::UnityEngine.Transform dirLightTrans = _dirLightTrans;
				global::UnityEngine.Material material = _material;
				int directionalDirId = propertyId2.directionalDirId;
				global::UnityEngine.Vector3 forward = dirLightTrans.forward;
				material.SetVector(directionalDirId, new global::UnityEngine.Vector4
				{
					x = forward.x,
					y = forward.y,
					z = forward.z
				});
			}
		}

		public void UpdateDistanceParams(global::UnityEngine.Color distanceColorStart, global::UnityEngine.Color distanceColorEnd, float distanceColorDuo, float distanceStart, float distanceEnd)
		{
			HeightFogPropertyId propertyId = _propertyId;
			_material.SetColor(propertyId.distanceColorStartId, distanceColorStart);
			HeightFogPropertyId propertyId2 = _propertyId;
			_material.SetColor(propertyId2.distanceColorEndId, distanceColorEnd);
			HeightFogPropertyId propertyId3 = _propertyId;
			_material.SetFloat(propertyId3.distanceColorDuoId, distanceColorDuo);
			HeightFogPropertyId propertyId4 = _propertyId;
			_material.SetFloat(propertyId4.distanceStartId, distanceStart);
			HeightFogPropertyId propertyId5 = _propertyId;
			_material.SetFloat(propertyId5.distanceEndId, distanceEnd);
		}

		public void UpdateNoiseParams(float noiseIntensity, float noiseMin, float noiseMax, float noiseScale, global::UnityEngine.Vector3 noiseSpeed, float noiseDistanceEnd)
		{
			HeightFogPropertyId propertyId = _propertyId;
			_material.SetVector(propertyId.noiseParamsId, new global::UnityEngine.Vector4
			{
				x = noiseIntensity,
				y = noiseMin,
				z = noiseMax,
				w = 1f / noiseScale
			});
			HeightFogPropertyId propertyId2 = _propertyId;
			_material.SetVector(propertyId2.noiseSpeedId, new global::UnityEngine.Vector4
			{
				x = noiseSpeed.x,
				y = noiseSpeed.y,
				z = noiseSpeed.z
			});
			HeightFogPropertyId propertyId3 = _propertyId;
			_material.SetFloat(propertyId3.noiseDistanceEndId, noiseDistanceEnd);
			HeightFogShaderKeyword keyword = _keyword;
			global::UnityEngine.Material material = _material;
			bool flag = useNoise;
			string useNoise3D = keyword.useNoise3D;
			if (flag)
			{
				material.EnableKeyword(useNoise3D);
			}
			else
			{
				material.DisableKeyword(useNoise3D);
			}
		}

		public void UpdateHeightParams(float heightStart, float heightEnd, float farDistanceHeight, float farDistanceOffset)
		{
			HeightFogPropertyId propertyId = _propertyId;
			_material.SetVector(propertyId.heightParamsId, new global::UnityEngine.Vector4
			{
				x = heightStart,
				y = heightEnd,
				z = farDistanceHeight,
				w = farDistanceOffset
			});
		}

		public void UpdateTime(float time)
		{
			HeightFogPropertyId propertyId = _propertyId;
			_material.SetFloat(propertyId.currentTime, time);
		}

		public HeightFogController()
		{
			noiseSpeed.x = 0.5f;
			noiseSpeed.y = 0f;
			directionalIntensity = 1f;
			noiseIntensity = 1f;
			noiseSpeed.z = 0.5f;
			noiseDistanceEnd = 200f;
			renderPriority = 3001;
			_propertyId = new HeightFogPropertyId();
			_keyword = new HeightFogShaderKeyword();
		}
	}
}
