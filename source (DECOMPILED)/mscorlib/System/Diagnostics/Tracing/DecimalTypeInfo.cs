using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AE0 RID: 2784
	internal sealed class DecimalTypeInfo : TraceLoggingTypeInfo<decimal>
	{
		// Token: 0x060063E9 RID: 25577 RVA: 0x00143F70 File Offset: 0x00142170
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.MakeDataType(TraceLoggingDataType.Double, format));
		}

		// Token: 0x060063EA RID: 25578 RVA: 0x00143F81 File Offset: 0x00142181
		public override void WriteData(TraceLoggingDataCollector collector, ref decimal value)
		{
			collector.AddScalar((double)value);
		}
	}
}
