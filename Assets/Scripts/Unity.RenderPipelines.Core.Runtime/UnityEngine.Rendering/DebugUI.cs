using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;

namespace UnityEngine.Rendering
{
	public class DebugUI
	{
		public class Container : Widget, IContainer
		{
			private const string k_IDToken = "#";

			internal bool hideDisplayName
			{
				get
				{
					if (string.IsNullOrEmpty(displayName))
					{
						return true;
					}
					return displayName.StartsWith("#");
				}
			}

			public ObservableList<Widget> children { get; private set; }

			public override Panel panel
			{
				get
				{
					return m_Panel;
				}
				internal set
				{
					if (value != null && (byte)(sbyte)((byte)(sbyte)((uint)(byte)value.flags >> (4 & 7)) & (byte)1) << 4 != 0)
					{
						return;
					}
					m_Panel = value;
					int count = children.Count;
					if (count < 1)
					{
						return;
					}
					int num = 0;
					while (true)
					{
						children[num].panel = value;
						if (count == num + 1)
						{
							break;
						}
						num++;
					}
				}
			}

			public Container()
				: this(string.Empty, new ObservableList<Widget>())
			{
			}

			public Container(string id)
				: this("#" + id, new ObservableList<Widget>())
			{
			}

			public Container(string displayName, ObservableList<Widget> children)
			{
				base.displayName = displayName;
				this.children = children;
				children.ItemAdded += OnItemAdded;
				children.ItemRemoved += OnItemRemoved;
				ObservableList<Widget> observableList = this.children;
				for (int num = 0; num < observableList.Count; num++)
				{
					ObservableList<Widget> observableList2 = this.children;
					OnItemAdded(observableList2, new ListChangedEventArgs<Widget>(num, observableList2[num]));
					observableList = this.children;
				}
			}

			internal override void GenerateQueryPath()
			{
				base.GenerateQueryPath();
				int count = children.Count;
				if (count < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					children[num].GenerateQueryPath();
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
			}

			protected virtual void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				Widget item = e.item;
				if (item != null)
				{
					item.panel = m_Panel;
					e.item.parent = this;
				}
				m_Panel?.SetDirty();
			}

			protected virtual void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				Widget item = e.item;
				if (item != null)
				{
					item.panel = null;
					e.item.parent = null;
				}
				m_Panel?.SetDirty();
			}

			public override int GetHashCode()
			{
				int hashCode = queryPath.GetHashCode();
				int num = (isHiddenCallback?.Invoke() ?? false).GetHashCode() + hashCode * 23 + 8993;
				int count = children.Count;
				if (count < 1)
				{
					return num;
				}
				int num2 = 0;
				int num3 = num;
				int hashCode2;
				while (true)
				{
					hashCode2 = children[num2].GetHashCode();
					if (count == num2 + 1)
					{
						break;
					}
					num2++;
					num3 = hashCode2 + num3 * 23;
				}
				return hashCode2 + num3 * 23;
			}
		}

		public class Foldout : Container, IValueField
		{
			public struct ContextMenuItem
			{
				public string displayName;

				public global::System.Action action;
			}

			public bool opened;

			public bool isHeader;

			public global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Foldout.ContextMenuItem> contextMenuItems;

			public bool isReadOnly => false;

			public string[] columnLabels { get; set; }

			public string[] columnTooltips { get; set; }

			public Foldout()
			{
			}

			public Foldout(string displayName, ObservableList<Widget> children, string[] columnLabels = null, string[] columnTooltips = null)
				: base(displayName, children)
			{
				this.columnLabels = columnLabels;
				this.columnTooltips = columnTooltips;
			}

			public bool GetValue()
			{
				return opened;
			}

			object IValueField.GetValue()
			{
				return opened;
			}

			public void SetValue(object value)
			{
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				opened = (bool)value;
			}

			public object ValidateValue(object value)
			{
				return value;
			}

			public void SetValue(bool value)
			{
				opened = value;
			}
		}

		public class HBox : Container
		{
			public HBox()
			{
				displayName = "HBox";
			}
		}

