using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000ACF RID: 2767
	internal sealed class CharArrayTypeInfo : TraceLoggingTypeInfo<char[]>
	{
		// Token: 0x060063AD RID: 25517 RVA: 0x00143CEA File Offset: 0x00141EEA
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.AddArray(name, Statics.Format16(format, TraceLoggingDataType.Char16));
		}

		// Token: 0x060063AE RID: 25518 RVA: 0x00143CFE File Offset: 0x00141EFE
		public override void WriteData(TraceLoggingDataCollector collector, ref char[] value)
		{
			collector.AddArray(value);
		}
	}
}
