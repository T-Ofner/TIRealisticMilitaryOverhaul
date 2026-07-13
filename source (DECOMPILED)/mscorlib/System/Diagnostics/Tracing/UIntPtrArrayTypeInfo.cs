using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ACE RID: 2766
	internal sealed class UIntPtrArrayTypeInfo : TraceLoggingTypeInfo<UIntPtr[]>
	{
		// Token: 0x060063AA RID: 25514 RVA: 0x00143CC4 File Offset: 0x00141EC4
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.FormatPtr(format, Statics.UIntPtrType));
		}

		// Token: 0x060063AB RID: 25515 RVA: 0x00143CD8 File Offset: 0x00141ED8
		public override void WriteData(TraceLoggingDataCollector collector, ref UIntPtr[] value)
		{
			collector.AddArray(value);
		}
	}
}