		public class VBox : Container
		{
			public VBox()
			{
				displayName = "VBox";
			}
		}

		public class Table : Container
		{
			public class Row : Foldout
			{
				public Row()
				{
					displayName = "Row";
				}
			}

			public bool isReadOnly;

			private bool[] m_Header;

			public bool[] VisibleColumns
			{
				get
				{
					bool[] array = m_Header;
					if (array == null)
					{
						int num;
						if (children.Count != 0)
						{
							num = ((Container)children[0]).children.Count;
							ObservableList<Widget> observableList = children;
							for (int num2 = 1; num2 < observableList.Count; num2++)
							{
								if (((Container)children[num2]).children.Count != num)
								{
									global::UnityEngine.Debug.LogError("All rows must have the same number of children.");
									array = null;
									return array;
								}
								observableList = children;
							}
						}
						else
						{
							num = 0;
						}
						m_Header = new bool[num];
						array = m_Header;
						if (num < 1)
						{
							return array;
						}
						long num3 = 0L;
						int num4 = -32;
						while (true)
						{
							if ((uint)num3 >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array[(nint)(num4 + 32L)] = true;
							if ((uint)num == num3 + 1L)
							{
								break;
							}
							num3++;
							num4++;
						}
					}
					return array;
				}
			}

			public Table()
			{
				displayName = "Array";
			}

			public void SetColumnVisibility(int index, bool visible)
			{
				bool[] visibleColumns = VisibleColumns;
				if ((uint)index >> 31 << 31 == 0 && visibleColumns.Length >= index)
				{
					visibleColumns[index] = visible;
				}
			}

			public bool GetColumnVisibility(int index)
			{
				bool[] visibleColumns = VisibleColumns;
				if ((uint)index >> 31 << 31 == 0)
				{
					if (visibleColumns.Length < index)
					{
						return false;
					}
					return visibleColumns[index];
				}
				return false;
			}

			protected override void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				base.OnItemAdded(sender, e);
				m_Header = null;
			}

