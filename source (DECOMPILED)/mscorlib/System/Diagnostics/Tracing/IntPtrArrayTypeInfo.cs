using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ACD RID: 2765
	internal sealed class IntPtrArrayTypeInfo : TraceLoggingTypeInfo<IntPtr[]>
	{
		// Token: 0x060063A7 RID: 25511 RVA: 0x00143C9E File Offset: 0x00141E9E
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.FormatPtr(format, Statics.IntPtrType));
		}

		// Token: 0x060063A8 RID: 25512 RVA: 0x00143CB2 File Offset: 0x00141EB2
		public override void WriteData(TraceLoggingDataCollector collector, ref IntPtr[] value)
		{
			collector.AddArray(value);
		}
	}
}
