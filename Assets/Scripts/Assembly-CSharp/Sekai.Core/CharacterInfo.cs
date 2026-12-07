using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public struct CharacterInfo
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private int id;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private string headOptional;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private string face;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private string body;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private string colorVariation;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private string headOptionalColorVariation;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private ModelPrefabType prefabType;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool isHeelOffset;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private float defaultHeelOffset;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private MotionInfo motionInfo;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private MusicItemInfo[] musicItemInfos;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		public bool useHairShadow;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private bool disinheritCharacterInfo;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool isLoadInActive;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool isInsertCharacter;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool isUseSpringBoneController;

		public int Id => id;

		public string HeadOptional => headOptional;

		public string Face => face;

		public string Body => body;

		public string ColorVariation => colorVariation;

		public string HeadOptionalColorVariation => headOptionalColorVariation;

		public ModelPrefabType PrefabType => prefabType;

		public FaceModelType FaceModelType { get; set; }

		public bool IsHeelOffset => isHeelOffset;

		public float DefaultHeelOffset => defaultHeelOffset;

		public MotionInfo MotionInfo => motionInfo;

		public MusicItemInfo[] MusicItemInfos => musicItemInfos;

		public bool UseHairShadow => useHairShadow;

		public bool DisinheritCharacterInfo => disinheritCharacterInfo;

		public bool IsLoadInActive => isLoadInActive;

		public bool IsInsertCharacter => isInsertCharacter;

		public bool IsUseSpringBoneController => isUseSpringBoneController;

		public CharacterInfo(int id = 1)
		{
			this.id = id;
			prefabType = ModelPrefabType.Default;
			FaceModelType = FaceModelType.Normal;
			isHeelOffset = true;
			defaultHeelOffset = 0f;
			musicItemInfos = new MusicItemInfo[0];
			motionInfo = default;
			headOptional = string.Empty;
			face = string.Empty;
			body = string.Empty;
			colorVariation = string.Empty;
			headOptionalColorVariation = string.Empty;
			isUseSpringBoneController = false;
			useHairShadow = false;
			disinheritCharacterInfo = false;
			isLoadInActive = false;
			isInsertCharacter = false;
		}

		public void SetDefaultHeelOffset(float heelOffset)
		{
			defaultHeelOffset = heelOffset;
		}
	}
}
