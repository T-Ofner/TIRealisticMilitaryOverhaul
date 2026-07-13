using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Text;
using Microsoft.Reflection;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B13 RID: 2835
	internal class ManifestBuilder
	{
		// Token: 0x060065D4 RID: 26068 RVA: 0x0014E4E0 File Offset: 0x0014C6E0
		public ManifestBuilder(string providerName, Guid providerGuid, string dllName, ResourceManager resources, EventManifestOptions flags)
		{
			this.flags = flags;
			this.resources = resources;
			this.sb = new StringBuilder();
			this.events = new StringBuilder();
			this.templates = new StringBuilder();
			this.opcodeTab = new Dictionary<int, string>();
			this.stringTab = new Dictionary<string, string>();
			this.errors = new List<string>();
			this.perEventByteArrayArgIndices = new Dictionary<string, List<int>>();
			this.sb.AppendLine("<instrumentationManifest xmlns=\"http://schemas.microsoft.com/win/2004/08/events\">");
			this.sb.AppendLine(" <instrumentation xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:win=\"http://manifests.microsoft.com/win/2004/08/windows/events\">");
			this.sb.AppendLine("  <events xmlns=\"http://schemas.microsoft.com/win/2004/08/events\">");
			this.sb.Append("<provider name=\"").Append(providerName).Append("\" guid=\"{")
				.Append(providerGuid.ToString())
				.Append("}");
			if (dllName != null)
			{
				this.sb.Append("\" resourceFileName=\"").Append(dllName).Append("\" messageFileName=\"")
					.Append(dllName);
			}
			string text = providerName.Replace("-", "").Replace(".", "_");
			this.sb.Append("\" symbol=\"").Append(text);
			this.sb.Append("\">").AppendLine();
		}

		// Token: 0x060065D5 RID: 26069 RVA: 0x0014E638 File Offset: 0x0014C838
		public void AddOpcode(string name, int value)
		{
			if ((this.flags & EventManifestOptions.Strict) != EventManifestOptions.None)
			{
				if (value <= 10 || value >= 239)
				{
					this.ManifestError(Environment.GetResourceString("Opcode {0} has a value of {1} which is outside the legal range (11-238).", new object[] { name, value }), false);
				}
				string text;
				if (this.opcodeTab.TryGetValue(value, out text) && !name.Equals(text, StringComparison.Ordinal))
				{
					this.ManifestError(Environment.GetResourceString("Opcodes {0} and {1} are defined with the same value ({2}).", new object[] { name, text, value }), false);
				}
			}
			this.opcodeTab[value] = name;
		}

		// Token: 0x060065D6 RID: 26070 RVA: 0x0014E6D0 File Offset: 0x0014C8D0
		public void AddTask(string name, int value)
		{
			if ((this.flags & EventManifestOptions.Strict) != EventManifestOptions.None)
			{
				if (value <= 0 || value >= 65535)
				{
					this.ManifestError(Environment.GetResourceString("Task {0} has a value of {1} which is outside the legal range (1-65535).", new object[] { name, value }), false);
				}
				string text;
				if (this.taskTab != null && this.taskTab.TryGetValue(value, out text) && !name.Equals(text, StringComparison.Ordinal))
				{
					this.ManifestError(Environment.GetResourceString("Tasks {0} and {1} are defined with the same value ({2}).", new object[] { name, text, value }), false);
				}
			}
			if (this.taskTab == null)
			{
				this.taskTab = new Dictionary<int, string>();
			}
			this.taskTab[value] = name;
		}

		// Token: 0x060065D7 RID: 26071 RVA: 0x0014E784 File Offset: 0x0014C984
		public void AddKeyword(string name, ulong value)
		{
			if ((value & (value - 1UL)) != 0UL)
			{
				this.ManifestError(Environment.GetResourceString("Value {0} for keyword {1} needs to be a power of 2.", new object[]
				{
					"0x" + value.ToString("x", CultureInfo.CurrentCulture),
					name
				}), true);
			}
			if ((this.flags & EventManifestOptions.Strict) != EventManifestOptions.None)
			{
				if (value >= 17592186044416UL && !name.StartsWith("Session", StringComparison.Ordinal))
				{
					this.ManifestError(Environment.GetResourceString("Keyword {0} has a value of {1} which is outside the legal range (0-0x0000080000000000).", new object[]
					{
						name,
						"0x" + value.ToString("x", CultureInfo.CurrentCulture)
					}), false);
				}
				string text;
				if (this.keywordTab != null && this.keywordTab.TryGetValue(value, out text) && !name.Equals(text, StringComparison.Ordinal))
				{
					this.ManifestError(Environment.GetResourceString("Keywords {0} and {1} are defined with the same value ({2}).", new object[]
					{
						name,
						text,
						"0x" + value.ToString("x", CultureInfo.CurrentCulture)
					}), false);
				}
			}
			if (this.keywordTab == null)
			{
				this.keywordTab = new Dictionary<ulong, string>();
			}
			this.keywordTab[value] = name;
		}

		// Token: 0x060065D8 RID: 26072 RVA: 0x0014E8B4 File Offset: 0x0014CAB4
		public void StartEvent(string eventName, EventAttribute eventAttribute)
		{
			this.eventName = eventName;
			this.numParams = 0;
			this.byteArrArgIndices = null;
			this.events.Append("  <event").Append(" value=\"").Append(eventAttribute.EventId)
				.Append("\"")
				.Append(" version=\"")
				.Append(eventAttribute.Version)
				.Append("\"")
				.Append(" level=\"")
				.Append(ManifestBuilder.GetLevelName(eventAttribute.Level))
				.Append("\"")
				.Append(" symbol=\"")
				.Append(eventName)
				.Append("\"");
			this.WriteMessageAttrib(this.events, "event", eventName, eventAttribute.Message);
			if (eventAttribute.Keywords != EventKeywords.None)
			{
				this.events.Append(" keywords=\"").Append(this.GetKeywords((ulong)eventAttribute.Keywords, eventName)).Append("\"");
			}
			if (eventAttribute.Opcode != EventOpcode.Info)
			{
				this.events.Append(" opcode=\"").Append(this.GetOpcodeName(eventAttribute.Opcode, eventName)).Append("\"");
			}
			if (eventAttribute.Task != EventTask.None)
			{
				this.events.Append(" task=\"").Append(this.GetTaskName(eventAttribute.Task, eventName)).Append("\"");
			}
		}

		// Token: 0x060065D9 RID: 26073 RVA: 0x0014EA1C File Offset: 0x0014CC1C
		public void AddEventParameter(Type type, string name)
		{
			if (this.numParams == 0)
			{
				this.templates.Append("  <template tid=\"").Append(this.eventName).Append("Args\">")
					.AppendLine();
			}
			if (type == typeof(byte[]))
			{
				if (this.byteArrArgIndices == null)
				{
					this.byteArrArgIndices = new List<int>(4);
				}
				this.byteArrArgIndices.Add(this.numParams);
				this.numParams++;
				this.templates.Append("   <data name=\"").Append(name).Append("Size\" inType=\"win:UInt32\"/>")
					.AppendLine();
			}
			this.numParams++;
			this.templates.Append("   <data name=\"").Append(name).Append("\" inType=\"")
				.Append(this.GetTypeName(type))
				.Append("\"");
			if ((type.IsArray || type.IsPointer) && type.GetElementType() == typeof(byte))
			{
				this.templates.Append(" length=\"").Append(name).Append("Size\"");
			}
			if (type.IsEnum() && Enum.GetUnderlyingType(type) != typeof(ulong) && Enum.GetUnderlyingType(type) != typeof(long))
			{
				this.templates.Append(" map=\"").Append(type.Name).Append("\"");
				if (this.mapsTab == null)
				{
					this.mapsTab = new Dictionary<string, Type>();
				}
				if (!this.mapsTab.ContainsKey(type.Name))
				{
					this.mapsTab.Add(type.Name, type);
				}
			}
			this.templates.Append("/>").AppendLine();
		}

		// Token: 0x060065DA RID: 26074 RVA: 0x0014EC04 File Offset: 0x0014CE04
		public void EndEvent()
		{
			if (this.numParams > 0)
			{
				this.templates.Append("  </template>").AppendLine();
				this.events.Append(" template=\"").Append(this.eventName).Append("Args\"");
			}
			this.events.Append("/>").AppendLine();
			if (this.byteArrArgIndices != null)
			{
				this.perEventByteArrayArgIndices[this.eventName] = this.byteArrArgIndices;
			}
			string text;
			if (this.stringTab.TryGetValue("event_" + this.eventName, out text))
			{
				text = this.TranslateToManifestConvention(text, this.eventName);
				this.stringTab["event_" + this.eventName] = text;
			}
			this.eventName = null;
			this.numParams = 0;
			this.byteArrArgIndices = null;
		}

		// Token: 0x060065DB RID: 26075 RVA: 0x0014ECEC File Offset: 0x0014CEEC
		public byte[] CreateManifest()
		{
			string text = this.CreateManifestString();
			return Encoding.UTF8.GetBytes(text);
		}

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x060065DC RID: 26076 RVA: 0x0014ED0B File Offset: 0x0014CF0B
		public IList<string> Errors
		{
			get
			{
				return this.errors;
			}
		}

		// Token: 0x060065DD RID: 26077 RVA: 0x0014ED13 File Offset: 0x0014CF13
		public void ManifestError(string msg, bool runtimeCritical = false)
		{
			if ((this.flags & EventManifestOptions.Strict) != EventManifestOptions.None)
			{
				this.errors.Add(msg);
				return;
			}
			if (runtimeCritical)
			{
				throw new ArgumentException(msg);
			}
		}

		// Token: 0x060065DE RID: 26078 RVA: 0x0014ED38 File Offset: 0x0014CF38
		private string CreateManifestString()
		{
			if (this.taskTab != null)
			{
				this.sb.Append(" <tasks>").AppendLine();
				List<int> list = new List<int>(this.taskTab.Keys);
				list.Sort();
				foreach (int num in list)
				{
					this.sb.Append("  <task");
					this.WriteNameAndMessageAttribs(this.sb, "task", this.taskTab[num]);
					this.sb.Append(" value=\"").Append(num).Append("\"/>")
						.AppendLine();
				}
				this.sb.Append(" </tasks>").AppendLine();
			}
			if (this.mapsTab != null)
			{
				this.sb.Append(" <maps>").AppendLine();
				foreach (Type type in this.mapsTab.Values)
				{
					bool flag = EventSource.GetCustomAttributeHelper(type, typeof(FlagsAttribute), this.flags) != null;
					string text = (flag ? "bitMap" : "valueMap");
					this.sb.Append("  <").Append(text).Append(" name=\"")
						.Append(type.Name)
						.Append("\">")
						.AppendLine();
					foreach (FieldInfo fieldInfo in type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public))
					{
						object rawConstantValue = fieldInfo.GetRawConstantValue();
						if (rawConstantValue != null)
						{
							long num2;
							if (rawConstantValue is int)
							{
								num2 = (long)((int)rawConstantValue);
							}
							else
							{
								if (!(rawConstantValue is long))
								{
									goto IL_0253;
								}
								num2 = (long)rawConstantValue;
							}
							if (!flag || ((num2 & (num2 - 1L)) == 0L && num2 != 0L))
							{
								this.sb.Append("   <map value=\"0x").Append(num2.ToString("x", CultureInfo.InvariantCulture)).Append("\"");
								this.WriteMessageAttrib(this.sb, "map", type.Name + "." + fieldInfo.Name, fieldInfo.Name);
								this.sb.Append("/>").AppendLine();
							}
						}
						IL_0253:;
					}
					this.sb.Append("  </").Append(text).Append(">")
						.AppendLine();
				}
				this.sb.Append(" </maps>").AppendLine();
			}
			this.sb.Append(" <opcodes>").AppendLine();
			List<int> list2 = new List<int>(this.opcodeTab.Keys);
			list2.Sort();
			foreach (int num3 in list2)
			{
				this.sb.Append("  <opcode");
				this.WriteNameAndMessageAttribs(this.sb, "opcode", this.opcodeTab[num3]);
				this.sb.Append(" value=\"").Append(num3).Append("\"/>")
					.AppendLine();
			}
			this.sb.Append(" </opcodes>").AppendLine();
			if (this.keywordTab != null)
			{
				this.sb.Append(" <keywords>").AppendLine();
				List<ulong> list3 = new List<ulong>(this.keywordTab.Keys);
				list3.Sort();
				foreach (ulong num4 in list3)
				{
					this.sb.Append("  <keyword");
					this.WriteNameAndMessageAttribs(this.sb, "keyword", this.keywordTab[num4]);
					this.sb.Append(" mask=\"0x").Append(num4.ToString("x", CultureInfo.InvariantCulture)).Append("\"/>")
						.AppendLine();
				}
				this.sb.Append(" </keywords>").AppendLine();
			}
			this.sb.Append(" <events>").AppendLine();
			this.sb.Append(this.events);
			this.sb.Append(" </events>").AppendLine();
			this.sb.Append(" <templates>").AppendLine();
			if (this.templates.Length > 0)
			{
				this.sb.Append(this.templates);
			}
			else
			{
				this.sb.Append("    <template tid=\"_empty\"></template>").AppendLine();
			}
			this.sb.Append(" </templates>").AppendLine();
			this.sb.Append("</provider>").AppendLine();
			this.sb.Append("</events>").AppendLine();
			this.sb.Append("</instrumentation>").AppendLine();
			this.sb.Append("<localization>").AppendLine();
			List<CultureInfo> list4;
			if (this.resources != null && (this.flags & EventManifestOptions.AllCultures) != EventManifestOptions.None)
			{
				list4 = ManifestBuilder.GetSupportedCultures(this.resources);
			}
			else
			{
				list4 = new List<CultureInfo>();
				list4.Add(CultureInfo.CurrentUICulture);
			}
			string[] array = new string[this.stringTab.Keys.Count];
			this.stringTab.Keys.CopyTo(array, 0);
			ArraySortHelper<string>.IntrospectiveSort(array, 0, array.Length, new Comparison<string>(Comparer<string>.Default.Compare));
			foreach (CultureInfo cultureInfo in list4)
			{
				this.sb.Append(" <resources culture=\"").Append(cultureInfo.Name).Append("\">")
					.AppendLine();
				this.sb.Append("  <stringTable>").AppendLine();
				foreach (string text2 in array)
				{
					string localizedMessage = this.GetLocalizedMessage(text2, cultureInfo, true);
					this.sb.Append("   <string id=\"").Append(text2).Append("\" value=\"")
						.Append(localizedMessage)
						.Append("\"/>")
						.AppendLine();
				}
				this.sb.Append("  </stringTable>").AppendLine();
				this.sb.Append(" </resources>").AppendLine();
			}
			this.sb.Append("</localization>").AppendLine();
			this.sb.AppendLine("</instrumentationManifest>");
			return this.sb.ToString();
		}

		// Token: 0x060065DF RID: 26079 RVA: 0x0014F4C4 File Offset: 0x0014D6C4
		private void WriteNameAndMessageAttribs(StringBuilder stringBuilder, string elementName, string name)
		{
			stringBuilder.Append(" name=\"").Append(name).Append("\"");
			this.WriteMessageAttrib(this.sb, elementName, name, name);
		}

		// Token: 0x060065E0 RID: 26080 RVA: 0x0014F4F4 File Offset: 0x0014D6F4
		private void WriteMessageAttrib(StringBuilder stringBuilder, string elementName, string name, string value)
		{
			string text = elementName + "_" + name;
			if (this.resources != null)
			{
				string @string = this.resources.GetString(text, CultureInfo.InvariantCulture);
				if (@string != null)
				{
					value = @string;
				}
			}
			if (value == null)
			{
				return;
			}
			stringBuilder.Append(" message=\"$(string.").Append(text).Append(")\"");
			string text2;
			if (this.stringTab.TryGetValue(text, out text2) && !text2.Equals(value))
			{
				this.ManifestError(Environment.GetResourceString("Multiple definitions for string \"{0}\".", new object[] { text }), true);
				return;
			}
			this.stringTab[text] = value;
		}

		// Token: 0x060065E1 RID: 26081 RVA: 0x0014F594 File Offset: 0x0014D794
		internal string GetLocalizedMessage(string key, CultureInfo ci, bool etwFormat)
		{
			string text = null;
			if (this.resources != null)
			{
				string @string = this.resources.GetString(key, ci);
				if (@string != null)
				{
					text = @string;
					if (etwFormat && key.StartsWith("event_"))
					{
						string text2 = key.Substring("event_".Length);
						text = this.TranslateToManifestConvention(text, text2);
					}
				}
			}
			if (etwFormat && text == null)
			{
				this.stringTab.TryGetValue(key, out text);
			}
			return text;
		}

		// Token: 0x060065E2 RID: 26082 RVA: 0x0014F600 File Offset: 0x0014D800
		private static List<CultureInfo> GetSupportedCultures(ResourceManager resources)
		{
			List<CultureInfo> list = new List<CultureInfo>();
			foreach (CultureInfo cultureInfo in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
			{
				if (resources.GetResourceSet(cultureInfo, true, false) != null)
				{
					list.Add(cultureInfo);
				}
			}
			if (!list.Contains(CultureInfo.CurrentUICulture))
			{
				list.Insert(0, CultureInfo.CurrentUICulture);
			}
			return list;
		}

		// Token: 0x060065E3 RID: 26083 RVA: 0x0014F658 File Offset: 0x0014D858
		private static string GetLevelName(EventLevel level)
		{
			return ((level >= (EventLevel)16) ? "" : "win:") + level.ToString();
		}

		// Token: 0x060065E4 RID: 26084 RVA: 0x0014F680 File Offset: 0x0014D880
		private string GetTaskName(EventTask task, string eventName)
		{
			if (task == EventTask.None)
			{
				return "";
			}
			if (this.taskTab == null)
			{
				this.taskTab = new Dictionary<int, string>();
			}
			string text;
			if (!this.taskTab.TryGetValue((int)task, out text))
			{
				this.taskTab[(int)task] = eventName;
				text = eventName;
			}
			return text;
		}

		// Token: 0x060065E5 RID: 26085 RVA: 0x0014F6CC File Offset: 0x0014D8CC
		private string GetOpcodeName(EventOpcode opcode, string eventName)
		{
			switch (opcode)
			{
			case EventOpcode.Info:
				return "win:Info";
			case EventOpcode.Start:
				return "win:Start";
			case EventOpcode.Stop:
				return "win:Stop";
			case EventOpcode.DataCollectionStart:
				return "win:DC_Start";
			case EventOpcode.DataCollectionStop:
				return "win:DC_Stop";
			case EventOpcode.Extension:
				return "win:Extension";
			case EventOpcode.Reply:
				return "win:Reply";
			case EventOpcode.Resume:
				return "win:Resume";
			case EventOpcode.Suspend:
				return "win:Suspend";
			case EventOpcode.Send:
				return "win:Send";
			default:
				if (opcode != EventOpcode.Receive)
				{
					string text;
					if (this.opcodeTab == null || !this.opcodeTab.TryGetValue((int)opcode, out text))
					{
						this.ManifestError(Environment.GetResourceString("Use of undefined opcode value {0} for event {1}.", new object[] { opcode, eventName }), true);
						text = null;
					}
					return text;
				}
				return "win:Receive";
			}
		}

		// Token: 0x060065E6 RID: 26086 RVA: 0x0014F794 File Offset: 0x0014D994
		private string GetKeywords(ulong keywords, string eventName)
		{
			string text = "";
			for (ulong num = 1UL; num != 0UL; num <<= 1)
			{
				if ((keywords & num) != 0UL)
				{
					string text2 = null;
					if ((this.keywordTab == null || !this.keywordTab.TryGetValue(num, out text2)) && num >= 281474976710656UL)
					{
						text2 = string.Empty;
					}
					if (text2 == null)
					{
						this.ManifestError(Environment.GetResourceString("Use of undefined keyword value {0} for event {1}.", new object[]
						{
							"0x" + num.ToString("x", CultureInfo.CurrentCulture),
							eventName
						}), true);
						text2 = string.Empty;
					}
					if (text.Length != 0 && text2.Length != 0)
					{
						text += " ";
					}
					text += text2;
				}
			}
			return text;
		}

		// Token: 0x060065E7 RID: 26087 RVA: 0x0014F854 File Offset: 0x0014DA54
		private string GetTypeName(Type type)
		{
			if (type.IsEnum())
			{
				FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				return this.GetTypeName(fields[0].FieldType).Replace("win:Int", "win:UInt");
			}
			switch (type.GetTypeCode())
			{
			case TypeCode.Boolean:
				return "win:Boolean";
			case TypeCode.Char:
			case TypeCode.UInt16:
				return "win:UInt16";
			case TypeCode.SByte:
				return "win:Int8";
			case TypeCode.Byte:
				return "win:UInt8";
			case TypeCode.Int16:
				return "win:Int16";
			case TypeCode.Int32:
				return "win:Int32";
			case TypeCode.UInt32:
				return "win:UInt32";
			case TypeCode.Int64:
				return "win:Int64";
			case TypeCode.UInt64:
				return "win:UInt64";
			case TypeCode.Single:
				return "win:Float";
			case TypeCode.Double:
				return "win:Double";
			case TypeCode.DateTime:
				return "win:FILETIME";
			case TypeCode.String:
				return "win:UnicodeString";
			}
			if (type == typeof(Guid))
			{
				return "win:GUID";
			}
			if (type == typeof(IntPtr))
			{
				return "win:Pointer";
			}
			if ((type.IsArray || type.IsPointer) && type.GetElementType() == typeof(byte))
			{
				return "win:Binary";
			}
			this.ManifestError(Environment.GetResourceString("Unsupported type {0} in event source.", new object[] { type.Name }), true);
			return string.Empty;
		}

		// Token: 0x060065E8 RID: 26088 RVA: 0x0014F9B1 File Offset: 0x0014DBB1
		private static void UpdateStringBuilder(ref StringBuilder stringBuilder, string eventMessage, int startIndex, int count)
		{
			if (stringBuilder == null)
			{
				stringBuilder = new StringBuilder();
			}
			stringBuilder.Append(eventMessage, startIndex, count);
		}

		// Token: 0x060065E9 RID: 26089 RVA: 0x0014F9CC File Offset: 0x0014DBCC
		private string TranslateToManifestConvention(string eventMessage, string evtName)
		{
			ManifestBuilder.<>c__DisplayClass22_0 CS$<>8__locals1 = new ManifestBuilder.<>c__DisplayClass22_0();
			CS$<>8__locals1.eventMessage = eventMessage;
			CS$<>8__locals1.stringBuilder = null;
			CS$<>8__locals1.writtenSoFar = 0;
			int i = 0;
			while (i < CS$<>8__locals1.eventMessage.Length)
			{
				int num4;
				if (CS$<>8__locals1.eventMessage[i] == '%')
				{
					ManifestBuilder.UpdateStringBuilder(ref CS$<>8__locals1.stringBuilder, CS$<>8__locals1.eventMessage, CS$<>8__locals1.writtenSoFar, i - CS$<>8__locals1.writtenSoFar);
					CS$<>8__locals1.stringBuilder.Append("%%");
					int num = i;
					i = num + 1;
					CS$<>8__locals1.writtenSoFar = i;
				}
				else if (i < CS$<>8__locals1.eventMessage.Length - 1 && ((CS$<>8__locals1.eventMessage[i] == '{' && CS$<>8__locals1.eventMessage[i + 1] == '{') || (CS$<>8__locals1.eventMessage[i] == '}' && CS$<>8__locals1.eventMessage[i + 1] == '}')))
				{
					ManifestBuilder.UpdateStringBuilder(ref CS$<>8__locals1.stringBuilder, CS$<>8__locals1.eventMessage, CS$<>8__locals1.writtenSoFar, i - CS$<>8__locals1.writtenSoFar);
					CS$<>8__locals1.stringBuilder.Append(CS$<>8__locals1.eventMessage[i]);
					int num = i;
					i = num + 1;
					num = i;
					i = num + 1;
					CS$<>8__locals1.writtenSoFar = i;
				}
				else if (CS$<>8__locals1.eventMessage[i] == '{')
				{
					int j = i;
					int num = i;
					i = num + 1;
					int num2 = 0;
					while (i < CS$<>8__locals1.eventMessage.Length && char.IsDigit(CS$<>8__locals1.eventMessage[i]))
					{
						num2 = num2 * 10 + (int)CS$<>8__locals1.eventMessage[i] - 48;
						num = i;
						i = num + 1;
					}
					if (i < CS$<>8__locals1.eventMessage.Length && CS$<>8__locals1.eventMessage[i] == '}')
					{
						num = i;
						i = num + 1;
						ManifestBuilder.UpdateStringBuilder(ref CS$<>8__locals1.stringBuilder, CS$<>8__locals1.eventMessage, CS$<>8__locals1.writtenSoFar, j - CS$<>8__locals1.writtenSoFar);
						int num3 = this.TranslateIndexToManifestConvention(num2, evtName);
						CS$<>8__locals1.stringBuilder.Append('%').Append(num3);
						if (i < CS$<>8__locals1.eventMessage.Length && CS$<>8__locals1.eventMessage[i] == '!')
						{
							num = i;
							i = num + 1;
							CS$<>8__locals1.stringBuilder.Append("%!");
						}
						CS$<>8__locals1.writtenSoFar = i;
					}
					else
					{
						this.ManifestError(Environment.GetResourceString("Event {0} specifies an illegal or unsupported formatting message (\"{1}\").", new object[] { evtName, CS$<>8__locals1.eventMessage }), false);
					}
				}
				else if ((num4 = "&<>'\"\r\n\t".IndexOf(CS$<>8__locals1.eventMessage[i])) >= 0)
				{
					string[] array = new string[] { "&amp;", "&lt;", "&gt;", "&apos;", "&quot;", "%r", "%n", "%t" };
					delegate(char ch, string escape)
					{
						ManifestBuilder.UpdateStringBuilder(ref CS$<>8__locals1.stringBuilder, CS$<>8__locals1.eventMessage, CS$<>8__locals1.writtenSoFar, i - CS$<>8__locals1.writtenSoFar);
						int i2 = i;
						i = i2 + 1;
						CS$<>8__locals1.stringBuilder.Append(escape);
						CS$<>8__locals1.writtenSoFar = i;
					}(CS$<>8__locals1.eventMessage[i], array[num4]);
				}
				else
				{
					int num = i;
					i = num + 1;
				}
			}
			if (CS$<>8__locals1.stringBuilder == null)
			{
				return CS$<>8__locals1.eventMessage;
			}
			ManifestBuilder.UpdateStringBuilder(ref CS$<>8__locals1.stringBuilder, CS$<>8__locals1.eventMessage, CS$<>8__locals1.writtenSoFar, i - CS$<>8__locals1.writtenSoFar);
			return CS$<>8__locals1.stringBuilder.ToString();
		}

		// Token: 0x060065EA RID: 26090 RVA: 0x0014FEC4 File Offset: 0x0014E0C4
		private int TranslateIndexToManifestConvention(int idx, string evtName)
		{
			List<int> list;
			if (this.perEventByteArrayArgIndices.TryGetValue(evtName, out list))
			{
				foreach (int num in list)
				{
					if (idx < num)
					{
						break;
					}
					idx++;
				}
			}
			return idx + 1;
		}

		// Token: 0x040032BE RID: 12990
		private Dictionary<int, string> opcodeTab;

		// Token: 0x040032BF RID: 12991
		private Dictionary<int, string> taskTab;

		// Token: 0x040032C0 RID: 12992
		private Dictionary<ulong, string> keywordTab;

		// Token: 0x040032C1 RID: 12993
		private Dictionary<string, Type> mapsTab;

		// Token: 0x040032C2 RID: 12994
		private Dictionary<string, string> stringTab;

		// Token: 0x040032C3 RID: 12995
		private StringBuilder sb;

		// Token: 0x040032C4 RID: 12996
		private StringBuilder events;

		// Token: 0x040032C5 RID: 12997
		private StringBuilder templates;

		// Token: 0x040032C6 RID: 12998
		private ResourceManager resources;

		// Token: 0x040032C7 RID: 12999
		private EventManifestOptions flags;

		// Token: 0x040032C8 RID: 13000
		private IList<string> errors;

		// Token: 0x040032C9 RID: 13001
		private Dictionary<string, List<int>> perEventByteArrayArgIndices;

		// Token: 0x040032CA RID: 13002
		private string eventName;

		// Token: 0x040032CB RID: 13003
		private int numParams;

		// Token: 0x040032CC RID: 13004
		private List<int> byteArrArgIndices;
	}
}
