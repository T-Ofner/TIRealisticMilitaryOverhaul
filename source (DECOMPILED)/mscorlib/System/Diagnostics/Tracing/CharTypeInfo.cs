using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AC3 RID: 2755
	internal sealed class CharTypeInfo : TraceLoggingTypeInfo<char>
	{
		// Token: 0x06006389 RID: 25481 RVA: 0x00143AD6 File Offset: 0x00141CD6
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format16(format, TraceLoggingDataType.Char16));
		}

		// Token: 0x0600638A RID: 25482 RVA: 0x00143AEA File Offset: 0x00141CEA
		public override void WriteData(TraceLoggingDataCollector collector, ref char value)
		{
			collector.AddScalar(value);
		}
	}
}
