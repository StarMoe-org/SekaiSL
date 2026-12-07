using System;
using UnityEngine;

namespace Sekai.Rendering
{
	[global::System.SerializableAttribute]
	public class SubElement
	{
		public global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public global::UnityEngine.Color colorFinal = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public float position;

		public global::UnityEngine.Vector3 offset;

		public float angle;

		public float scale;

		public float random;

		public float random2;

		public float RandomScaleSeed;

		public float RandomColorSeedR;

		public float RandomColorSeedG;

		public float RandomColorSeedB;

		public float RandomColorSeedA;

		public SubElement()
		{
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			offset.z = 0f;
			random = 0.5f;
			random2 = 0.5f;
			RandomScaleSeed = 0.5f;
			RandomColorSeedR = 0.5f;
			RandomColorSeedG = 0.5f;
			RandomColorSeedB = 0.5f;
			offset.x = zero.x;
			offset.y = zero.y;
			RandomColorSeedA = 0.5f;
		}
	}
}
