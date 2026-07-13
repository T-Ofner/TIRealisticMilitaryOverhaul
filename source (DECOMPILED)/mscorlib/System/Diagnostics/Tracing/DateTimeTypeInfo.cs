using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ADD RID: 2781
	internal sealed class DateTimeTypeInfo : TraceLoggingTypeInfo<DateTime>
	{
		// Token: 0x060063E0 RID: 25568 RVA: 0x00143E7D File Offset: 0x0014207D
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.MakeDataType(TraceLoggingDataType.FileTime, format));
		}

		// Token: 0x060063E1 RID: 25569 RVA: 0x00143E90 File Offset: 0x00142090
		public override void WriteData(TraceLoggingDataCollector collector, ref DateTime value)
		{
			long ticks = value.Ticks;
			collector.AddScalar((ticks < 504911232000000000L) ? 0L : (ticks - 504911232000000000L));
		}
	}
}
