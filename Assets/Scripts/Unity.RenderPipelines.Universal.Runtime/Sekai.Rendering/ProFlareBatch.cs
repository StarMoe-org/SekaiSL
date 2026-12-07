using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Sekai.Rendering
{
	[global::UnityEngine.ExecuteInEditMode]
	public class ProFlareBatch : global::UnityEngine.MonoBehaviour
	{
		public struct ProFlareUpdateElementData
		{
			public int IsMulti;

			public int FlareIndex;

			public global::UnityEngine.Color GlobalColor;

			public global::UnityEngine.Color TintColor;

			public float AddAlpha;

			public float MultiplyAlpha;

			public float Scale;

			public global::UnityEngine.Vector2 Size;

			public int UseRangeOffset;

			public float Position;

			public float SubPosition;

			public global::UnityEngine.Vector3 OffsetPosition;

			public global::UnityEngine.Vector3 LensPosition;

			public global::UnityEngine.Vector3 Anamorphic;

			public int RotateToFlare;

			public float RotationSpeed;

			public float RotationOverTime;

			public float Angle;

			public float SubAngle;

			public global::UnityEngine.Rect UvRect;
		}

		public struct ProFlareElementData
		{
			public uint FlareIndex;

			public global::Unity.Mathematics.float4 Color;

			public global::Unity.Mathematics.float2 Scale;

			public global::Unity.Mathematics.float3 Offset;

			public float Angle;

			public global::Unity.Mathematics.float4 Uv;
		}

		public struct ProFlareInputData
		{
			public global::Unity.Mathematics.float3 LensPosition;

			public float OcclusionScaleSpeed;

			public float OcclusionBrightnessSpeed;

			public uint NeverCull;
		}

		public struct ProFlareProcessData
		{
			public uint Flags;

			public float OcclusionScale;

			public float OcclusionBrigtness;

			public global::Unity.Mathematics.float4x4 TransformMatrix;
		}

		public enum Mode
		{
			Standard,
			SingleCamera
		}

		private static readonly int _allElementsPropertyId = global::UnityEngine.Shader.PropertyToID("_AllElements");

		private static readonly int _transformMatrixPropertyId = global::UnityEngine.Shader.PropertyToID("_TransformMatrix");

		private static readonly int _inputDataPropertyId = global::UnityEngine.Shader.PropertyToID("_InputBuffer");

		private static readonly int _processDataPropertyId = global::UnityEngine.Shader.PropertyToID("_ProcessBuffer");

		private static readonly int _occlusionPropertyId;

		private global::Unity.Collections.NativeArray<global::Sekai.Rendering.ProFlareBatch.ProFlareUpdateElementData> _flareElementUpdateData;

		private global::Unity.Collections.NativeArray<global::Sekai.Rendering.ProFlareBatch.ProFlareElementData> _flareElementData;

		private global::UnityEngine.ComputeBuffer _flareInputData;

		private global::UnityEngine.ComputeBuffer _flareProcessData;

		private global::UnityEngine.ComputeBuffer _allElements;

		private int _flareElementCount;

		private ProFlareUpdateElementData[] _fillJobData;

		private ProFlareInputData[] _fillCSData;

		private bool _firstJobUpdate;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material _instanceMaterial;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ComputeShader _computeShader;

		private bool _computeShaderInitialized;

		private global::Unity.Jobs.JobHandle _jobHandle;

		public bool debugMessages = true;

		public Mode mode;

		public ProFlareAtlas _atlas;

		public global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> FlaresList = new global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData>();

		public global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareElement> FlareElements = new global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareElement>();

		public ProFlareElement[] FlareElementsArray;

		public global::UnityEngine.Camera GameCamera;

		public global::UnityEngine.Transform GameCameraTrans;

		public global::UnityEngine.Camera FlareCamera;

		public global::UnityEngine.Transform FlareCameraTrans;

		public global::UnityEngine.MeshFilter meshFilter;

		public global::UnityEngine.MeshRenderer meshRender;

		public global::UnityEngine.Transform thisTransform;

		public float zPos = 10f;

		private global::UnityEngine.Mesh bufferMesh;

		private global::UnityEngine.Mesh meshA;

		private global::UnityEngine.Mesh meshB;

		private bool PingPong;

		public global::UnityEngine.Material mat;

		private global::UnityEngine.Vector3[] vertices;

		private global::UnityEngine.Vector2[] uv;

		private global::UnityEngine.Color32[] colors;

		private int[] triangles;

		[global::UnityEngine.HideInInspector]
		public static ProFlareBatch Instance;

		public int VisibleFlareElementCount;

		public bool useBrightnessThreshold = true;

		public int BrightnessThreshold = 1;

		public bool overdrawDebug;

		public bool dirty;

		public bool useCulling = true;

		public int cullFlaresAfterTime = 5;

		public int cullFlaresAfterCount = 5;

		public bool culledFlaresNowVisiable;

		private float reshowCulledFlaresTimer;

		public float reshowCulledFlaresAfter = 0.3f;

		public global::UnityEngine.Transform helperTransform;

		public bool showAllConnectedFlares;

		public bool VR_Mode;

		public float VR_Depth = 0.2f;

		public bool SingleCamera_Mode;

		public bool linearColorSpace;

		private global::UnityEngine.Vector3[] verts;

		private global::UnityEngine.Vector2 _scale;

		private global::UnityEngine.Color32 _color;

		private float PI_Div180;

		private float Div180_PI;

		private int visibleFlares;

		public int FlareElementCount => _flareElementCount;

		public global::UnityEngine.Material InstanceMaterial
		{
			get
			{
				return _instanceMaterial;
			}
			set
			{
				_instanceMaterial = value;
			}
		}

		public global::UnityEngine.ComputeShader ComputeShader
		{
			get
			{
				return _computeShader;
			}
			set
			{
				_computeShader = value;
			}
		}

		public bool ComputeShaderInitialized => _computeShaderInitialized;

		private void Reset()
		{
			if (helperTransform == null)
			{
				CreateHelperTransform();
			}
			mat = new global::UnityEngine.Material(global::UnityEngine.Shader.Find(linearColorSpace ? "ProFlares/Textured Flare Shader Linear" : "ProFlares/Textured Flare Shader Gamma"));
			if (meshFilter == null)
			{
				meshFilter = GetComponent<global::UnityEngine.MeshFilter>();
			}
			if (meshFilter == null)
			{
				meshFilter = gameObject.AddComponent<global::UnityEngine.MeshFilter>();
			}
			meshRender = gameObject.GetComponent<global::UnityEngine.MeshRenderer>();
			if (meshRender == null)
			{
				meshRender = gameObject.AddComponent<global::UnityEngine.MeshRenderer>();
			}
			meshRender.material = mat;
			if (FlareCamera == null)
			{
				FlareCamera = transform.root.GetComponentInChildren<global::UnityEngine.Camera>();
			}
			SetupMeshes();
			dirty = true;
		}

		private void Awake()
		{
			PI_Div180 = (float)3.141592653589793 / 180f;
			Div180_PI = 180f / (float)3.141592653589793;
			ProFlare[] array = UnityEngine.Object.FindObjectsOfType(typeof(ProFlare)) as ProFlare[];
			global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList;
			int num3;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					if (array[(nint)num]._Atlas == _atlas)
					{
						AddFlare(array[(nint)num]);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				flaresList = FlaresList;
				num3 = 0;
			}
			else
			{
				flaresList = FlaresList;
				num3 = 0;
			}
			while (true)
			{
				if (num3 >= flaresList.Count)
				{
					return;
				}
				if (!(flaresList[num3].flare == null))
				{
					ProFlare flare = FlaresList[num3].flare;
					if (global::UnityEngine.Application.isPlaying)
					{
						FlareData flareData = FlaresList[num3];
						if (flareData == null)
						{
							break;
						}
						if (flare.pixelBasedOcclusion)
						{
							SetupPixelBasedOcclusion(flareData.occlusion, flare);
						}
					}
				}
				flaresList = FlaresList;
				num3++;
			}
			throw new global::System.NullReferenceException();
		}

		private void Start()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				overdrawDebug = false;
			}
			if (GameCamera == null)
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.FindWithTag("MainCamera");
				if ((bool)gameObject && (bool)gameObject.GetComponent<global::UnityEngine.Camera>())
				{
					GameCamera = gameObject.GetComponent<global::UnityEngine.Camera>();
				}
			}
			if ((bool)GameCamera)
			{
				GameCameraTrans = GameCamera.transform;
			}
			thisTransform = transform;
			SetupMeshes();
		}

		private void CreateMat()
		{
			mat = new global::UnityEngine.Material(global::UnityEngine.Shader.Find(linearColorSpace ? "ProFlares/Textured Flare Shader Linear" : "ProFlares/Textured Flare Shader Gamma"));
			meshRender.material = mat;
			if ((bool)_atlas && (bool)_atlas.texture)
			{
				ProFlareAtlas atlas = _atlas;
				mat.mainTexture = atlas.texture;
			}
		}

		public void SwitchCamera(global::UnityEngine.Camera newCamera)
		{
			GameCamera = newCamera;
			GameCameraTrans = newCamera.transform;
			global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList = FlaresList;
			for (int num = 0; num < flaresList.Count; num++)
			{
				if (flaresList[num].occlusion != null)
				{
					FlareOcclusion occlusion = FlaresList[num].occlusion;
					if (occlusion.occluded)
					{
						FlaresList[num].occlusion.occlusionTarget = 0f;
					}
					if (FlaresList[num].flare.pixelBasedOcclusion)
					{
						occlusion.flarePixelOcclusion.pixelCamera.transform.parent = newCamera.transform;
						occlusion.flarePixelOcclusion.pixelCamera.transform.position = global::UnityEngine.Vector3.zero;
					}
				}
				flaresList = FlaresList;
			}
		}

		private void OnEnable()
		{
			Instance = this;
			_computeShaderInitialized = false;
			ReBuildGeometry();
		}

		private void OnDisable()
		{
			Dispose();
			Release();
			Instance = null;
		}

		private void OnDestroy()
		{
			Dispose();
			Release();
			bool isPlaying = global::UnityEngine.Application.isPlaying;
			global::UnityEngine.GameObject obj = helperTransform.gameObject;
			if (isPlaying)
			{
				UnityEngine.Object.Destroy(obj);
				UnityEngine.Object.Destroy(mat);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(obj);
				UnityEngine.Object.DestroyImmediate(mat);
			}
			Instance = null;
		}

		public void RemoveFlare(ProFlare _flare)
		{
			global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList = FlaresList;
			int num = 0;
			while (true)
			{
				if (num >= flaresList.Count)
				{
					return;
				}
				if (_flare == flaresList[num].flare)
				{
					break;
				}
				flaresList = FlaresList;
				num++;
			}
			FlareData item = FlaresList[num];
			FlaresList.Remove(item);
		}

		public void AddFlare(ProFlare _flare)
		{
			if (_flare.thisGameObject.scene != gameObject.scene)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList = FlaresList;
			for (int num = 0; num < flaresList.Count; num++)
			{
				if (_flare == flaresList[num].flare)
				{
					return;
				}
				flaresList = FlaresList;
			}
			FlareData flareData = new FlareData();
			flareData.flare = _flare;
			FlareOcclusion flareOcclusion = new FlareOcclusion();
			if (_flare.neverCull)
			{
				flareOcclusion._CullingState = FlareOcclusion.CullingState.NeverCull;
			}
			flareData.occlusion = flareOcclusion;
			FlaresList.Add(flareData);
			if (_flare.pixelBasedOcclusion)
			{
				SetupPixelBasedOcclusion(flareOcclusion, _flare);
			}
			dirty = true;
		}

		private void SetupPixelBasedOcclusion(FlareOcclusion data, ProFlare flare)
		{
			global::UnityEngine.Debug.Log("setupPixelBasedOcclusion");
			data.flarePixelOcclusion = new FlarePixelOcclusion();
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("ProFlarePixelCamera");
			gameObject.layer = 8;
			global::UnityEngine.Camera camera = gameObject.AddComponent<global::UnityEngine.Camera>();
			gameObject.transform.parent = GameCameraTrans;
			camera.fieldOfView = 1f;
			gameObject.transform.localPosition = global::UnityEngine.Vector3.zero;
			data.flarePixelOcclusion.pixelCamera = camera;
			data.flarePixelOcclusion.pixelCameraTransform = gameObject.transform;
			data.flarePixelOcclusion.pixelCamera.clearFlags = global::UnityEngine.CameraClearFlags.Color;
			data.flarePixelOcclusion.pixelCamera.backgroundColor = default;
			data.flarePixelOcclusion.renderTexture = new global::UnityEngine.RenderTexture(1, 1, 0, global::UnityEngine.RenderTextureFormat.ARGB32);
			data.flarePixelOcclusion.rect = new global::UnityEngine.Rect(0f, 0f, 1f, 1f);
			data.flarePixelOcclusion.texture2D = new global::UnityEngine.Texture2D(1, 1, global::UnityEngine.TextureFormat.ARGB32, mipChain: false);
			camera.cullingMask = flare.pixelLayerMask;
			camera.enabled = false;
			camera.targetTexture = data.flarePixelOcclusion.renderTexture;
		}

		private void CreateHelperTransform()
		{
			helperTransform = new global::UnityEngine.GameObject("_HelperTransform").transform;
			helperTransform.parent = transform;
			helperTransform.localScale = global::UnityEngine.Vector3.one;
			helperTransform.localPosition = global::UnityEngine.Vector3.zero;
		}

		private void Update()
		{
			Update2();
			if ((bool)thisTransform)
			{
				global::UnityEngine.Transform transform = thisTransform;
				float num = zPos;
				float y = global::UnityEngine.Vector3.forward.y;
				float z = global::UnityEngine.Vector3.forward.z;
				float x = global::UnityEngine.Vector3.forward.x;
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = num * x,
					y = num * y,
					z = num * z
				};
			}
			if (helperTransform == null)
			{
				CreateHelperTransform();
			}
			if ((bool)meshRender)
			{
				if (meshRender.sharedMaterial == null)
				{
					CreateMat();
				}
			}
			else
			{
				meshRender = gameObject.GetComponent<global::UnityEngine.MeshRenderer>();
			}
			if (dirty)
			{
				ReBuildGeometry();
			}
		}

		private void LateUpdate()
		{
			if (!(_atlas == null))
			{
				UpdateFlares();
			}
		}

		public void UpdateFlares()
		{
			bufferMesh = (PingPong ? meshA : meshB);
			PingPong = (byte)(sbyte)((PingPong ? 1u : 0u) ^ 1u) != 0;
			UpdateGeometry();
			if (bufferMesh != null)
			{
				bufferMesh.vertices = vertices;
				bufferMesh.colors32 = colors;
				if (meshFilter == null)
				{
					Reset();
				}
				meshFilter.sharedMesh = bufferMesh;
			}
		}

		public void ForceRefresh()
		{
			global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList = FlaresList;
			int count = flaresList.Count;
			flaresList.Clear();
			ProFlare[] array = UnityEngine.Object.FindObjectsOfType(typeof(ProFlare)) as ProFlare[];
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					if (array[(nint)num]._Atlas == _atlas)
					{
						AddFlare(array[(nint)num]);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				dirty = true;
			}
			else
			{
				dirty = true;
			}
		}

		private void ReBuildGeometry()
		{
			global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareElement> flareElements = FlareElements;
			int count = flareElements.Count;
			flareElements.Clear();
			global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList = FlaresList;
			int num = 0;
			int num2 = 0;
			int count2;
			while (true)
			{
				count2 = flaresList.Count;
				if (num >= count2 || flaresList[num].flare == null)
				{
					break;
				}
				global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList2 = FlaresList;
				int num3 = -1;
				while (num3 + 1 < flaresList2[num].flare.Elements.Count)
				{
					if (FlaresList[num].occlusion._CullingState == FlareOcclusion.CullingState.CanCull)
					{
						FlaresList[num].occlusion._CullingState = FlareOcclusion.CullingState.Culled;
						FlaresList[num].occlusion.cullFader = 0f;
					}
					FlareOcclusion.CullingState cullingState = FlaresList[num].occlusion._CullingState;
					flaresList2 = FlaresList;
					if (flaresList2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num4 = num3 + 1;
					num2 = ((cullingState != FlareOcclusion.CullingState.Culled) ? (num2 + 1) : num2);
					num3 = num4;
				}
				flaresList = FlaresList;
				num++;
			}
			FlareElementsArray = new ProFlareElement[num2];
			if (num < count2)
			{
				ForceRefresh();
				ReBuildGeometry();
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList3 = FlaresList;
				int num5 = 0;
				long num6 = 0L;
				int num7 = 0;
				while (num5 < flaresList3.Count)
				{
					for (int num8 = 0; num8 < flaresList3[num5].flare.Elements.Count; num8++)
					{
						if (FlaresList[num5].occlusion._CullingState != FlareOcclusion.CullingState.Culled)
						{
							global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList4 = FlaresList;
							ProFlareElement[] flareElementsArray = FlareElementsArray;
							ProFlareElement proFlareElement = flaresList4[num5].flare.Elements[num8];
							if (flareElementsArray == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (proFlareElement != null)
							{
								object obj = proFlareElement;
								if (((!flareElementsArray.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							flareElementsArray[(nint)num6] = proFlareElement;
							num6 = (uint)(num7 + 1);
							num7++;
						}
						flaresList3 = FlaresList;
					}
					flaresList3 = FlaresList;
					num5++;
				}
			}
			meshA = null;
			meshB = null;
			bufferMesh = null;
			SetupMeshes();
			dirty = false;
		}

		private void SetupMeshes()
		{
			if (_atlas == null || FlareElementsArray == null)
			{
				return;
			}
			meshA = new global::UnityEngine.Mesh();
			meshB = new global::UnityEngine.Mesh();
			ProFlareElement[] flareElementsArray = FlareElementsArray;
			int num = flareElementsArray.Length;
			int num4;
			int num5;
			int num6;
			int num7;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				num4 = 0;
				num5 = 0;
				num6 = 0;
				num7 = 0;
				while (true)
				{
					ProFlareElement proFlareElement = flareElementsArray[(nint)num2];
					switch (proFlareElement.type)
					{
					case ProFlareElement.Type.Single:
						num4 += 4;
						num5 += 4;
						num6 += 4;
						num7 += 6;
						break;
					case ProFlareElement.Type.Multi:
					{
						int num8 = proFlareElement.subElements.Length;
						num4 += (num8 & 0x3FFFFFFF) << 2;
						num5 += (num8 & 0x3FFFFFFF) << 2;
						num6 += (num8 & 0x3FFFFFFF) << 2;
						num7 += num8 * 6;
						break;
					}
					}
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			else
			{
				num4 = 0;
				num5 = 0;
				num6 = 0;
				num7 = 0;
			}
			vertices = new global::UnityEngine.Vector3[num4];
			uv = new global::UnityEngine.Vector2[num5];
			colors = new global::UnityEngine.Color32[num6];
			triangles = new int[num7];
			global::UnityEngine.Vector3[] array = vertices;
			long num9 = -1L;
			long num10 = -1L;
			int num11 = 3;
			while (true)
			{
				int num12 = array.Length;
				if (num9 + 1L >= (int)((uint)((num12 >= 0) ? num12 : (num12 + 3)) >> 2 << 2) >> 2)
				{
					break;
				}
				if ((uint)(num10 + 1L) >= (uint)num12)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)(num11 + -3L)] = new global::UnityEngine.Vector3
				{
					x = 1f,
					y = 1f
				};
				global::UnityEngine.Vector3[] array2 = vertices;
				if ((uint)(num10 + 2L) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)(num11 + -2L)] = new global::UnityEngine.Vector3
				{
					x = 1f,
					y = -1f
				};
				global::UnityEngine.Vector3[] array3 = vertices;
				if ((uint)(num10 + 3L) >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array3[(nint)(num11 + -1L)] = new global::UnityEngine.Vector3
				{
					x = -1f,
					y = 1f
				};
				global::UnityEngine.Vector3[] array4 = vertices;
				if ((uint)(num10 + 4L) >= (uint)array4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array4[num11] = new global::UnityEngine.Vector3
				{
					x = -1f,
					y = -1f
				};
				array = vertices;
				num9++;
				num10 += 4L;
				num11 += 4;
			}
			ProFlareElement[] flareElementsArray2 = FlareElementsArray;
			int num13 = 0;
			long num14 = 0L;
			long num15 = 0L;
			int num16 = 0;
			while (true)
			{
				int num17 = flareElementsArray2.Length;
				if (num13 >= num17)
				{
					break;
				}
				ProFlareElement proFlareElement2 = flareElementsArray2[(nint)num14];
				switch (proFlareElement2.type)
				{
				case ProFlareElement.Type.Multi:
				{
					if ((uint)num13 >= (uint)num17)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num20 = -1L;
					long num21 = (num15 & 0x3FFFFFFFL) << 2;
					int num22 = (int)(num15 & 0x3FFFFFFFL) << 2;
					int num23;
					while (true)
					{
						ProFlareElement proFlareElement3 = flareElementsArray2[(nint)num14];
						num23 = proFlareElement3.subElements.Length;
						if (num20 + 1L >= num23)
						{
							break;
						}
						ProFlareAtlas.Element element2 = _atlas.elementsList[proFlareElement3.elementTextureID];
						global::UnityEngine.Vector2[] array9 = uv;
						float x2 = ((global::UnityEngine.Rect)element2.UV).x;
						float y2 = ((global::UnityEngine.Rect)element2.UV).y;
						float width2 = ((global::UnityEngine.Rect)element2.UV).width;
						float height2 = ((global::UnityEngine.Rect)element2.UV).height;
						array9[(nint)num21] = new global::UnityEngine.Vector2
						{
							x = x2 + width2,
							y = y2 + height2
						};
						uv[num22 + 1] = new global::UnityEngine.Vector2
						{
							x = x2 + width2,
							y = y2
						};
						uv[num22 + 2] = new global::UnityEngine.Vector2
						{
							x = x2,
							y = y2 + height2
						};
						uv[num22 + 3] = new global::UnityEngine.Vector2
						{
							x = x2,
							y = y2
						};
						flareElementsArray2 = FlareElementsArray;
						if ((uint)num13 >= (uint)flareElementsArray2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num20++;
						num21 = (uint)(num22 + 4);
						num22 += 4;
					}
					num15 = (uint)(num16 + num23);
					num16 += num23;
					break;
				}
				case ProFlareElement.Type.Single:
				{
					long num18 = ((((long)((ulong)(uint)(num15 & 0x3FFFFFFFL) << 34) >> 34) & 0x7FFFFFFFFFFFFFFL) * 4L) & 0x7FFFFFFFFFFFFFFL;
					ProFlareAtlas.Element element = _atlas.elementsList[proFlareElement2.elementTextureID];
					if (element == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Vector2[] array5 = uv;
					if ((uint)((int)(num15 & 0x3FFFFFFFL) << 2) >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x = ((global::UnityEngine.Rect)element.UV).x;
					float y = ((global::UnityEngine.Rect)element.UV).y;
					float width = ((global::UnityEngine.Rect)element.UV).width;
					float height = ((global::UnityEngine.Rect)element.UV).height;
					array5[(nint)num18] = new global::UnityEngine.Vector2
					{
						x = x + width,
						y = y + height
					};
					global::UnityEngine.Vector2[] array6 = uv;
					if ((uint)(1 | ((int)(num15 & 0x3FFFFFFFL) << 2)) >= (uint)array6.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num19 = num18 << 5 >> 5;
					array6[(nint)(num19 + 1L)] = new global::UnityEngine.Vector2
					{
						x = x + width,
						y = y
					};
					global::UnityEngine.Vector2[] array7 = uv;
					if ((uint)(2 | ((int)(num15 & 0x3FFFFFFFL) << 2)) >= (uint)array7.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array7[(nint)(num19 + 2L)] = new global::UnityEngine.Vector2
					{
						x = x,
						y = y + height
					};
					global::UnityEngine.Vector2[] array8 = uv;
					if ((uint)(3 | ((int)(num15 & 0x3FFFFFFFL) << 2)) >= (uint)array8.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array8[(nint)(num19 + 3L)] = new global::UnityEngine.Vector2
					{
						x = x,
						y = y
					};
					flareElementsArray2 = FlareElementsArray;
					num15 = (uint)(num16 + 1);
					num16++;
					break;
				}
				}
				num14 = (uint)(num13 + 1);
				num13++;
			}
			global::UnityEngine.Color32[] array10 = colors;
			long num24 = -1L;
			long num25 = 0L;
			while (true)
			{
				int num26 = array10.Length;
				if (num24 + 1L >= (int)((uint)((num26 >= 0) ? num26 : (num26 + 3)) >> 2 << 2) >> 2)
				{
					break;
				}
				array10[(nint)num25] = new global::UnityEngine.Color32
				{
					r = byte.MaxValue,
					g = byte.MaxValue,
					b = byte.MaxValue,
					a = byte.MaxValue
				};
				colors[(nint)(num25 + 1L)] = new global::UnityEngine.Color32
				{
					r = byte.MaxValue,
					g = byte.MaxValue,
					b = byte.MaxValue,
					a = byte.MaxValue
				};
				colors[(nint)(num25 + 2L)] = new global::UnityEngine.Color32
				{
					r = byte.MaxValue,
					g = byte.MaxValue,
					b = byte.MaxValue,
					a = byte.MaxValue
				};
				colors[(nint)(num25 + 3L)] = new global::UnityEngine.Color32
				{
					r = byte.MaxValue,
					g = byte.MaxValue,
					b = byte.MaxValue,
					a = byte.MaxValue
				};
				array10 = colors;
				num24++;
				num25 += 4L;
			}
			int[] array11 = triangles;
			int num27 = array11.Length;
			if (num27 >= 6)
			{
				long num28 = 0L;
				int num29 = 0;
				int num30 = 3;
				while (true)
				{
					if ((uint)(num28 * 6L) >= (uint)num27)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array11[num29 * 6] = num30 + -3;
					if ((uint)(num28 * 6L + 1L) >= (uint)num27)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array11[num29 * 6 + 1] = num30 + -2;
					if ((uint)(num28 * 6L + 2L) >= (uint)num27)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array11[num29 * 6 + 2] = num30 + -1;
					if ((uint)(num28 * 6L + 3L) >= (uint)num27)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array11[num29 * 6 + 3] = num30 + -1;
					if ((uint)(num28 * 6L + 4L) >= (uint)num27)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array11[num29 * 6 + 4] = num30 + -2;
					if ((uint)(num28 * 6L + 5L) >= (uint)num27)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array11[num29 * 6 + 5] = num30;
					if (num28 + 1L >= (int)((ulong)(num27 * 715827883L) >> 32) + (int)((ulong)(num27 * 715827883L) >> 63))
					{
						break;
					}
					num28++;
					num29++;
					num30 += 4;
				}
			}
			meshA.vertices = vertices;
			meshA.uv = uv;
			meshA.triangles = triangles;
			meshA.colors32 = colors;
			global::UnityEngine.Mesh mesh = meshA;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			if (mesh is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z = global::UnityEngine.Vector3.one.z;
			float x3 = global::UnityEngine.Vector3.one.x;
			float y3 = global::UnityEngine.Vector3.one.y;
			mesh.bounds = new global::UnityEngine.Bounds
			{
				center = zero,
				extents = new global::UnityEngine.Vector3
				{
					x = x3 * 1000f * 0.5f,
					y = y3 * 1000f * 0.5f,
					z = z * 1000f * 0.5f
				}
			};
			meshB.vertices = vertices;
			meshB.uv = uv;
			meshB.triangles = triangles;
			meshB.colors32 = colors;
			global::UnityEngine.Mesh mesh2 = meshB;
			global::UnityEngine.Vector3 zero2 = global::UnityEngine.Vector3.zero;
			if (mesh2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z2 = global::UnityEngine.Vector3.one.z;
			float x4 = global::UnityEngine.Vector3.one.x;
			float y4 = global::UnityEngine.Vector3.one.y;
			mesh2.bounds = new global::UnityEngine.Bounds
			{
				center = zero2,
				extents = new global::UnityEngine.Vector3
				{
					x = x4 * 1000f * 0.5f,
					y = y4 * 1000f * 0.5f,
					z = z2 * 1000f * 0.5f
				}
			};
		}

		private void Update2()
		{
			if (dirty)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList = FlaresList;
			int num = 0;
			while (true)
			{
				if (num >= flaresList.Count)
				{
					return;
				}
				if (!(flaresList[num].flare == null))
				{
					FlareData flareData = FlaresList[num];
					global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList2 = FlaresList;
					ProFlare flare = flareData.flare;
					FlareData flareData2 = flaresList2[num];
					if (flareData2 == null)
					{
						break;
					}
					if (flare.isVisible && !flare.DisabledPlayMode)
					{
						bool raycastPhysics = flare.RaycastPhysics;
						FlareOcclusion occlusion = flareData2.occlusion;
						float num7;
						if (raycastPhysics)
						{
							occlusion.occluded = true;
							global::UnityEngine.Vector3 position = GameCameraTrans.position;
							global::UnityEngine.Vector3 position2 = flare.thisTransform.position;
							float y2;
							float num2;
							float num3;
							float num4;
							float num5;
							float num6;
							if (!flare.sunMode)
							{
								float z = position.z;
								float z2 = position2.z;
								float x = position.x;
								float x2 = position2.x;
								float y = position.y;
								y2 = position2.y;
								num2 = y;
								num3 = x2;
								num4 = x;
								num5 = z2;
								num6 = z;
							}
							else
							{
								global::UnityEngine.Vector3 position3 = GameCameraTrans.position;
								global::UnityEngine.Vector3 position4 = flare.sunModeTransformB.position;
								float z3 = position3.z;
								float z4 = position4.z;
								float x3 = position3.x;
								float x4 = position4.x;
								float y3 = position3.y;
								y2 = position4.y;
								num2 = y3;
								num3 = x4;
								num4 = x3;
								num5 = z4;
								num6 = z3;
							}
							global::UnityEngine.Vector3 position5 = GameCameraTrans.position;
							global::UnityEngine.Vector3 position6 = flare.thisTransform.position;
							global::UnityEngine.Vector3 position7 = flare.thisTransform.position;
							if (!((float)global::System.Math.Sqrt((num6 - num5) * (num6 - num5) + ((num4 - num3) * (num4 - num3) + (num2 - y2) * (num2 - y2))) > 1E-05f))
							{
								float z5 = global::UnityEngine.Vector3.zero.z;
							}
							occlusion.occlusionTarget = ((!(occlusion.occluded = global::UnityEngine.Physics.Raycast(layerMask: flare.mask, ray: new global::UnityEngine.Ray(position7, new global::UnityEngine.Vector3
							{
								x = num4 - num3,
								y = num2 - y2,
								z = num6 - num5
							}), hitInfo: out var _, maxDistance: (float)global::System.Math.Sqrt((position5.z - position6.z) * (position5.z - position6.z) + ((position5.x - position6.x) * (position5.x - position6.x) + (position5.y - position6.y) * (position5.y - position6.y)))))) ? 1f : 0f);
							num7 = (float)global::System.Math.Sqrt((position5.z - position6.z) * (position5.z - position6.z) + ((position5.x - position6.x) * (position5.x - position6.x) + (position5.y - position6.y) * (position5.y - position6.y)));
						}
						else
						{
							num7 = -1f;
						}
						if (flare.pixelBasedOcclusion && global::UnityEngine.Application.isPlaying)
						{
							FlarePixelOcclusion flarePixelOcclusion = occlusion.flarePixelOcclusion;
							if (flarePixelOcclusion.pixelOcclusionPingPong)
							{
								global::UnityEngine.Color pixel = flarePixelOcclusion.texture2D.GetPixel(0, 0);
								float value;
								if (!(pixel.a < 0f))
								{
									float a = pixel.a;
									float num8 = 1f;
									float num9 = a;
									uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
									uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
									value = 1f - ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
								}
								else
								{
									value = 1f;
								}
								occlusion.occlusionTarget = global::System.Math.Abs(value);
								float value2;
								if (!(pixel.a < 0f))
								{
									float a2 = pixel.a;
									float num12 = 1f;
									float num13 = a2;
									uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
									uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
									value2 = 1f - ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
								}
								else
								{
									value2 = 1f;
								}
								if (!((double)global::System.Math.Abs(value2) < 0.01) && !(pixel.a < 1f))
								{
									occlusion.occluded = true;
								}
								else
								{
									occlusion.occluded = false;
								}
								float value3;
								if (!(pixel.a < 0f))
								{
									float a3 = pixel.a;
									float num16 = 1f;
									float num17 = a3;
									uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
									uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
									value3 = 1f - ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
								}
								else
								{
									value3 = 1f;
								}
								if (global::System.Math.Abs(value3) > 1f)
								{
									occlusion.occlusionTarget = 1f;
								}
								flarePixelOcclusion.pixelOcclusionPingPong = false;
							}
							else
							{
								if (num7 < 0f)
								{
									global::UnityEngine.Vector3 position8 = GameCameraTrans.position;
									global::UnityEngine.Vector3 position9 = flare.thisTransform.position;
									num7 = (float)global::System.Math.Sqrt((position8.z - position9.z) * (position8.z - position9.z) + ((position8.x - position9.x) * (position8.x - position9.x) + (position8.y - position9.y) * (position8.y - position9.y)));
								}
								if (flare.sunMode)
								{
									flarePixelOcclusion.pixelCameraTransform.LookAt(flare.sunModeTransformB);
									num7 = GameCamera.farClipPlane;
								}
								else if (flarePixelOcclusion.pixelCameraTransform != null)
								{
									flarePixelOcclusion.pixelCameraTransform.LookAt(flare.thisTransform);
								}
								flarePixelOcclusion.pixelCamera.farClipPlane = num7;
								global::UnityEngine.RenderTexture.active = flarePixelOcclusion.renderTexture;
								flarePixelOcclusion.pixelCamera.Render();
								flarePixelOcclusion.texture2D.ReadPixels(flarePixelOcclusion.rect, 0, 0);
								flarePixelOcclusion.texture2D.Apply();
								flarePixelOcclusion.pixelOcclusionPingPong = true;
							}
						}
					}
				}
				flaresList = FlaresList;
				num++;
			}
			throw new global::System.NullReferenceException();
		}

		private void UpdateGeometry()
		{
			if (GameCamera == null)
			{
				meshRender.enabled = false;
				return;
			}
			if (meshRender == null)
			{
				Reset();
			}
			meshRender.enabled = true;
			global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList = FlaresList;
			visibleFlares = 0;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (; num < flaresList.Count; flaresList = FlaresList, num++)
			{
				FlareData flareData = flaresList[num];
				global::System.Collections.Generic.List<global::Sekai.Rendering.FlareData> flaresList2 = FlaresList;
				ProFlare flare = flareData.flare;
				FlareOcclusion occlusion = flaresList2[num].occlusion;
				if (flare == null)
				{
					continue;
				}
				global::UnityEngine.Transform transform = flare.thisTransform;
				global::UnityEngine.Vector3 position = (flare.LensPosition = GameCamera.WorldToViewportPoint(transform.position));
				bool isVisible;
				int num4;
				if (position.z > 0f)
				{
					float offScreenFadeDist = flare.OffScreenFadeDist;
					if (!(position.y + offScreenFadeDist > 0f))
					{
						isVisible = false;
						num4 = 0;
					}
					else if (!(position.x + offScreenFadeDist > 0f))
					{
						isVisible = false;
						num4 = 0;
					}
					else if (!(position.x - offScreenFadeDist < 1f))
					{
						isVisible = false;
						num4 = 0;
					}
					else
					{
						bool flag = position.y - offScreenFadeDist < 1f;
						num4 = ((position.y - offScreenFadeDist < 1f) ? 1 : 0) & 1;
						isVisible = flag;
					}
				}
				else
				{
					isVisible = false;
					num4 = 0;
				}
				flare.isVisible = isVisible;
				float num5;
				if (position.y < 1f && position.y > 0f && position.x > 0f && position.x < 1f)
				{
					num5 = 1f;
				}
				else
				{
					float num6 = ((position.x > 0f && position.x < 1f) ? 0f : ((!(position.x > 0.5f)) ? global::System.Math.Abs(position.x) : (position.x + -1f)));
					float num7 = ((position.y > 0f && position.y < 1f) ? 0f : ((!(position.y > 0.5f)) ? global::System.Math.Abs(position.y) : (position.y + -1f)));
					float offScreenFadeDist2 = flare.OffScreenFadeDist;
					if (1f - 1f / offScreenFadeDist2 * ((!(num6 > num7)) ? num7 : num6) < 0f)
					{
						num5 = 0f;
					}
					else
					{
						float num8 = 1f - 1f / offScreenFadeDist2 * ((!(num6 > num7)) ? num7 : num6);
						float num9 = 1f;
						float num10 = num8;
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						num5 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
					}
				}
				float dynamicCenterRange = flare.DynamicCenterRange;
				float num13 = ((position.x > 0.5f - dynamicCenterRange) ? ((dynamicCenterRange > 0f) ? ((position.y < dynamicCenterRange + 0.5f) ? ((position.x < dynamicCenterRange + 0.5f) ? ((position.y > 0.5f - dynamicCenterRange) ? (1f - ((!(global::System.Math.Abs(position.x + -0.5f) > global::System.Math.Abs(position.y + -0.5f))) ? global::System.Math.Abs(position.y + -0.5f) : global::System.Math.Abs(position.x + -0.5f)) * (1f / dynamicCenterRange)) : 0f) : 0f) : 0f) : 0f) : 0f);
				float dynamicEdgeRange = flare.DynamicEdgeRange;
				float dynamicEdgeBias = flare.DynamicEdgeBias;
				int num14 = ((position.x > dynamicEdgeBias + 0f + dynamicEdgeRange) ? ((position.x < 1f - dynamicEdgeBias - dynamicEdgeRange) ? ((position.y > dynamicEdgeBias + 0f + dynamicEdgeRange) ? (((position.y < 1f - dynamicEdgeBias - dynamicEdgeRange) ? 1 : 0) & 1) : 0) : 0) : 0);
				bool flag2;
				int num15;
				if (position.x + dynamicEdgeRange > dynamicEdgeBias + 0f && position.x - dynamicEdgeRange < 1f - dynamicEdgeBias)
				{
					flag2 = position.y + dynamicEdgeRange > dynamicEdgeBias + 0f && position.y - dynamicEdgeRange < 1f - dynamicEdgeBias;
					num15 = ((!(position.x + dynamicEdgeRange > dynamicEdgeBias + 0f)) ? num2 : num14);
				}
				else
				{
					flag2 = false;
					num15 = num14;
				}
				float time;
				if (flag2 && num15 == 0)
				{
					float num16;
					if (position.x > dynamicEdgeBias + 0f + dynamicEdgeRange && position.x < 1f - dynamicEdgeBias - dynamicEdgeRange)
					{
						num16 = 0f;
					}
					else if (!(position.x + dynamicEdgeRange > dynamicEdgeBias + 0f))
					{
						num16 = 0f;
					}
					else if (!(position.x - dynamicEdgeRange < 1f - dynamicEdgeBias))
					{
						num16 = 0f;
					}
					else
					{
						float num17 = ((!(position.x > 0.5f)) ? global::System.Math.Abs(position.x - dynamicEdgeBias - dynamicEdgeRange) : (position.x + -1f + dynamicEdgeBias + dynamicEdgeRange));
						num16 = 1f / dynamicEdgeRange * num17 * 0.5f;
					}
					float num18;
					if (!(position.y + dynamicEdgeRange > dynamicEdgeBias + 0f) || !(position.y - dynamicEdgeRange < 1f - dynamicEdgeBias) || (position.y > dynamicEdgeBias + 0f + dynamicEdgeRange && position.y < 1f - dynamicEdgeBias - dynamicEdgeRange))
					{
						num18 = 0f;
					}
					else
					{
						float num19 = ((!(position.y > 0.5f)) ? global::System.Math.Abs(position.y - dynamicEdgeBias - dynamicEdgeRange) : (position.y + -1f + dynamicEdgeBias + dynamicEdgeRange));
						num18 = 1f / dynamicEdgeRange * num19 * 0.5f;
					}
					time = ((!(num16 > num18)) ? num18 : num16);
				}
				else
				{
					time = 0f;
				}
				float num20 = flare.DynamicEdgeCurve.Evaluate(time);
				float num21;
				if (!flare.UseAngleLimit)
				{
					num21 = 1f;
				}
				else
				{
					global::UnityEngine.Vector3 forward = flare.thisTransform.forward;
					global::UnityEngine.Vector3 position2 = GameCameraTrans.position;
					global::UnityEngine.Vector3 position3 = flare.thisTransform.position;
					float num22;
					if ((float)global::System.Math.Sqrt((forward.z * forward.z + (forward.x * forward.x + forward.y * forward.y)) * ((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y)))) < 1E-15f)
					{
						num22 = 0f;
					}
					else
					{
						float num28;
						if (!((forward.z * (position2.z - position3.z) + (forward.x * (position2.x - position3.x) + forward.y * (position2.y - position3.y))) / (float)global::System.Math.Sqrt((forward.z * forward.z + (forward.x * forward.x + forward.y * forward.y)) * ((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y)))) < -1f))
						{
							float num23 = (forward.z * (position2.z - position3.z) + (forward.x * (position2.x - position3.x) + forward.y * (position2.y - position3.y))) / (float)global::System.Math.Sqrt((forward.z * forward.z + (forward.x * forward.x + forward.y * forward.y)) * ((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y))));
							float num24 = 1f;
							float num25 = num23;
							uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
							uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
							num28 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 < num24)) ? num24 : num25))))));
						}
						else
						{
							num28 = -1f;
						}
						num22 = (float)global::ReSekai.Decompiler.NativeImports.acos(num28) * 57.29578f;
					}
					float maxAngle = flare.maxAngle;
					num21 = ((!(global::System.Math.Abs((num22 < -maxAngle) ? (-maxAngle) : ((!(num22 > maxAngle)) ? num22 : maxAngle)) > maxAngle)) ? (flare.UseAngleCurve ? flare.AngleCurve.Evaluate(1f / (maxAngle * -0.5f) * global::System.Math.Abs((num22 < -maxAngle) ? (-maxAngle) : ((!(num22 > maxAngle)) ? num22 : maxAngle)) + 1f) : (1f / (maxAngle * -0.5f) * global::System.Math.Abs((num22 < -maxAngle) ? (-maxAngle) : ((!(num22 > maxAngle)) ? num22 : maxAngle)) + 1f)) : 0f);
				}
				float num29;
				if (!flare.useMaxDistance)
				{
					num29 = 1f;
				}
				else
				{
					global::UnityEngine.Vector3 position4 = flare.thisTransform.position;
					global::UnityEngine.Vector3 position5 = GameCameraTrans.position;
					global::UnityEngine.Vector3 forward2 = GameCameraTrans.forward;
					float globalMaxDistance = flare.GlobalMaxDistance;
					if (!(1f - ((position4.z - position5.z) * forward2.z + ((position4.x - position5.x) * forward2.x + (position4.y - position5.y) * forward2.y)) / globalMaxDistance < 0.001f))
					{
						num29 = 1f - ((position4.z - position5.z) * forward2.z + ((position4.x - position5.x) * forward2.x + (position4.y - position5.y) * forward2.y)) / globalMaxDistance;
					}
					else
					{
						flare.isVisible = false;
						num29 = 1f - ((position4.z - position5.z) * forward2.z + ((position4.x - position5.x) * forward2.x + (position4.y - position5.y) * forward2.y)) / globalMaxDistance;
					}
				}
				if (occlusion != null && !dirty)
				{
					float occlusionScale = occlusion.occlusionScale;
					float occlusionTarget = occlusion.occlusionTarget;
					float deltaTime = global::UnityEngine.Time.deltaTime;
					float occlusionScaleSpeed = flare.occlusionScaleSpeed;
					float occlusionBrigtness = occlusion.occlusionBrigtness;
					float occlusionTarget2 = occlusion.occlusionTarget;
					float num30 = occlusionTarget - occlusionScale;
					float num36;
					if (!(deltaTime * occlusionScaleSpeed < 0f))
					{
						float num31 = deltaTime * occlusionScaleSpeed;
						float num32 = 1f;
						float num33 = num31;
						uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
						uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
						num36 = ((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(num33 < num32)) ? num32 : num33))))));
					}
					else
					{
						num36 = 0f;
					}
					occlusion.occlusionScale = occlusionScale + num30 * num36;
					float deltaTime2 = global::UnityEngine.Time.deltaTime;
					float occlusionBrightnessSpeed = flare.occlusionBrightnessSpeed;
					float num37 = occlusionTarget2 - occlusionBrigtness;
					float num43;
					if (!(deltaTime2 * occlusionBrightnessSpeed < 0f))
					{
						float num38 = deltaTime2 * occlusionBrightnessSpeed;
						float num39 = 1f;
						float num40 = num38;
						uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
						uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
						num43 = ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(num40 < num39)) ? num39 : num40))))));
					}
					else
					{
						num43 = 0f;
					}
					occlusion.occlusionBrigtness = occlusionBrigtness + num37 * num43;
				}
				bool isVisible2 = flare.isVisible;
				if ((bool)FlareCamera)
				{
					global::UnityEngine.Camera flareCamera = FlareCamera;
					helperTransform.position = flareCamera.ViewportToWorldPoint(position);
				}
				global::UnityEngine.Vector3 localPosition = helperTransform.localPosition;
				float num44 = ((!VR_Mode) ? (SingleCamera_Mode ? localPosition.z : 0f) : localPosition.z);
				global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareElement> elements = flare.Elements;
				int num45 = 0;
				int num46 = 1065353216;
				while (num45 < elements.Count)
				{
					ProFlareElement proFlareElement = elements[num45];
					ProFlareElement.Type type = proFlareElement.type;
					if (num4 == 0)
					{
						num46 = ((type != ProFlareElement.Type.Single) ? ((type != ProFlareElement.Type.Multi) ? num46 : 0) : 0);
					}
					else
					{
						float r = flare.GlobalTintColor.r;
						float g = flare.GlobalTintColor.g;
						float b = flare.GlobalTintColor.b;
						float a = flare.GlobalTintColor.a;
						switch (type)
						{
						case ProFlareElement.Type.Multi:
						{
							SubElement[] subElements = proFlareElement.subElements;
							int num48 = subElements.Length;
							if (num48 < 1)
							{
								break;
							}
							long num49 = 0L;
							int num50 = 0;
							while (true)
							{
								SubElement subElement = subElements[(nint)num49];
								float r3 = subElement.color.r;
								float g3 = subElement.color.g;
								float b3 = subElement.color.b;
								float a3 = subElement.color.a;
								subElement.colorFinal.r = r * r3;
								subElement.colorFinal.g = g * g3;
								subElement.colorFinal.b = b * b3;
								float num51 = (flare.useDynamicEdgeBoost ? (a * a3 + num20 * ((!proFlareElement.OverrideDynamicEdgeBrightness) ? flare.DynamicEdgeBrightness : proFlareElement.DynamicEdgeBrightnessOverride)) : (a * a3));
								if (flare.useDynamicCenterBoost)
								{
									num51 += num13 * ((!proFlareElement.OverrideDynamicCenterBrightness) ? flare.DynamicCenterBrightness : proFlareElement.DynamicCenterBrightnessOverride);
								}
								bool useAngleBrightness2 = flare.UseAngleBrightness;
								bool useDistanceFade2 = flare.useDistanceFade;
								float occlusionBrigtness3 = occlusion.occlusionBrigtness;
								float cullFader2 = occlusion.cullFader;
								subElement.colorFinal.a = (isVisible2 ? num5 : 0f) * (cullFader2 * (occlusionBrigtness3 * (useDistanceFade2 ? (num29 * (useAngleBrightness2 ? (num21 * num51) : num51)) : (useAngleBrightness2 ? (num21 * num51) : num51))));
								if (num50 + 1 >= num48)
								{
									break;
								}
								num49 = (uint)(num50 + 1);
								num50++;
							}
							break;
						}
						case ProFlareElement.Type.Single:
						{
							float r2 = proFlareElement.ElementTint.r;
							float g2 = proFlareElement.ElementTint.g;
							float b2 = proFlareElement.ElementTint.b;
							float a2 = proFlareElement.ElementTint.a;
							proFlareElement.ElementFinalColor.r = r * r2;
							proFlareElement.ElementFinalColor.g = g * g2;
							proFlareElement.ElementFinalColor.b = b * b2;
							float num47 = (flare.useDynamicEdgeBoost ? (a * a2 + num20 * ((!proFlareElement.OverrideDynamicEdgeBrightness) ? flare.DynamicEdgeBrightness : proFlareElement.DynamicEdgeBrightnessOverride)) : (a * a2));
							if (flare.useDynamicCenterBoost)
							{
								num47 += num13 * ((!proFlareElement.OverrideDynamicCenterBrightness) ? flare.DynamicCenterBrightness : proFlareElement.DynamicCenterBrightnessOverride);
							}
							bool useAngleBrightness = flare.UseAngleBrightness;
							bool useDistanceFade = flare.useDistanceFade;
							float occlusionBrigtness2 = occlusion.occlusionBrigtness;
							float cullFader = occlusion.cullFader;
							proFlareElement.ElementFinalColor.a = (isVisible2 ? num5 : 0f) * (cullFader * (occlusionBrigtness2 * (useDistanceFade ? (num29 * (useAngleBrightness ? (num21 * num47) : num47)) : (useAngleBrightness ? (num21 * num47) : num47))));
							break;
						}
						}
					}
					float num52;
					if (!flare.useDynamicEdgeBoost)
					{
						num52 = global::System.BitConverter.Int32BitsToSingle(num46);
					}
					else
					{
						bool overrideDynamicEdgeBoost = proFlareElement.OverrideDynamicEdgeBoost;
						float dynamicEdgeBoost = flare.DynamicEdgeBoost;
						float dynamicEdgeBoostOverride = proFlareElement.DynamicEdgeBoostOverride;
						num52 = global::System.BitConverter.Int32BitsToSingle(num46) + num20 * (overrideDynamicEdgeBoost ? dynamicEdgeBoostOverride : dynamicEdgeBoost);
					}
					if (flare.useDynamicCenterBoost)
					{
						bool overrideDynamicCenterBoost = proFlareElement.OverrideDynamicCenterBoost;
						float dynamicCenterBoost = flare.DynamicCenterBoost;
						float dynamicCenterBoostOverride = proFlareElement.DynamicCenterBoostOverride;
						num52 += num13 * (overrideDynamicCenterBoost ? dynamicCenterBoostOverride : dynamicCenterBoost);
					}
					bool useAngleScale = flare.UseAngleScale;
					bool useDistanceScale = flare.useDistanceScale;
					bool visible = proFlareElement.Visible;
					float occlusionScale2 = occlusion.occlusionScale;
					float scaleFinal;
					if (!visible || num4 == 0)
					{
						scaleFinal = 0f;
					}
					else
					{
						float num58;
						if (!useDistanceScale)
						{
							if (!useAngleScale)
							{
								float num53 = num52;
								float num54 = 0f;
								float num55 = num53;
								uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
								uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
								num58 = ((num55 == num54) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 & num57)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : ((!(num55 > num54)) ? num54 : num55))))));
							}
							else
							{
								float num59 = num21;
								float num60 = num52;
								float num61 = 0f;
								float num62 = num60;
								uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
								uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
								num58 = num59 * ((num62 == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 & num64)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : ((!(num62 > num61)) ? num61 : num62))))));
							}
						}
						else
						{
							float num65 = num29;
							float num71;
							if (!useAngleScale)
							{
								float num66 = num52;
								float num67 = 0f;
								float num68 = num66;
								uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
								uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
								num71 = ((num68 == num67) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 & num70)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : ((!(num68 > num67)) ? num67 : num68))))));
							}
							else
							{
								float num72 = num21;
								float num73 = num52;
								float num74 = 0f;
								float num75 = num73;
								uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
								uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
								num71 = num72 * ((num75 == num74) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 & num77)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : ((!(num75 > num74)) ? num74 : num75))))));
							}
							num58 = num65 * num71;
						}
						scaleFinal = occlusionScale2 * num58;
					}
					proFlareElement.ScaleFinal = scaleFinal;
					float num78;
					if (num4 == 0)
					{
						num78 = 0f;
					}
					else
					{
						switch (type)
						{
						default:
							num78 = 0f;
							break;
						case ProFlareElement.Type.Multi:
						{
							SubElement[] subElements2 = proFlareElement.subElements;
							long num108 = 0L;
							while (true)
							{
								int num109 = subElements2.Length;
								if (num108 >= num109)
								{
									break;
								}
								if ((uint)num108 >= (uint)num109)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								bool useRangeOffset = proFlareElement.useRangeOffset;
								SubElement subElement2 = subElements2[(nint)num108];
								if (useRangeOffset)
								{
									bool vR_Mode2 = VR_Mode;
									float position7 = subElement2.position;
									float num110 = (vR_Mode2 ? (num44 * ((-1f - position7) * VR_Depth + 1f)) : num44);
									float x4 = proFlareElement.Anamorphic.x;
									float y5 = proFlareElement.Anamorphic.y;
									float x5 = proFlareElement.OffsetPostion.x;
									float y6 = proFlareElement.OffsetPostion.y;
									float z2 = proFlareElement.OffsetPostion.z;
									global::UnityEngine.Vector3 offset = default;
									float num111 = localPosition.x * -position7;
									float num112 = localPosition.x - localPosition.x * -position7;
									float num117;
									if (!(x4 < 0f))
									{
										float num113 = 1f;
										float num114 = x4;
										uint num115 = (uint)global::System.BitConverter.SingleToInt32Bits(num114);
										uint num116 = (uint)global::System.BitConverter.SingleToInt32Bits(num113);
										num117 = ((num114 == num113) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | num116)) : (((num115 & 0x7FFFFFFF) > 2139095040 && (num115 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : (((num116 & 0x7FFFFFFF) > 2139095040 && (num116 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 | 0x400000)) : (((num115 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : (((num116 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 | 0x400000)) : ((!(num114 < num113)) ? num113 : num114))))));
									}
									else
									{
										num117 = 0f;
									}
									offset.x = x5 + (num111 + num112 * num117);
									float num118 = localPosition.y * -position7;
									float num119 = localPosition.y - localPosition.y * -position7;
									float num124;
									if (!(y5 < 0f))
									{
										float num120 = 1f;
										float num121 = y5;
										uint num122 = (uint)global::System.BitConverter.SingleToInt32Bits(num121);
										uint num123 = (uint)global::System.BitConverter.SingleToInt32Bits(num120);
										num124 = ((num121 == num120) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | num123)) : (((num122 & 0x7FFFFFFF) > 2139095040 && (num122 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : (((num123 & 0x7FFFFFFF) > 2139095040 && (num123 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : (((num122 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : (((num123 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : ((!(num121 < num120)) ? num120 : num121))))));
									}
									else
									{
										num124 = 0f;
									}
									offset.y = y6 + (num118 + num119 * num124);
									offset.z = z2 + num110;
									subElement2.offset = offset;
									if (proFlareElement.rotateToFlare)
									{
										float div180_PI2 = Div180_PI;
										float y7 = localPosition.y;
										float num125 = localPosition.y * -position7;
										float num126 = localPosition.y - localPosition.y * -position7;
										float num131;
										if (!(y5 < 0f))
										{
											float num127 = 1f;
											float num128 = y5;
											uint num129 = (uint)global::System.BitConverter.SingleToInt32Bits(num128);
											uint num130 = (uint)global::System.BitConverter.SingleToInt32Bits(num127);
											num131 = ((num128 == num127) ? global::System.BitConverter.Int32BitsToSingle((int)(num129 | num130)) : (((num129 & 0x7FFFFFFF) > 2139095040 && (num129 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num129 | 0x400000)) : (((num130 & 0x7FFFFFFF) > 2139095040 && (num130 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num129 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num129 | 0x400000)) : (((num130 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : ((!(num128 < num127)) ? num127 : num128))))));
										}
										else
										{
											num131 = 0f;
										}
										float y8 = y7 - (y6 + (num125 + num126 * num131));
										float x6 = localPosition.x;
										float num132 = localPosition.x * -position7;
										float num133 = localPosition.x - localPosition.x * -position7;
										float num138;
										if (!(x4 < 0f))
										{
											float num134 = 1f;
											float num135 = x4;
											uint num136 = (uint)global::System.BitConverter.SingleToInt32Bits(num135);
											uint num137 = (uint)global::System.BitConverter.SingleToInt32Bits(num134);
											num138 = ((num135 == num134) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | num137)) : (((num136 & 0x7FFFFFFF) > 2139095040 && (num136 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : (((num137 & 0x7FFFFFFF) > 2139095040 && (num137 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : (((num136 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : (((num137 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : ((!(num135 < num134)) ? num134 : num135))))));
										}
										else
										{
											num138 = 0f;
										}
										subElement2.angle = div180_PI2 * global::ReSekai.Decompiler.NativeImports.atan2f(y8, x6 - (x5 + (num132 + num133 * num138)));
									}
								}
								else
								{
									float position8 = proFlareElement.position;
									subElement2.offset = new global::UnityEngine.Vector3
									{
										x = localPosition.x * -position8,
										y = localPosition.y * -position8,
										z = num44 * -position8
									};
								}
								subElements2 = proFlareElement.subElements;
								num108++;
							}
							num78 = 0f;
							break;
						}
						case ProFlareElement.Type.Single:
						{
							bool vR_Mode = VR_Mode;
							float position6 = proFlareElement.position;
							float num79 = (vR_Mode ? (num44 * ((-1f - position6) * VR_Depth + 1f)) : num44);
							float x = proFlareElement.Anamorphic.x;
							float y = proFlareElement.Anamorphic.y;
							float x2 = proFlareElement.OffsetPostion.x;
							float y2 = proFlareElement.OffsetPostion.y;
							float z = proFlareElement.OffsetPostion.z;
							bool rotateToFlare = proFlareElement.rotateToFlare;
							global::UnityEngine.Vector3 offsetPosition = default;
							float num80 = localPosition.x * -position6;
							float num81 = localPosition.x - localPosition.x * -position6;
							float num86;
							if (!(x < 0f))
							{
								float num82 = 1f;
								float num83 = x;
								uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num83);
								uint num85 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
								num86 = ((num83 == num82) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | num85)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040 && (num85 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : ((!(num83 < num82)) ? num82 : num83))))));
							}
							else
							{
								num86 = 0f;
							}
							offsetPosition.x = x2 + (num80 + num81 * num86);
							float num87 = localPosition.y * -position6;
							float num88 = localPosition.y - localPosition.y * -position6;
							float num93;
							if (!(y < 0f))
							{
								float num89 = 1f;
								float num90 = y;
								uint num91 = (uint)global::System.BitConverter.SingleToInt32Bits(num90);
								uint num92 = (uint)global::System.BitConverter.SingleToInt32Bits(num89);
								num93 = ((num90 == num89) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | num92)) : (((num91 & 0x7FFFFFFF) > 2139095040 && (num91 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040 && (num92 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num91 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : ((!(num90 < num89)) ? num89 : num90))))));
							}
							else
							{
								num93 = 0f;
							}
							offsetPosition.y = y2 + (num87 + num88 * num93);
							offsetPosition.z = z + num79;
							proFlareElement.OffsetPosition = offsetPosition;
							if (!rotateToFlare)
							{
								num78 = 0f;
								break;
							}
							float div180_PI = Div180_PI;
							float y3 = localPosition.y;
							float num94 = localPosition.y * -position6;
							float num95 = localPosition.y - localPosition.y * -position6;
							float num100;
							if (!(y < 0f))
							{
								float num96 = 1f;
								float num97 = y;
								uint num98 = (uint)global::System.BitConverter.SingleToInt32Bits(num97);
								uint num99 = (uint)global::System.BitConverter.SingleToInt32Bits(num96);
								num100 = ((num97 == num96) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | num99)) : (((num98 & 0x7FFFFFFF) > 2139095040 && (num98 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num99 & 0x7FFFFFFF) > 2139095040 && (num99 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num99 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num99 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num99 | 0x400000)) : ((!(num97 < num96)) ? num96 : num97))))));
							}
							else
							{
								num100 = 0f;
							}
							float y4 = y3 - (y2 + (num94 + num95 * num100));
							float x3 = localPosition.x;
							float num101 = localPosition.x * -position6;
							float num102 = localPosition.x - localPosition.x * -position6;
							float num107;
							if (!(x < 0f))
							{
								float num103 = 1f;
								float num104 = x;
								uint num105 = (uint)global::System.BitConverter.SingleToInt32Bits(num104);
								uint num106 = (uint)global::System.BitConverter.SingleToInt32Bits(num103);
								num107 = ((num104 == num103) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | num106)) : (((num105 & 0x7FFFFFFF) > 2139095040 && (num105 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040 && (num106 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : ((!(num104 < num103)) ? num103 : num104))))));
							}
							else
							{
								num107 = 0f;
							}
							num78 = div180_PI * global::ReSekai.Decompiler.NativeImports.atan2f(y4, x3 - (x2 + (num101 + num102 * num107)));
							break;
						}
						}
					}
					float rotationSpeed = proFlareElement.rotationSpeed;
					float time2 = global::UnityEngine.Time.time;
					float rotationOverTime = proFlareElement.rotationOverTime;
					proFlareElement.FinalAngle = proFlareElement.angle + (localPosition.y * rotationSpeed + (num78 + localPosition.x * rotationSpeed) + time2 * rotationOverTime);
					elements = flare.Elements;
					num45++;
				}
				FlareOcclusion.CullingState cullingState;
				if (!(flare.neverCull || !useCulling))
				{
					bool isVisible3 = flare.isVisible;
					cullingState = occlusion._CullingState;
					if (isVisible3)
					{
						visibleFlares++;
						if (!occlusion.occluded)
						{
							if (cullingState == FlareOcclusion.CullingState.Culled)
							{
								culledFlaresNowVisiable = true;
								cullingState = FlareOcclusion.CullingState.Visible;
							}
							else
							{
								cullingState = FlareOcclusion.CullingState.Visible;
							}
							goto IL_3cda;
						}
					}
					if (cullingState == FlareOcclusion.CullingState.Culled)
					{
						goto IL_3e90;
					}
					if (cullingState != FlareOcclusion.CullingState.CullCountDown)
					{
						if (cullingState != FlareOcclusion.CullingState.Visible)
						{
							goto IL_3cda;
						}
						occlusion.CullTimer = cullFlaresAfterTime;
					}
					float cullTimer = occlusion.CullTimer;
					float deltaTime3 = global::UnityEngine.Time.deltaTime;
					occlusion.CullTimer = cullTimer - deltaTime3;
					cullingState = ((!(cullTimer - deltaTime3 < 0f)) ? FlareOcclusion.CullingState.CullCountDown : FlareOcclusion.CullingState.CanCull);
					goto IL_3cda;
				}
				IL_3ea3:
				float num139 = reshowCulledFlaresTimer;
				float deltaTime4 = global::UnityEngine.Time.deltaTime;
				float num140 = reshowCulledFlaresAfter;
				reshowCulledFlaresTimer = num139 + deltaTime4;
				if (num139 + deltaTime4 > num140)
				{
					bool flag3 = culledFlaresNowVisiable;
					reshowCulledFlaresTimer = 0f;
					if (flag3)
					{
						dirty = true;
						culledFlaresNowVisiable = false;
						num2 = ((!(position.x + dynamicEdgeRange > dynamicEdgeBias + 0f)) ? num2 : num14);
						continue;
					}
				}
				if (dirty)
				{
					num2 = ((!(position.x + dynamicEdgeRange > dynamicEdgeBias + 0f)) ? num2 : num14);
					continue;
				}
				if (num3 < cullFlaresAfterCount)
				{
					num2 = ((!(position.x + dynamicEdgeRange > dynamicEdgeBias + 0f)) ? num2 : num14);
					continue;
				}
				global::UnityEngine.Debug.Log("Culling Flares");
				dirty = true;
				num2 = ((!(position.x + dynamicEdgeRange > dynamicEdgeBias + 0f)) ? num2 : num14);
				continue;
				IL_3e90:
				occlusion._CullingState = cullingState;
				goto IL_3ea3;
				IL_3cda:
				float cullFader3 = occlusion.cullFader;
				float deltaTime5 = global::UnityEngine.Time.deltaTime;
				float cullFader4;
				if (!(cullFader3 + deltaTime5 < 0f))
				{
					float num141 = cullFader3 + deltaTime5;
					float num142 = 1f;
					float num143 = num141;
					uint num144 = (uint)global::System.BitConverter.SingleToInt32Bits(num143);
					uint num145 = (uint)global::System.BitConverter.SingleToInt32Bits(num142);
					cullFader4 = ((num143 == num142) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | num145)) : (((num144 & 0x7FFFFFFF) > 2139095040 && (num144 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : (((num145 & 0x7FFFFFFF) > 2139095040 && (num145 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num145 | 0x400000)) : (((num144 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : (((num145 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num145 | 0x400000)) : ((!(num143 < num142)) ? num142 : num143))))));
				}
				else
				{
					cullFader4 = 0f;
				}
				occlusion.cullFader = cullFader4;
				num3 = ((cullingState == FlareOcclusion.CullingState.CanCull) ? (num3 + 1) : num3);
				goto IL_3e90;
			}
			ProFlareElement[] flareElementsArray = FlareElementsArray;
			VisibleFlareElementCount = 0;
			if (flareElementsArray == null)
			{
				return;
			}
			int num146 = 0;
			long num147 = 0L;
			long num148 = 0L;
			int num149 = 0;
			float sine2 = default;
			float cosine2 = default;
			float sine = default;
			float cosine = default;
			while (num146 < flareElementsArray.Length)
			{
				ProFlare flare2 = flareElementsArray[(nint)num147].flare;
				float num150;
				if (flare2.MultiplyScaleByTransformScale)
				{
					global::UnityEngine.Vector3 localScale = flare2.thisTransform.localScale;
					flareElementsArray = FlareElementsArray;
					num150 = localScale.x;
				}
				else
				{
					num150 = 1f;
				}
				int num151 = flareElementsArray.Length;
				ProFlareElement proFlareElement2 = flareElementsArray[(nint)num147];
				switch (proFlareElement2.type)
				{
				case ProFlareElement.Type.Multi:
				{
					long num169 = num148 & 0x3FFFFFFFL;
					int num170 = (int)num169 << 2;
					if ((uint)num146 >= (uint)num151)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num171 = 4L;
					int num172 = num170;
					long num173 = num169 << 2;
					int num174;
					while (true)
					{
						ProFlareElement proFlareElement5 = flareElementsArray[(nint)num147];
						SubElement[] subElements3 = proFlareElement5.subElements;
						num174 = subElements3.Length;
						if (num171 + -4L >= num174)
						{
							break;
						}
						ProFlare flare3 = proFlareElement5.flare;
						if (flare3.DisabledPlayMode)
						{
							global::UnityEngine.Vector3[] array13 = vertices;
							if ((uint)num172 >= (uint)array13.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array13[(nint)num173] = global::UnityEngine.Vector3.zero;
							global::UnityEngine.Vector3[] array14 = vertices;
							if ((uint)(num172 + 1) >= (uint)array14.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array14[num172 + 1] = global::UnityEngine.Vector3.zero;
							global::UnityEngine.Vector3[] array15 = vertices;
							if ((uint)(num172 + 2) >= (uint)array15.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array15[num172 + 2] = global::UnityEngine.Vector3.zero;
							global::UnityEngine.Vector3[] array16 = vertices;
							if ((uint)(num172 + 3) >= (uint)array16.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array16[num172 + 3] = global::UnityEngine.Vector3.zero;
						}
						else
						{
							VisibleFlareElementCount++;
							SubElement subElement3 = subElements3[(nint)(num171 + -4L)];
							global::UnityEngine.Vector2 size2 = proFlareElement5.size;
							float scale2 = proFlareElement5.Scale;
							float globalScale2 = flare3.GlobalScale;
							float scale3 = subElement3.scale;
							float scaleFinal3 = proFlareElement5.ScaleFinal;
							_scale = new global::UnityEngine.Vector2
							{
								x = num150 * (size2.x * scale2 * 0.01f * globalScale2 * scale3 * scaleFinal3),
								y = num150 * (size2.y * scale2 * 0.01f * globalScale2 * scale3 * scaleFinal3)
							};
							if (num150 * (size2.x * scale2 * 0.01f * globalScale2 * scale3 * scaleFinal3) < 0f || num150 * (size2.y * scale2 * 0.01f * globalScale2 * scale3 * scaleFinal3) < 0f)
							{
								flareElementsArray = FlareElementsArray;
								float x13 = global::UnityEngine.Vector3.zero.x;
								float y15 = global::UnityEngine.Vector3.zero.y;
								_scale = new global::UnityEngine.Vector2
								{
									x = x13,
									y = y15
								};
							}
							ProFlareElement proFlareElement6 = flareElementsArray[(nint)num147];
							SubElement subElement4 = proFlareElement6.subElements[(nint)(num171 + -4L)];
							global::UnityEngine.Color colorFinal = subElement4.colorFinal;
							float x14 = subElement4.offset.x;
							float y16 = subElement4.offset.y;
							float finalAngle2 = proFlareElement6.FinalAngle;
							float z4 = subElement4.offset.z;
							float angle = subElement4.angle;
							global::UnityEngine.Color32 color3 = colorFinal;
							bool flag5 = useBrightnessThreshold;
							_color = color3;
							if (flag5)
							{
								int brightnessThreshold2 = BrightnessThreshold;
								if (brightnessThreshold2 > (int)((uint)(color3.r | (color3.g << 8) | (color3.b << 16) | (color3.a << 24)) >> 24) || (int)(((uint)(color3.r | (color3.g << 8) | (color3.b << 16) | (color3.a << 24)) >> 8) & 0xFF) + ((color3.r | (color3.g << 8) | (color3.b << 16) | (color3.a << 24)) & 0xFF) + (int)(((uint)(color3.r | (color3.g << 8) | (color3.b << 16) | (color3.a << 24)) >> 16) & 0xFF) < brightnessThreshold2)
								{
									_scale = global::UnityEngine.Vector2.zero;
								}
							}
							if (overdrawDebug)
							{
								_color = new global::UnityEngine.Color32
								{
									r = 20,
									g = 20,
									b = 20,
									a = 100
								};
							}
							if (!FlareElementsArray[(nint)num147].flare.DisabledPlayMode)
							{
								global::ReSekai.Decompiler.NativeImports.sincosf((finalAngle2 + angle) * PI_Div180, ref sine2, ref cosine2);
								global::UnityEngine.Vector3[] array17 = vertices;
								float x15 = _scale.x;
								float y17 = _scale.y;
								array17[(nint)num173] = new global::UnityEngine.Vector3
								{
									x = x14 + (cosine2 * x15 - sine2 * y17),
									y = y16 + (sine2 * x15 + cosine2 * y17),
									z = z4 + 0f
								};
								global::UnityEngine.Vector3[] array18 = vertices;
								float x16 = _scale.x;
								float y18 = _scale.y;
								array18[num172 + 1] = new global::UnityEngine.Vector3
								{
									x = x14 + (cosine2 * x16 + sine2 * y18),
									y = y16 + (sine2 * x16 - cosine2 * y18),
									z = z4 + 0f
								};
								global::UnityEngine.Vector3[] array19 = vertices;
								float x17 = _scale.x;
								float y19 = _scale.y;
								array19[num172 + 2] = new global::UnityEngine.Vector3
								{
									x = x14 + (cosine2 * -x17 - sine2 * y19),
									y = y16 + (cosine2 * y19 - sine2 * x17),
									z = z4 + 0f
								};
								global::UnityEngine.Vector3[] array20 = vertices;
								float y20 = _scale.y;
								float x18 = _scale.x;
								array20[num172 + 3] = new global::UnityEngine.Vector3
								{
									x = x14 + (sine2 * y20 - cosine2 * x18),
									y = y16 + (cosine2 * -y20 - sine2 * x18),
									z = z4 + 0f
								};
							}
							global::UnityEngine.Color32 color4 = (colors[(nint)num173] = _color);
							colors[num172 + 1] = color4;
							colors[num172 + 2] = color4;
							colors[num172 + 3] = color4;
						}
						flareElementsArray = FlareElementsArray;
						if ((uint)num146 >= (uint)flareElementsArray.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num171++;
						num173 = (uint)(num172 + 4);
						num172 += 4;
					}
					num148 = (uint)(num149 + num174);
					num149 += num174;
					break;
				}
				case ProFlareElement.Type.Single:
				{
					VisibleFlareElementCount++;
					if (proFlareElement2.flare.DisabledPlayMode)
					{
						long num152 = num148 & 0x3FFFFFFFL;
						long num153 = ((long)((ulong)(uint)num152 << 34) >> 34) & 0x3FFFFFFFFFFFFFFFL;
						long num154 = (num153 * 4L) & 0x3FFFFFFFFFFFFFFFL;
						num153 = (num153 << 2) | 1L;
						int num155 = (int)num152 << 2;
						global::UnityEngine.Vector3[] array = vertices;
						if ((uint)num155 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num155 |= 1;
						array[(nint)num154] = global::UnityEngine.Vector3.zero;
						global::UnityEngine.Vector3[] array2 = vertices;
						if ((uint)num155 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[(nint)num153] = global::UnityEngine.Vector3.zero;
						global::UnityEngine.Vector3[] array3 = vertices;
						if ((uint)(((int)num152 << 2) | 2) >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array3[(nint)(((((long)((ulong)(uint)num152 << 34) >> 34) & 0x3FFFFFFFFFFFFFFFL) << 2) | 2L)] = global::UnityEngine.Vector3.zero;
						global::UnityEngine.Vector3[] array4 = vertices;
						if ((uint)(((int)num152 << 2) | 3) >= (uint)array4.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array4[(nint)(((((long)((ulong)(uint)num152 << 34) >> 34) & 0x3FFFFFFFFFFFFFFFL) << 2) | 3L)] = global::UnityEngine.Vector3.zero;
						flareElementsArray = FlareElementsArray;
					}
					ProFlareElement proFlareElement3 = flareElementsArray[(nint)num147];
					global::UnityEngine.Vector2 size = proFlareElement3.size;
					float scale = proFlareElement3.Scale;
					float globalScale = flare2.GlobalScale;
					float scaleFinal2 = proFlareElement3.ScaleFinal;
					_scale = new global::UnityEngine.Vector2
					{
						x = size.x * scale * 0.01f * globalScale * scaleFinal2 * num150,
						y = size.y * scale * 0.01f * globalScale * scaleFinal2 * num150
					};
					if (size.x * scale * 0.01f * globalScale * scaleFinal2 * num150 < 0f || size.y * scale * 0.01f * globalScale * scaleFinal2 * num150 < 0f)
					{
						flareElementsArray = FlareElementsArray;
						float x7 = global::UnityEngine.Vector3.zero.x;
						float y9 = global::UnityEngine.Vector3.zero.y;
						_scale = new global::UnityEngine.Vector2
						{
							x = x7,
							y = y9
						};
					}
					ProFlareElement proFlareElement4 = flareElementsArray[(nint)num147];
					global::UnityEngine.Color elementFinalColor = proFlareElement4.ElementFinalColor;
					float x8 = proFlareElement4.OffsetPosition.x;
					float y10 = proFlareElement4.OffsetPosition.y;
					float z3 = proFlareElement4.OffsetPosition.z;
					float finalAngle = proFlareElement4.FinalAngle;
					global::UnityEngine.Color32 color = elementFinalColor;
					bool flag4 = useBrightnessThreshold;
					_color = color;
					if (flag4)
					{
						int brightnessThreshold = BrightnessThreshold;
						if (brightnessThreshold > (int)((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 24) || (int)(((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 8) & 0xFF) + ((color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) & 0xFF) + (int)(((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 16) & 0xFF) < brightnessThreshold)
						{
							_scale = global::UnityEngine.Vector2.zero;
						}
					}
					if (overdrawDebug)
					{
						_color = new global::UnityEngine.Color32
						{
							r = 20,
							g = 20,
							b = 20,
							a = 100
						};
					}
					if (!FlareElementsArray[(nint)num147].flare.DisabledPlayMode)
					{
						long num156 = num148 & 0x3FFFFFFFL;
						long num157 = ((long)((ulong)(uint)num156 << 34) >> 34) & 0x3FFFFFFFFFFFFFFFL;
						long num158 = (num157 * 4L) & 0x3FFFFFFFFFFFFFFFL;
						num157 <<= 2;
						long num159 = 1L | num157;
						int num160 = (int)num156 << 2;
						int num161 = 1 | num160;
						global::ReSekai.Decompiler.NativeImports.sincosf(finalAngle * PI_Div180, ref sine, ref cosine);
						global::UnityEngine.Vector3[] array5 = vertices;
						if ((uint)num160 >= (uint)array5.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num160 |= 2;
						float x9 = _scale.x;
						float y11 = _scale.y;
						array5[(nint)num158] = new global::UnityEngine.Vector3
						{
							x = x8 + (cosine * x9 - sine * y11),
							y = y10 + (sine * x9 + cosine * y11),
							z = z3 + 0f
						};
						global::UnityEngine.Vector3[] array6 = vertices;
						if ((uint)num161 >= (uint)array6.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float x10 = _scale.x;
						float y12 = _scale.y;
						array6[(nint)num159] = new global::UnityEngine.Vector3
						{
							x = x8 + (cosine * x10 + sine * y12),
							y = y10 + (sine * x10 - cosine * y12),
							z = z3 + 0f
						};
						global::UnityEngine.Vector3[] array7 = vertices;
						if ((uint)num160 >= (uint)array7.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float x11 = _scale.x;
						float y13 = _scale.y;
						long num162 = 2L | num157;
						num157 |= 3L;
						array7[(nint)num162] = new global::UnityEngine.Vector3
						{
							x = x8 + (cosine * -x11 - sine * y13),
							y = y10 + (cosine * y13 - sine * x11),
							z = z3 + 0f
						};
						global::UnityEngine.Vector3[] array8 = vertices;
						if ((uint)(((int)num156 << 2) | 3) >= (uint)array8.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float y14 = _scale.y;
						float x12 = _scale.x;
						array8[(nint)num157] = new global::UnityEngine.Vector3
						{
							x = x8 + (sine * y14 - cosine * x12),
							y = y10 + (cosine * -y14 - sine * x12),
							z = z3 + 0f
						};
					}
					long num163 = num148 & 0x3FFFFFFFL;
					long num164 = ((((long)((ulong)(uint)num163 << 34) >> 34) & 0xFFFFFFFFFFFFFFFL) * 4L) & 0xFFFFFFFFFFFFFFFL;
					long num165 = num164 << 4 >> 4;
					int num166 = (int)num163 << 2;
					int num167 = 2 | num166;
					int num168 = 1 | num166;
					global::UnityEngine.Color32[] array9 = colors;
					if ((uint)num166 >= (uint)array9.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Color32 color2 = (array9[(nint)num164] = _color);
					global::UnityEngine.Color32[] array10 = colors;
					if ((uint)num168 >= (uint)array10.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array10[(nint)(num165 + 1L)] = color2;
					global::UnityEngine.Color32[] array11 = colors;
					if ((uint)num167 >= (uint)array11.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array11[(nint)(num165 + 2L)] = color2;
					global::UnityEngine.Color32[] array12 = colors;
					if ((uint)(3 | num166) >= (uint)array12.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array12[(nint)(num165 + 3L)] = color2;
					flareElementsArray = FlareElementsArray;
					num148 = (uint)(num149 + 1);
					num149++;
					break;
				}
				}
				num147 = (uint)(num146 + 1);
				num146++;
			}
		}

		public unsafe void Dispose()
		{
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(_flareElementUpdateData) != null)
			{
				_flareElementUpdateData.Dispose();
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(_flareElementData) != null)
			{
				_flareElementData.Dispose();
			}
		}

		public void Release()
		{
			global::UnityEngine.ComputeBuffer flareInputData = _flareInputData;
			if (flareInputData != null)
			{
				flareInputData.Release();
				_flareInputData = null;
			}
			global::UnityEngine.ComputeBuffer flareProcessData = _flareProcessData;
			if (flareProcessData != null)
			{
				flareProcessData.Release();
				_flareProcessData = null;
			}
			global::UnityEngine.ComputeBuffer allElements = _allElements;
			if (allElements != null)
			{
				allElements.Release();
				_allElements = null;
			}
		}

		static ProFlareBatch()
		{
			int occlusionPropertyId = global::UnityEngine.Shader.PropertyToID("_OcclusionParams");
			Instance = null;
			_occlusionPropertyId = occlusionPropertyId;
		}
	}
}