			protected override void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				base.OnItemRemoved(sender, e);
				m_Header = null;
			}
		}

		[global::System.FlagsAttribute]
		public enum Flags
		{
			None = 0,
			EditorOnly = 2,
			RuntimeOnly = 4,
			EditorForceUpdate = 8,
			FrequentlyUsed = 0x10
		}

		public abstract class Widget
		{
			public struct NameAndTooltip
			{
				public string name;

				public string tooltip;
			}

			protected Panel m_Panel;

			protected IContainer m_Parent;

			public global::System.Func<bool> isHiddenCallback;

			public virtual Panel panel
			{
				get
				{
					return m_Panel;
				}
				internal set
				{
					m_Panel = value;
				}
			}

			public virtual IContainer parent
			{
				get
				{
					return m_Parent;
				}
				internal set
				{
					m_Parent = value;
				}
			}

			public Flags flags { get; set; }

			public string displayName { get; set; }

			public string tooltip { get; set; }

			public string queryPath { get; private set; }

			public bool isEditorOnly => (byte)(sbyte)((byte)(sbyte)((uint)(byte)flags >> (1 & 7)) & (byte)1) != (byte)0;

			public bool isRuntimeOnly => (byte)(sbyte)((byte)(sbyte)((uint)(byte)flags >> (2 & 7)) & (byte)1) != (byte)0;

			public bool isInactiveInEditor
			{
				get
				{
					if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)flags >> (2 & 7)) & (byte)1) << 2 == 0)
					{
						return false;
					}
					return !global::UnityEngine.Application.isPlaying;
				}
			}

			public bool isHidden => isHiddenCallback?.Invoke() ?? false;

			public NameAndTooltip nameAndTooltip
			{
				set
				{
					displayName = value.name;
					tooltip = value.tooltip;
				}
			}

			internal virtual void GenerateQueryPath()
			{
				queryPath = displayName.Trim();
				IContainer container = m_Parent;
				if (container != null)
				{
					queryPath = container.queryPath + " -> " + queryPath;
				}
			}

			public override int GetHashCode()
			{
				int hashCode = queryPath.GetHashCode();
				return (isHiddenCallback?.Invoke() ?? false).GetHashCode() ^ hashCode;
			}
		}

		public interface IContainer
		{
			ObservableList<Widget> children { get; }

			string displayName { get; set; }

			string queryPath { get; }
		}

		public interface IValueField
		{
			object GetValue();

			void SetValue(object value);

			object ValidateValue(object value);
		}

		public class Button : Widget
		{
			public global::System.Action action { get; set; }
		}

		public class Value : Widget
		{
			public float refreshRate = 0.1f;

			public string formatString;

			public global::System.Func<object> getter { get; set; }

			public Value()
			{
				displayName = "";
			}

			public virtual object GetValue()
			{
				return getter();
			}

			public virtual string FormatString(object value)
			{
				return string.Format((!string.IsNullOrEmpty(formatString)) ? formatString : "{0}", value);
			}
		}

		public class ProgressBarValue : Value
		{
			public float min;

			public float max = 1f;

			public override string FormatString(object value)
			{
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				float reference = (float)value;
				float num = min;
				float num2 = max;
				float num3 = reference;
				float num4 = min;
				float num5 = max;
				return $"{(((num3 < num) ? num : ((!(num3 > num2)) ? num3 : num2)) - num4) / (num5 - num4):P1}";
			}
		}

		public class ValueTuple : Widget
		{
			public Value[] values;

			public int pinnedElementIndex = -1;

			public int numElements => values.Length;

			public float refreshRate => values.FirstOrDefault()?.refreshRate ?? 0.1f;
		}

		public abstract class Field<T> : Widget, IValueField
		{
			public global::System.Action<global::UnityEngine.Rendering.DebugUI.Field<T>, T> onValueChanged;

			public global::System.Func<T> getter { get; set; }

			public global::System.Action<T> setter { get; set; }

			object IValueField.ValidateValue(object value)
			{
				//IL_0074: Expected Obj, but got VT
				T val;
				if (value != null)
				{
					val = (T)((value is T) ? value : null);
					if (val == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val = default;
				}
				return ValidateValue(val);
			}

			public virtual T ValidateValue(T value)
			{
				return value;
			}

			object IValueField.GetValue()
			{
				//IL_0018: Expected Obj, but got VT
				return getter();
			}

			public T GetValue()
			{
				//IL_0018: Expected Obj, but got VT
				//IL_001d: Expected VT, but got Obj
				return getter();
			}

			public void SetValue(object value)
			{
				T val;
				if (value != null)
				{
					val = (T)((value is T) ? value : null);
					if (val == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val = default;
				}
				SetValue(val);
			}

			public virtual void SetValue(T value)
			{
				//IL_008b: Expected VT, but got Obj
				//IL_0043: Expected Obj, but got VT
				//IL_00c2: Expected VT, but got Obj
				T val = ValidateValue(value);
				if (val != null)
				{
					object obj = getter();
					if (val.Equals(obj))
					{
						return;
					}
				}
				setter(val);
				onValueChanged?.Invoke(this, val);
			}
		}

		public class BoolField : Field<bool>
		{
		}

		public class HistoryBoolField : BoolField
		{
			public global::System.Func<bool>[] historyGetter { get; set; }

			public int historyDepth => historyGetter?.Length ?? 0;

			public bool GetHistoryValue(int historyIndex)
			{
				return historyGetter[historyIndex]();
			}
		}

		public class IntField : Field<int>
		{
			public global::System.Func<int> min;

			public global::System.Func<int> max;

			public int incStep = 1;

			public int intStepMult = 10;

			public override int ValidateValue(int value)
			{
				global::System.Func<int> func = min;
				int num;
				if (func == null)
				{
					num = value;
				}
				else
				{
					int num2 = func();
					num = ((num2 >= value) ? num2 : value);
				}
				global::System.Func<int> func2 = max;
				if (func2 != null)
				{
					int num3 = func2();
					num = ((num >= num3) ? num3 : num);
				}
				return num;
			}
		}

		public class UIntField : Field<uint>
		{
			public global::System.Func<uint> min;

			public global::System.Func<uint> max;

			public uint incStep = 1u;

			public uint intStepMult = 10u;

			public override uint ValidateValue(uint value)
			{
				global::System.Func<uint> func = min;
				uint num;
				if (func == null)
				{
					num = value;
				}
				else
				{
					uint num2 = func();
					num = (((int)num2 >= (int)value) ? num2 : value);
				}
				global::System.Func<uint> func2 = max;
				if (func2 != null)
				{
					uint num3 = func2();
					num = (((int)num >= (int)num3) ? num3 : num);
				}
				return num;
			}
		}

		public class FloatField : Field<float>
		{
			public global::System.Func<float> min;

			public global::System.Func<float> max;

			public float incStep = 0.1f;

			public float incStepMult = 10f;

			public int decimals = 3;

			public override float ValidateValue(float value)
			{
				global::System.Func<float> func = min;
				float num;
				if (func == null)
				{
					num = value;
				}
				else
				{
					float num2 = func();
					num = ((!(num2 < value)) ? num2 : value);
				}
				global::System.Func<float> func2 = max;
				if (func2 != null)
				{
					float num3 = func2();
					num = ((!(num < num3)) ? num3 : num);
				}
				return num;
			}
		}

		public abstract class EnumField<T> : Field<T>
		{
			public global::UnityEngine.GUIContent[] enumNames;

			private int[] m_EnumValues;

			private static global::System.Text.RegularExpressions.Regex s_NicifyRegEx = new global::System.Text.RegularExpressions.Regex("([a-z](?=[A-Z])|[A-Z](?=[A-Z][a-z]))", global::System.Text.RegularExpressions.RegexOptions.Compiled);

			public int[] enumValues
			{
				get
				{
					return m_EnumValues;
				}
				set
				{
					bool flag2;
					bool flag3;
					int num3;
					int num4;
					if (value != null)
					{
						int value2 = value.Distinct().Count();
						int? num = null;
						num = value2;
						int value3 = value.Count();
						int? num2 = null;
						num2 = value3;
						int valueOrDefault = num.GetValueOrDefault();
						int valueOrDefault2 = num2.GetValueOrDefault();
						bool flag = num.HasValue;
						flag2 = num2.HasValue;
						flag3 = flag;
						num3 = valueOrDefault2;
						num4 = valueOrDefault;
					}
					else
					{
						num4 = 0;
						num3 = 0;
						flag3 = false;
						flag2 = false;
					}
					if (num4 != num3 || flag3 == !flag2)
					{
						global::UnityEngine.Debug.LogWarning(displayName + " - The values of the enum are duplicated, this might lead to a errors displaying the enum");
					}
					m_EnumValues = value;
				}
			}

			protected void AutoFillFromType(global::System.Type enumType)
			{
				if (!(enumType == null))
				{
					if (!enumType.IsEnum)
					{
						throw new global::System.ArgumentException("enumType must not be null and it must be an Enum type");
					}
					global::System.Collections.Generic.List<global::UnityEngine.GUIContent> value;
					using (ListPool<global::UnityEngine.GUIContent>.Get(out value))
					{
						global::System.Collections.Generic.List<int> value2;
						using (ListPool<int>.Get(out value2))
						{
							foreach (global::System.Reflection.FieldInfo item2 in from fieldInfo in enumType.GetFields(global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public)
								where !fieldInfo.IsDefined(typeof(global::System.ObsoleteAttribute)) && !fieldInfo.IsDefined(typeof(global::UnityEngine.HideInInspector))
								select fieldInfo)
							{
								global::UnityEngine.InspectorNameAttribute customAttribute = item2.GetCustomAttribute<global::UnityEngine.InspectorNameAttribute>();
								global::UnityEngine.GUIContent item = new global::UnityEngine.GUIContent((customAttribute == null) ? s_NicifyRegEx.Replace(item2.Name, "$1 ") : customAttribute.displayName);
								value.Add(item);
								object obj = global::System.Enum.Parse(enumType, item2.Name);
								if (value2 == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (obj == null)
								{
									throw new global::System.NullReferenceException();
								}
								value2.Add((int)obj);
							}
							enumNames = value.ToArray();
							enumValues = value2.ToArray();
							return;
						}
					}
				}
				throw new global::System.ArgumentException("enumType must not be null and it must be an Enum type");
			}
		}

		public class EnumField : EnumField<int>
		{
			internal int[] quickSeparators;

			private int[] m_Indexes;

			internal int[] indexes
			{
				get
				{
					int[] array = m_Indexes;
					if (array == null)
					{
						array = (m_Indexes = global::System.Linq.Enumerable.Range(0, enumNames?.Length ?? 0).ToArray());
					}
					return array;
				}
			}

			public global::System.Func<int> getIndex { get; set; }

			public global::System.Action<int> setIndex { get; set; }

			public int currentIndex
			{
				get
				{
					return getIndex();
				}
				set
				{
					setIndex(value);
				}
			}

			public global::System.Type autoEnum
			{
				set
				{
					AutoFillFromType(value);
					InitQuickSeparators();
				}
			}

			internal void InitQuickSeparators()
			{
				global::System.Collections.Generic.IEnumerable<string> source = enumNames.Select((global::UnityEngine.GUIContent x) =>
				{
					string[] array2 = x.text.Split('/');
					return (array2.Length != 1) ? array2[0] : "";
				});
				quickSeparators = new int[source.Distinct().Count()];
				if (quickSeparators.Length < 1)
				{
					return;
				}
				string text = null;
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					string text2 = source.ElementAt(num2);
					if (text == text2)
					{
						num2++;
						continue;
					}
					int[] array = quickSeparators;
					int num3 = array.Length;
					array[(nint)num] = num2;
					if (num + 1L >= num3)
					{
						break;
					}
					text = text2;
					num++;
					num2++;
				}
			}

			public override void SetValue(int value)
			{
				int num = ValidateValue(value);
				int num2 = global::System.Array.IndexOf(enumValues, num);
				if (getIndex() != num2 && !num.Equals(getter()))
				{
					setter(num);
					onValueChanged?.Invoke(this, num);
					if ((uint)num2 >> 31 << 31 == 0)
					{
						setIndex(num2);
					}
				}
			}
		}

		public class ObjectPopupField : Field<global::UnityEngine.Object>
		{
			public global::System.Func<global::System.Collections.Generic.IEnumerable<global::UnityEngine.Object>> getObjects { get; set; }
		}

		public class HistoryEnumField : EnumField
		{
			public global::System.Func<int>[] historyIndexGetter { get; set; }

			public int historyDepth => historyIndexGetter?.Length ?? 0;

			public int GetHistoryValue(int historyIndex)
			{
				return historyIndexGetter[historyIndex]();
			}
		}

		public class BitField : EnumField<global::System.Enum>
		{
			private global::System.Type m_EnumType;

			public global::System.Type enumType
			{
				get
				{
					return m_EnumType;
				}
				set
				{
					m_EnumType = value;
					AutoFillFromType(value);
				}
			}
		}

		public class ColorField : Field<global::UnityEngine.Color>
		{
			public bool hdr;

			public bool showAlpha = true;

			public bool showPicker = true;

			public float incStep = 0.025f;

			public float incStepMult = 5f;

			public int decimals = 3;

			public override global::UnityEngine.Color ValidateValue(global::UnityEngine.Color value)
			{
				if (hdr)
				{
					return value;
				}
				float a;
				if (value.a < 0f)
				{
					a = 0f;
				}
				else
				{
					float a2 = value.a;
					float num = 1f;
					float num2 = a2;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					a = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
				}
				global::UnityEngine.Color result = default;
				float r2;
				if (!(value.r < 0f))
				{
					float r = value.r;
					float num5 = 1f;
					float num6 = r;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					r2 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
				}
				else
				{
					r2 = 0f;
				}
				result.r = r2;
				float g2;
				if (!(value.g < 0f))
				{
					float g = value.g;
					float num9 = 1f;
					float num10 = g;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					g2 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
				}
				else
				{
					g2 = 0f;
				}
				result.g = g2;
				float b2;
				if (!(value.b < 0f))
				{
					float b = value.b;
					float num13 = 1f;
					float num14 = b;
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					b2 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
				}
				else
				{
					b2 = 0f;
				}
				result.b = b2;
				result.a = a;
				return result;
			}
		}

		public class Vector2Field : Field<global::UnityEngine.Vector2>
		{
			public float incStep = 0.025f;

			public float incStepMult = 10f;

			public int decimals = 3;
		}

		public class Vector3Field : Field<global::UnityEngine.Vector3>
		{
			public float incStep = 0.025f;

			public float incStepMult = 10f;

			public int decimals = 3;
		}

		public class Vector4Field : Field<global::UnityEngine.Vector4>
		{
			public float incStep = 0.025f;

			public float incStepMult = 10f;

			public int decimals = 3;
		}

		public class ObjectField : Field<global::UnityEngine.Object>
		{
			public global::System.Type type = typeof(global::UnityEngine.Object);
		}

		public class ObjectListField : Field<global::UnityEngine.Object[]>
		{
			public global::System.Type type = typeof(global::UnityEngine.Object);
		}

		public class MessageBox : Widget
		{
			public enum Style
			{
				Info,
				Warning,
				Error
			}

			public Style style;
		}

		public class Panel : IContainer, global::System.IComparable<global::UnityEngine.Rendering.DebugUI.Panel>
		{
			public event global::System.Action<global::UnityEngine.Rendering.DebugUI.Panel> onSetDirty = delegate
			{
			};

			public Flags flags { get; set; }

			public string displayName { get; set; }

			public int groupIndex { get; set; }

			public string queryPath => displayName;

			public bool isEditorOnly => (byte)(sbyte)((byte)(sbyte)((uint)(byte)flags >> (1 & 7)) & (byte)1) != (byte)0;

			public bool isRuntimeOnly => (byte)(sbyte)((byte)(sbyte)((uint)(byte)flags >> (2 & 7)) & (byte)1) != (byte)0;

			public bool isInactiveInEditor
			{
				get
				{
					if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)flags >> (2 & 7)) & (byte)1) << 2 == 0)
					{
						return false;
					}
					return !global::UnityEngine.Application.isPlaying;
				}
			}

			public bool editorForceUpdate => (byte)(sbyte)((byte)(sbyte)((uint)(byte)flags >> (3 & 7)) & (byte)1) != (byte)0;

			public ObservableList<Widget> children { get; private set; }

			public Panel()
			{
				children = new ObservableList<Widget>();
				children.ItemAdded += OnItemAdded;
				children.ItemRemoved += OnItemRemoved;
			}

			protected virtual void OnItemAdded(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				Widget item = e.item;
				if (item != null)
				{
					item.panel = this;
					e.item.parent = this;
				}
				SetDirty();
			}

			protected virtual void OnItemRemoved(ObservableList<Widget> sender, ListChangedEventArgs<Widget> e)
			{
				Widget item = e.item;
				if (item != null)
				{
					item.panel = null;
					e.item.parent = null;
				}
				SetDirty();
			}

			public void SetDirty()
			{
				int count = children.Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						children[num].GenerateQueryPath();
						if (count == num + 1)
						{
							break;
						}
						num++;
					}
					this.onSetDirty(this);
				}
				else
				{
					this.onSetDirty(this);
				}
			}

			public override int GetHashCode()
			{
				int hashCode = displayName.GetHashCode();
				int count = children.Count;
				if (count < 1)
				{
					return hashCode + 391;
				}
				int num = 0;
				int num2 = hashCode + 391;
				int hashCode2;
				while (true)
				{
					hashCode2 = children[num].GetHashCode();
					if (count == num + 1)
					{
						break;
					}
					num++;
					num2 = hashCode2 + num2 * 23;
				}
				return hashCode2 + num2 * 23;
			}

			int global::System.IComparable<global::UnityEngine.Rendering.DebugUI.Panel>.CompareTo(Panel other)
			{
				if (other != null)
				{
					return ((int)groupIndex).CompareTo(other.groupIndex);
				}
				return 1;
			}
		}
	}
}
