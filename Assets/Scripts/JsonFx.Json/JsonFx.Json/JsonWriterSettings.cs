using System;

namespace JsonFx.Json
{
	public class JsonWriterSettings
	{
		private WriteDelegate<global::System.DateTime> dateTimeSerializer;

		private int maxDepth = 25;

		private string newLine = global::System.Environment.NewLine;

		private bool prettyPrint;

		private string tab = "\t";

		private string typeHintName;

		private bool useXmlSerializationAttributes;

		public virtual string TypeHintName => typeHintName;

		public virtual bool PrettyPrint => prettyPrint;

		public virtual string Tab => tab;

		public virtual string NewLine => newLine;

		public virtual int MaxDepth => maxDepth;

		public virtual bool UseXmlSerializationAttributes => useXmlSerializationAttributes;

		public virtual WriteDelegate<global::System.DateTime> DateTimeSerializer => dateTimeSerializer;
	}
}
