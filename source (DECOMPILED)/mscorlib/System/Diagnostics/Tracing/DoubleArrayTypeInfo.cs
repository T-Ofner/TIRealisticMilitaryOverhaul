using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AD0 RID: 2768
	internal sealed class DoubleArrayTypeInfo : TraceLoggingTypeInfo<double[]>
	{
		// Token: 0x060063B0 RID: 25520 RVA: 0x00143D10 File Offset: 0x00141F10
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format64(format, TraceLoggingDataType.Double));
		}

		// Token: 0x060063B1 RID: 25521 RVA: 0x00143D21 File Offset: 0x00141F21
		public override void WriteData(TraceLoggingDataCollector collector, ref double[] value)
		{
			collector.AddArray(value);
		}
	}
}
