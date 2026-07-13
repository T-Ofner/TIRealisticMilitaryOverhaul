using System;
using System.Collections.Generic;
using System.Threading;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AF0 RID: 2800
	internal abstract class TraceLoggingTypeInfo<DataType> : TraceLoggingTypeInfo
	{
		// Token: 0x060064EE RID: 25838 RVA: 0x0014AF06 File Offset: 0x00149106
		protected TraceLoggingTypeInfo()
			: base(typeof(DataType))
		{
		}

		// Token: 0x060064EF RID: 25839 RVA: 0x0014AF18 File Offset: 0x00149118
		protected TraceLoggingTypeInfo(string name, EventLevel level, EventOpcode opcode, EventKeywords keywords, EventTags tags)
			: base(typeof(DataType), name, level, opcode, keywords, tags)
		{
		}

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x060064F0 RID: 25840 RVA: 0x0014AF31 File Offset: 0x00149131
		public static TraceLoggingTypeInfo<DataType> Instance
		{
			get
			{
				return TraceLoggingTypeInfo<DataType>.instance ?? TraceLoggingTypeInfo<DataType>.InitInstance();
			}
		}

		// Token: 0x060064F1 RID: 25841
		public abstract void WriteData(TraceLoggingDataCollector collector, ref DataType value);

		// Token: 0x060064F2 RID: 25842 RVA: 0x0014AF44 File Offset: 0x00149144
		public override void WriteObjectData(TraceLoggingDataCollector collector, object value)
		{
			DataType dataType = ((value == null) ? default(DataType) : ((DataType)((object)value)));
			this.WriteData(collector, ref dataType);
		}

		// Token: 0x060064F3 RID: 25843 RVA: 0x0014AF70 File Offset: 0x00149170
		internal static TraceLoggingTypeInfo<DataType> GetInstance(List<Type> recursionCheck)
		{
			if (TraceLoggingTypeInfo<DataType>.instance == null)
			{
				int count = recursionCheck.Count;
				TraceLoggingTypeInfo<DataType> traceLoggingTypeInfo = Statics.CreateDefaultTypeInfo<DataType>(recursionCheck);
				Interlocked.CompareExchange<TraceLoggingTypeInfo<DataType>>(ref TraceLoggingTypeInfo<DataType>.instance, traceLoggingTypeInfo, null);
				recursionCheck.RemoveRange(count, recursionCheck.Count - count);
			}
			return TraceLoggingTypeInfo<DataType>.instance;
		}

		// Token: 0x060064F4 RID: 25844 RVA: 0x0014AFB3 File Offset: 0x001491B3
		private static TraceLoggingTypeInfo<DataType> InitInstance()
		{
			return TraceLoggingTypeInfo<DataType>.GetInstance(new List<Type>());
		}

		// Token: 0x04003210 RID: 12816
		private static TraceLoggingTypeInfo<DataType> instance;
	}
}
