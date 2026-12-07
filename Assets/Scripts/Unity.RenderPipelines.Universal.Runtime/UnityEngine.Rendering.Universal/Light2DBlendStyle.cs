using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Scripting.APIUpdating.MovedFromAttribute("UnityEngine.Experimental.Rendering.Universal")]
	public struct Light2DBlendStyle
	{
		internal enum TextureChannel
		{
			None,
			R,
			G,
			B,
			A,
			OneMinusR,
			OneMinusG,
			OneMinusB,
			OneMinusA
		}

		internal struct MaskChannelFilter
		{
			internal global::UnityEngine.Vector4 _mask;

			internal global::UnityEngine.Vector4 _inverted;

			public global::UnityEngine.Vector4 mask
			{
				readonly get
				{
					return _mask;
				}
				private set
				{
					_mask = value;
				}
			}

			public global::UnityEngine.Vector4 inverted
			{
				readonly get
				{
					return _inverted;
				}
				private set
				{
					_inverted = value;
				}
			}

			public MaskChannelFilter(global::UnityEngine.Vector4 m, global::UnityEngine.Vector4 i)
			{
				this._mask = m;
				this._inverted = i;
			}
		}

		internal enum BlendMode
		{
			Additive,
			Multiply,
			Subtractive
		}

		[global::System.SerializableAttribute]
		internal struct BlendFactors
		{
			public float multiplicative;

			public float additive;
		}

		public string name;

		[global::UnityEngine.SerializeField]
		internal TextureChannel maskTextureChannel;

		[global::UnityEngine.SerializeField]
		internal BlendMode blendMode;

		internal int renderTargetHandleId;

		internal global::UnityEngine.Rendering.RTHandle renderTargetHandle;

		internal global::UnityEngine.Vector2 blendFactors
		{
			get
			{
				BlendMode blendMode = this.blendMode;
				if ((uint)blendMode <= 2u)
				{
					return new global::UnityEngine.Vector2
					{
						x = global::System.BitConverter.Int32BitsToSingle((int)(((blendMode != BlendMode.Additive) ? (((blendMode != BlendMode.Multiply) ? 0L : 1065353216L) | (((blendMode != BlendMode.Multiply) ? 3212836864L : 0L) << 32)) : 4575657221408423936L) & 0xFFFFFFFFL)),
						y = global::System.BitConverter.Int32BitsToSingle((int)((ulong)((blendMode != BlendMode.Additive) ? (((blendMode != BlendMode.Multiply) ? 0L : 1065353216L) | (((blendMode != BlendMode.Multiply) ? 3212836864L : 0L) << 32)) : 4575657221408423936L) >> 32))
					};
				}
				return new global::UnityEngine.Vector2
				{
					x = 1f
				};
			}
		}

		internal MaskChannelFilter maskTextureChannelFilter
		{
			get
			{
				TextureChannel textureChannel = maskTextureChannel;
				if ((uint)(textureChannel + -1) <= 7u)
				{
					return (textureChannel + -1) switch
					{
						TextureChannel.OneMinusB => new MaskChannelFilter
						{
							_mask = 
							{
								w = 1f
							},
							_inverted = 
							{
								w = 1f
							}
						}, 
						TextureChannel.OneMinusG => new MaskChannelFilter
						{
							_mask = 
							{
								z = 1f
							},
							_inverted = 
							{
								z = 1f
							}
						}, 
						TextureChannel.OneMinusR => new MaskChannelFilter
						{
							_mask = 
							{
								y = 1f
							},
							_inverted = 
							{
								y = 1f
							}
						}, 
						TextureChannel.A => new MaskChannelFilter
						{
							_mask = 
							{
								x = 1f
							},
							_inverted = 
							{
								x = 1f
							}
						}, 
						TextureChannel.B => new MaskChannelFilter
						{
							_mask = new global::UnityEngine.Vector4
							{
								w = 1f
							}
						}, 
						TextureChannel.G => new MaskChannelFilter
						{
							_mask = new global::UnityEngine.Vector4
							{
								z = 1f
							}
						}, 
						TextureChannel.R => new MaskChannelFilter
						{
							_mask = new global::UnityEngine.Vector4
							{
								y = 1f
							}
						}, 
						_ => new MaskChannelFilter
						{
							_mask = new global::UnityEngine.Vector4
							{
								x = 1f
							}
						}, 
					};
				}
				global::UnityEngine.Vector4 zero = global::UnityEngine.Vector4.zero;
				return new MaskChannelFilter(zero, zero);
			}
		}

		internal bool isDirty { get; set; }

		internal bool hasRenderTarget { get; set; }
	}
}
