using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sekai
{
	public class PanoramaAreaWalkPathData : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public struct ApperMobInfo
		{
			public int character2dId;

			public int costume2dGroupId;

			public int weight;

			public ApperMobInfo(int character2dId, int costume2dGtoupId, int weight)
			{
				this.character2dId = character2dId;
				this.costume2dGroupId = costume2dGtoupId;
				this.weight = weight;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color gizmoColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 0.5f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathSnippet> snippets;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathData.ApperMobInfo> apperMobs;

		[global::UnityEngine.SerializeField]
		private int initialMin = 1;

		[global::UnityEngine.SerializeField]
		private int initialMax = 3;

		[global::UnityEngine.SerializeField]
		private float spawnIntervalMin = 3f;

		[global::UnityEngine.SerializeField]
		private float spawnIntervalMax = 10f;

		public global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathSnippet> Snippets
		{
			get
			{
				global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathSnippet> list = snippets;
				if (list == null)
				{
					snippets = new global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathSnippet>();
					list = snippets;
				}
				return list;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathData.ApperMobInfo> ApperMobs => apperMobs;

		public int InitialMin => initialMin;

		public int InitialMax => initialMax;

		public float SpawnIntervalMin => spawnIntervalMin;

		public float SpawnIntervalMax => spawnIntervalMax;

		public int GetEmitMobId()
		{
			global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathData.ApperMobInfo> list = apperMobs;
			if (list != null)
			{
				int num = list.Sum((ApperMobInfo x) => x.weight);
				if (num != 0)
				{
					int num2 = UnityEngine.Random.Range(0, num);
					global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathData.ApperMobInfo> list2 = apperMobs;
					int num3 = 0;
					while (true)
					{
						if (num3 >= list2.Count)
						{
							return 1;
						}
						ApperMobInfo apperMobInfo = list2[num3];
						ApperMobInfo apperMobInfo2 = apperMobs[num3];
						if (num2 < apperMobInfo.weight)
						{
							return apperMobInfo2.character2dId;
						}
						list2 = apperMobs;
						if (list2 == null)
						{
							break;
						}
						int num4 = num3 + 1;
						num2 -= apperMobInfo2.weight;
						num3 = num4;
					}
					throw new global::System.NullReferenceException();
				}
				return apperMobs[0].character2dId;
			}
			return 1;
		}

		public ApperMobInfo GetEmitMob()
		{
			global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathData.ApperMobInfo> list = apperMobs;
			int weight;
			int costume2dGroupId2;
			int character2dId2;
			if (list != null)
			{
				int num = list.Sum((ApperMobInfo x) => x.weight);
				if (num != 0)
				{
					int num2 = UnityEngine.Random.Range(0, num);
					global::System.Collections.Generic.List<global::Sekai.PanoramaAreaWalkPathData.ApperMobInfo> list2 = apperMobs;
					int num3 = 0;
					while (true)
					{
						if (num3 < list2.Count)
						{
							ApperMobInfo apperMobInfo = list2[num3];
							ApperMobInfo apperMobInfo2 = apperMobs[num3];
							if (num2 < apperMobInfo.weight)
							{
								int character2dId = apperMobInfo2.character2dId;
								int costume2dGroupId = apperMobInfo2.costume2dGroupId;
								weight = apperMobInfo2.weight;
								costume2dGroupId2 = costume2dGroupId;
								character2dId2 = character2dId;
								break;
							}
							list2 = apperMobs;
							if (list2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							int num4 = num3 + 1;
							num2 -= apperMobInfo2.weight;
							num3 = num4;
							continue;
						}
						character2dId2 = 1;
						costume2dGroupId2 = 1;
						weight = 1;
						break;
					}
				}
				else
				{
					ApperMobInfo apperMobInfo3 = apperMobs[0];
					int character2dId3 = apperMobInfo3.character2dId;
					int costume2dGroupId3 = apperMobInfo3.costume2dGroupId;
					weight = apperMobInfo3.weight;
					costume2dGroupId2 = costume2dGroupId3;
					character2dId2 = character2dId3;
				}
			}
			else
			{
				character2dId2 = 1;
				costume2dGroupId2 = 1;
				weight = 1;
			}
			return new ApperMobInfo
			{
				character2dId = character2dId2,
				costume2dGroupId = costume2dGroupId2,
				weight = weight
			};
		}
	}
}
