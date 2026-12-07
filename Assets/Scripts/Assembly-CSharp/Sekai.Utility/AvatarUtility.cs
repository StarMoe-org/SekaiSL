using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CP.Constraint;

using Cysharp.Threading.Tasks;
using Sekai.ApiData;



using Sekai.Mysekai;


using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Utility
{
	public static class AvatarUtility
	{
		public static global::UnityEngine.GameObject CreateRenderAvatar(string bundleName, global::UnityEngine.Transform parent)
		{
			return UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarBundleName(bundleName), "audience"), parent);
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> LoadOrDownloadAvatarObject(string bundleName, global::UnityEngine.Transform parent, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::UnityEngine.GameObject original = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarBundleName(bundleName), "audience");
			return token.IsCancellationRequested ? null : UnityEngine.Object.Instantiate(original, parent);
		}

		

		

		

		

		

		public static string GetNPCAvatarPath(int characterUnitId, int categoryId)
		{
			return "mysekai/character/" + global::Sekai.AssetBundleNames.GetNPCAvatarAssetBandleName(characterUnitId, categoryId);
		}

		

		

		public static void DisposeNPCAvatarAssetBundle(int characterUnitId)
		{
			global::Sekai.AssetBundleUtility.UnloadAssetBundle("mysekai/character/" + global::Sekai.AssetBundleNames.GetNPCAvatarAssetBandleName(characterUnitId, 1));
		}

		

		

		

		

		

		

		

		private static void WarmUpWhenNotLoaded(global::UnityEngine.ShaderVariantCollection shaderVariantCollection)
		{
			if (!shaderVariantCollection.isWarmedUp)
			{
				shaderVariantCollection.WarmUp();
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> GetDitherTexture()
		{
			UnityEngine.Object obj = await global::UnityEngine.Resources.LoadAsync<global::UnityEngine.Texture2D>("Mysekai/Textures/Character/dither");
			return (obj is null) ? null : (obj as global::UnityEngine.Texture2D);
		}

		

		

		public static global::UnityEngine.Mesh CombineMesh(global::UnityEngine.SkinnedMeshRenderer bodyRenderer, global::UnityEngine.Mesh accessoryMesh, bool accessorySkinning)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::UnityEngine.BoneWeight> list5 = new global::System.Collections.Generic.List<global::UnityEngine.BoneWeight>();
			global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> list6 = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();
			int indexOffset = 0;
			global::UnityEngine.Mesh sharedMesh = bodyRenderer.sharedMesh;
			list2.AddRange(sharedMesh.vertices);
			list3.AddRange(sharedMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
			{
				x = x.x,
				y = x.y
			}));
			list4.AddRange(sharedMesh.GetTriangles(0));
			list5.AddRange(sharedMesh.boneWeights);
			list.AddRange(bodyRenderer.bones);
			list6.AddRange(sharedMesh.bindposes);
			global::UnityEngine.Transform[] componentsInChildren = bodyRenderer.transform.parent.GetComponentsInChildren<global::UnityEngine.Transform>();
			if (accessoryMesh != null)
			{
				int headNodeIndex = list.FindIndex((global::UnityEngine.Transform x) => x.name == "Head");
				global::UnityEngine.Vector3 accessoryNodeOffset = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Accessory_face").position;
				indexOffset = list2.Count;
				list4.AddRange(from x in accessoryMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(accessoryMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 1f
				}));
				global::System.Collections.Generic.IEnumerable<global::UnityEngine.BoneWeight> collection;
				if (accessorySkinning)
				{
					list2.AddRange(accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) => x));
					int boneOffset = list.Count;
					list6.AddRange(accessoryMesh.bindposes);
					collection = accessoryMesh.boneWeights.Select((global::UnityEngine.BoneWeight x) =>
					{
						global::UnityEngine.BoneWeight result = x;
						int boneIndex = result.boneIndex0;
						result.boneIndex0 = boneOffset + boneIndex;
						int boneIndex2 = result.boneIndex1;
						result.boneIndex1 = boneOffset + boneIndex2;
						int boneIndex3 = result.boneIndex2;
						result.boneIndex2 = boneOffset + boneIndex3;
						int boneIndex4 = result.boneIndex3;
						result.boneIndex3 = boneOffset + boneIndex4;
						return result;
					});
				}
				else
				{
					list2.AddRange(accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
					{
						float x2 = accessoryNodeOffset.x;
						float y = accessoryNodeOffset.y;
						float z = accessoryNodeOffset.z;
						return new global::UnityEngine.Vector3
						{
							x = x.x + x2,
							y = x.y + y,
							z = x.z + z
						};
					}));
					collection = accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
					{
						int boneIndex = headNodeIndex;
						return new global::UnityEngine.BoneWeight
						{
							boneIndex0 = boneIndex,
							weight0 = 1f
						};
					});
				}
				list5.AddRange(collection);
			}
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			mesh.vertices = list2.ToArray();
			mesh.SetUVs(0, list3.ToArray());
			mesh.boneWeights = list5.ToArray();
			mesh.subMeshCount = 1;
			mesh.triangles = list4.ToArray();
			mesh.bindposes = list6.ToArray();
			mesh.RecalculateBounds();
			return mesh;
		}

		public static global::UnityEngine.Mesh CombineMesh(global::UnityEngine.SkinnedMeshRenderer bodyRenderer, global::UnityEngine.Mesh accessoryMesh, global::UnityEngine.Mesh penlightBodyMesh, global::UnityEngine.Mesh penlightLightMesh, bool accessorySkinning)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list3 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::UnityEngine.BoneWeight> list5 = new global::System.Collections.Generic.List<global::UnityEngine.BoneWeight>();
			global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> list6 = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();
			int indexOffset = 0;
			global::UnityEngine.Mesh sharedMesh = bodyRenderer.sharedMesh;
			list2.AddRange(sharedMesh.vertices);
			list3.AddRange(sharedMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
			{
				x = x.x,
				y = x.y
			}));
			list4.AddRange(sharedMesh.GetTriangles(0));
			list5.AddRange(sharedMesh.boneWeights);
			list.AddRange(bodyRenderer.bones);
			list6.AddRange(sharedMesh.bindposes);
			global::UnityEngine.Transform[] componentsInChildren = bodyRenderer.transform.parent.GetComponentsInChildren<global::UnityEngine.Transform>();
			if (accessoryMesh != null)
			{
				int headNodeIndex = list.FindIndex((global::UnityEngine.Transform x) => x.name == "Head");
				global::UnityEngine.Vector3 accessoryNodeOffset = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Accessory_face").position;
				indexOffset = list2.Count;
				list4.AddRange(from x in accessoryMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(accessoryMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 1f
				}));
				global::System.Collections.Generic.IEnumerable<global::UnityEngine.BoneWeight> collection;
				if (accessorySkinning)
				{
					list2.AddRange(accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) => x));
					int boneOffset = list.Count;
					list6.AddRange(accessoryMesh.bindposes);
					collection = accessoryMesh.boneWeights.Select((global::UnityEngine.BoneWeight x) =>
					{
						global::UnityEngine.BoneWeight result = x;
						int boneIndex = result.boneIndex0;
						result.boneIndex0 = boneOffset + boneIndex;
						int boneIndex2 = result.boneIndex1;
						result.boneIndex1 = boneOffset + boneIndex2;
						int boneIndex3 = result.boneIndex2;
						result.boneIndex2 = boneOffset + boneIndex3;
						int boneIndex4 = result.boneIndex3;
						result.boneIndex3 = boneOffset + boneIndex4;
						return result;
					});
				}
				else
				{
					list2.AddRange(accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
					{
						float x2 = accessoryNodeOffset.x;
						float y = accessoryNodeOffset.y;
						float z = accessoryNodeOffset.z;
						return new global::UnityEngine.Vector3
						{
							x = x.x + x2,
							y = x.y + y,
							z = x.z + z
						};
					}));
					collection = accessoryMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
					{
						int boneIndex = headNodeIndex;
						return new global::UnityEngine.BoneWeight
						{
							boneIndex0 = boneIndex,
							weight0 = 1f
						};
					});
				}
				list5.AddRange(collection);
			}
			if (penlightBodyMesh != null && penlightLightMesh != null)
			{
				int leftHandNodeIndex = list.FindIndex((global::UnityEngine.Transform x) => x.name == "Penlight_L");
				global::UnityEngine.Transform leftPenlightNode = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Penlight_01_L");
				indexOffset = list2.Count;
				list2.AddRange(penlightBodyMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					global::UnityEngine.Vector3 vector = leftPenlightNode.rotation * x;
					global::UnityEngine.Vector3 position = leftPenlightNode.position;
					return new global::UnityEngine.Vector3
					{
						x = vector.x + position.x,
						y = vector.y + position.y,
						z = vector.z + position.z
					};
				}));
				list4.AddRange(from x in penlightBodyMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(penlightBodyMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 2f
				}));
				list5.AddRange(penlightBodyMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					int boneIndex = leftHandNodeIndex;
					return new global::UnityEngine.BoneWeight
					{
						boneIndex0 = boneIndex,
						weight0 = 1f
					};
				}));
				indexOffset = list2.Count;
				list2.AddRange(penlightLightMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					global::UnityEngine.Vector3 vector = leftPenlightNode.rotation * x;
					global::UnityEngine.Vector3 position = leftPenlightNode.position;
					return new global::UnityEngine.Vector3
					{
						x = vector.x + position.x,
						y = vector.y + position.y,
						z = vector.z + position.z
					};
				}));
				list4.AddRange(from x in penlightLightMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(penlightLightMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 3f
				}));
				list5.AddRange(penlightLightMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					int boneIndex = leftHandNodeIndex;
					return new global::UnityEngine.BoneWeight
					{
						boneIndex0 = boneIndex,
						weight0 = 1f
					};
				}));
				int rightHandNodeIndex = list.FindIndex((global::UnityEngine.Transform x) => x.name == "Penlight_R");
				global::UnityEngine.Transform rightPenlightNode = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Penlight_01_R");
				indexOffset = list2.Count;
				list2.AddRange(penlightBodyMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					global::UnityEngine.Vector3 vector = rightPenlightNode.rotation * x;
					global::UnityEngine.Vector3 position = rightPenlightNode.position;
					return new global::UnityEngine.Vector3
					{
						x = vector.x + position.x,
						y = vector.y + position.y,
						z = vector.z + position.z
					};
				}));
				list4.AddRange(from x in penlightBodyMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(penlightBodyMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 4f
				}));
				list5.AddRange(penlightBodyMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					int boneIndex = rightHandNodeIndex;
					return new global::UnityEngine.BoneWeight
					{
						boneIndex0 = boneIndex,
						weight0 = 1f
					};
				}));
				indexOffset = list2.Count;
				list2.AddRange(penlightLightMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					global::UnityEngine.Vector3 vector = rightPenlightNode.rotation * x;
					global::UnityEngine.Vector3 position = rightPenlightNode.position;
					return new global::UnityEngine.Vector3
					{
						x = vector.x + position.x,
						y = vector.y + position.y,
						z = vector.z + position.z
					};
				}));
				list4.AddRange(from x in penlightLightMesh.GetTriangles(0)
					select indexOffset + x);
				list3.AddRange(penlightLightMesh.uv.Select((global::UnityEngine.Vector2 x) => new global::UnityEngine.Vector3
				{
					x = x.x,
					y = x.y,
					z = 5f
				}));
				list5.AddRange(penlightLightMesh.vertices.Select((global::UnityEngine.Vector3 x) =>
				{
					int boneIndex = rightHandNodeIndex;
					return new global::UnityEngine.BoneWeight
					{
						boneIndex0 = boneIndex,
						weight0 = 1f
					};
				}));
			}
			global::UnityEngine.Mesh mesh = new global::UnityEngine.Mesh();
			mesh.vertices = list2.ToArray();
			mesh.SetUVs(0, list3.ToArray());
			mesh.boneWeights = list5.ToArray();
			mesh.subMeshCount = 1;
			mesh.triangles = list4.ToArray();
			mesh.bindposes = list6.ToArray();
			mesh.RecalculateBounds();
			return mesh;
		}

		public static global::UnityEngine.GameObject CreateMysekaiAvatarItem(string assetBundleName, string fileName, global::UnityEngine.Transform parent)
		{
			global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(LoadMysekaiAvatarItem(assetBundleName, fileName), parent);
			gameObject.transform.localPosition = global::UnityEngine.Vector3.zero;
			gameObject.transform.localRotation = global::UnityEngine.Quaternion.identity;
			return gameObject;
		}

		public static global::UnityEngine.GameObject LoadMysekaiAvatarItem(string assetBundleName, string fileName)
		{
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>(assetBundleName + fileName, fileName + ".prefab");
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("ツールモデルのロードエラー AssetBundle" + assetBundleName + " FileName" + fileName);
				gameObject = null;
			}
			return gameObject;
		}
	}
}
