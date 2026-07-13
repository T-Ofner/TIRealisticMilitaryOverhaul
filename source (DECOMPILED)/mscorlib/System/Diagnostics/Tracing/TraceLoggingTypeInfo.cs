using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AEF RID: 2799
	internal abstract class TraceLoggingTypeInfo
	{
		// Token: 0x060064E3 RID: 25827 RVA: 0x0014AE23 File Offset: 0x00149023
		internal TraceLoggingTypeInfo(Type dataType)
		{
			if (dataType == null)
			{
				throw new ArgumentNullException("dataType");
			}
			this.name = dataType.Name;
			this.dataType = dataType;
		}

		// Token: 0x060064E4 RID: 25828 RVA: 0x0014AE60 File Offset: 0x00149060
		internal TraceLoggingTypeInfo(Type dataType, string name, EventLevel level, EventOpcode opcode, EventKeywords keywords, EventTags tags)
		{
			if (dataType == null)
			{
				throw new ArgumentNullException("dataType");
			}
			if (name == null)
			{
				throw new ArgumentNullException("eventName");
			}
			Statics.CheckName(name);
			this.name = name;
			this.keywords = keywords;
			this.level = level;
			this.opcode = opcode;
			this.tags = tags;
			this.dataType = dataType;
		}

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x060064E5 RID: 25829 RVA: 0x0014AED6 File Offset: 0x001490D6
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x060064E6 RID: 25830 RVA: 0x0014AEDE File Offset: 0x001490DE
		public EventLevel Level
		{
			get
			{
				return this.level;
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x060064E7 RID: 25831 RVA: 0x0014AEE6 File Offset: 0x001490E6
		public EventOpcode Opcode
		{
			get
			{
				return this.opcode;
			}
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x060064E8 RID: 25832 RVA: 0x0014AEEE File Offset: 0x001490EE
		public EventKeywords Keywords
		{
			get
			{
				return this.keywords;
			}
		}

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x060064E9 RID: 25833 RVA: 0x0014AEF6 File Offset: 0x001490F6
		public EventTags Tags
		{
			get
			{
				return this.tags;
			}
		}

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x060064EA RID: 25834 RVA: 0x0014AEFE File Offset: 0x001490FE
		internal Type DataType
		{
			get
			{
				return this.dataType;
			}
		}

		// Token: 0x060064EB RID: 25835
		public abstract void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format);

		// Token: 0x060064EC RID: 25836
		public abstract void WriteObjectData(TraceLoggingDataCollector collector, object value);

		// Token: 0x060064ED RID: 25837 RVA: 0x0000213D File Offset: 0x0000033D
		public virtual object GetData(object value)
		{
			return value;
		}

		// Token: 0x0400320A RID: 12810
		private readonly string name;

		// Token: 0x0400320B RID: 12811
		private readonly EventKeywords keywords;

		// Token: 0x0400320C RID: 12812
		private readonly EventLevel level = (EventLevel)(-1);

		// Token: 0x0400320D RID: 12813
		private readonly EventOpcode opcode = (EventOpcode)(-1);

		// Token: 0x0400320E RID: 12814
		private readonly EventTags tags;

		// Token: 0x0400320F RID: 12815
		private readonly Type dataType;
	}
}
