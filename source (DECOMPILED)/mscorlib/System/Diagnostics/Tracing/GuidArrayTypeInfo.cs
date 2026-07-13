using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ADC RID: 2780
	internal sealed class GuidArrayTypeInfo : TraceLoggingTypeInfo<Guid[]>
	{
		// Token: 0x060063DD RID: 25565 RVA: 0x00143E5A File Offset: 0x0014205A
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.MakeDataType(TraceLoggingDataType.Guid, format));
		}

		// Token: 0x060063DE RID: 25566 RVA: 0x00143E6B File Offset: 0x0014206B
		public override void WriteData(TraceLoggingDataCollector collector, ref Guid[] value)
		{
			collector.AddArray(value);
		}
	}
}
