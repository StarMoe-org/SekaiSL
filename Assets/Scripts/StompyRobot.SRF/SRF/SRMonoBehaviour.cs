using System.Diagnostics;
using UnityEngine;

namespace SRF
{
	public abstract class SRMonoBehaviour : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.Collider _collider;

		private global::UnityEngine.Transform _transform;

		private global::UnityEngine.Rigidbody _rigidBody;

		private global::UnityEngine.GameObject _gameObject;

		private global::UnityEngine.Rigidbody2D _rigidbody2D;

		private global::UnityEngine.Collider2D _collider2D;

		public global::UnityEngine.Transform CachedTransform
		{
			[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
			[global::System.Diagnostics.DebuggerStepThroughAttribute]
			get
			{
				if (_transform == null)
				{
					_transform = base.transform;
				}
				return _transform;
			}
		}

		public global::UnityEngine.Collider CachedCollider
		{
			[global::System.Diagnostics.DebuggerStepThroughAttribute]
			[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
			get
			{
				if (_collider == null)
				{
					_collider = GetComponent<global::UnityEngine.Collider>();
				}
				return _collider;
			}
		}

		public global::UnityEngine.Collider2D CachedCollider2D
		{
			[global::System.Diagnostics.DebuggerStepThroughAttribute]
			[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
			get
			{
				if (_collider2D == null)
				{
					_collider2D = GetComponent<global::UnityEngine.Collider2D>();
				}
				return _collider2D;
			}
		}

		public global::UnityEngine.Rigidbody CachedRigidBody
		{
			[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
			[global::System.Diagnostics.DebuggerStepThroughAttribute]
			get
			{
				if (_rigidBody == null)
				{
					_rigidBody = GetComponent<global::UnityEngine.Rigidbody>();
				}
				return _rigidBody;
			}
		}

		public global::UnityEngine.Rigidbody2D CachedRigidBody2D
		{
			[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
			[global::System.Diagnostics.DebuggerStepThroughAttribute]
			get
			{
				if (_rigidbody2D == null)
				{
					_rigidbody2D = GetComponent<global::UnityEngine.Rigidbody2D>();
				}
				return _rigidbody2D;
			}
		}

		public global::UnityEngine.GameObject CachedGameObject
		{
			[global::System.Diagnostics.DebuggerStepThroughAttribute]
			[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
			get
			{
				if (_gameObject == null)
				{
					_gameObject = gameObject;
				}
				return _gameObject;
			}
		}

		public new global::UnityEngine.Transform transform => CachedTransform;

		[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
		[global::System.Diagnostics.DebuggerStepThroughAttribute]
		protected void AssertNotNull(object value, string fieldName = null)
		{
			SRDebugUtil.AssertNotNull(value, fieldName, this);
		}

		[global::System.Diagnostics.DebuggerStepThroughAttribute]
		[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
		protected void Assert(bool condition, string message = null)
		{
			SRDebugUtil.Assert(condition, message, this);
		}

		[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		[global::System.Diagnostics.DebuggerStepThroughAttribute]
		protected void EditorAssertNotNull(object value, string fieldName = null)
		{
			SRDebugUtil.AssertNotNull(value, fieldName, this);
		}

		[global::System.Diagnostics.DebuggerStepThroughAttribute]
		[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		protected void EditorAssert(bool condition, string message = null)
		{
			SRDebugUtil.Assert(condition, message, this);
		}
	}
}
