using System;
using System.Collections.Generic;
using System.Text;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal class RenderGraphLogger
	{
		private global::System.Collections.Generic.Dictionary<string, global::System.Text.StringBuilder> m_LogMap = new global::System.Collections.Generic.Dictionary<string, global::System.Text.StringBuilder>();

		private global::System.Text.StringBuilder m_CurrentBuilder;

		private int m_CurrentIndentation;

		public void Initialize(string logName)
		{
			global::System.Text.StringBuilder stringBuilder;
			if (m_LogMap.TryGetValue(logName, out var value))
			{
				stringBuilder = value;
			}
			else
			{
				stringBuilder = new global::System.Text.StringBuilder();
				m_LogMap.Add(logName, stringBuilder);
			}
			m_CurrentBuilder = stringBuilder;
			global::System.Text.StringBuilder stringBuilder2 = m_CurrentBuilder.Clear();
			m_CurrentIndentation = 0;
		}

		public void IncrementIndentation(int value)
		{
			m_CurrentIndentation += ((value < 0) ? (-value) : value);
		}

		public void DecrementIndentation(int value)
		{
			m_CurrentIndentation = global::System.Math.Max(0, m_CurrentIndentation - ((value < 0) ? (-value) : value));
		}

		public void LogLine(string format, params object[] args)
		{
			global::System.Text.StringBuilder currentBuilder = m_CurrentBuilder;
			int num = -1;
			while (num + 1 < m_CurrentIndentation)
			{
				global::System.Text.StringBuilder stringBuilder = currentBuilder.Append('\t');
				currentBuilder = m_CurrentBuilder;
				if (currentBuilder == null)
				{
					throw new global::System.NullReferenceException();
				}
				num++;
			}
			global::System.Text.StringBuilder stringBuilder2 = currentBuilder.AppendFormat(format, args);
			m_CurrentBuilder.AppendLine();
		}

		public string GetLog(string logName)
		{
			if (m_LogMap.TryGetValue(logName, out var value))
			{
				return value.ToString();
			}
			return "";
		}

		public string GetAllLogs()
		{
			global::System.Collections.Generic.Dictionary<string, global::System.Text.StringBuilder>.Enumerator enumerator = m_LogMap.GetEnumerator();
			string text = "";
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<string, global::System.Text.StringBuilder> current = enumerator.Current;
					global::System.Text.StringBuilder stringBuilder = current.Value.AppendLine();
					text += current.Value.ToString();
				}
				return text;
			}
			finally
			{
				enumerator.Dispose();
			}
		}
	}
}
