using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ADF RID: 2783
	internal sealed class TimeSpanTypeInfo : TraceLoggingTypeInfo<TimeSpan>
	{
		// Token: 0x060063E6 RID: 25574 RVA: 0x00143F49 File Offset: 0x00142149
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.MakeDataType(TraceLoggingDataType.Int64, format));
		}

		// Token: 0x060063E7 RID: 25575 RVA: 0x00143F5A File Offset: 0x0014215A
		public override void WriteData(TraceLoggingDataCollector collector, ref TimeSpan value)
		{
			collector.AddScalar(value.Ticks);
		}
	}
}
