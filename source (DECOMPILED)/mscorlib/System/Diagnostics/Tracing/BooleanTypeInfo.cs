using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AB6 RID: 2742
	internal sealed class BooleanTypeInfo : TraceLoggingTypeInfo<bool>
	{
		// Token: 0x06006362 RID: 25442 RVA: 0x0014390C File Offset: 0x00141B0C
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddScalar(name, Statics.Format8(format, TraceLoggingDataType.Boolean8));
		}

		// Token: 0x06006363 RID: 25443 RVA: 0x00143920 File Offset: 0x00141B20
		public override void WriteData(TraceLoggingDataCollector collector, ref bool value)
		{
			collector.AddScalar(value);
		}
	}
}
