using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000A97 RID: 2711
	internal sealed class ArrayTypeInfo<ElementType> : TraceLoggingTypeInfo<ElementType[]>
	{
		// Token: 0x060062C3 RID: 25283 RVA: 0x00142208 File Offset: 0x00140408
		public ArrayTypeInfo(TraceLoggingTypeInfo<ElementType> elementInfo)
		{
			this.elementInfo = elementInfo;
		}

		// Token: 0x060062C4 RID: 25284 RVA: 0x00142217 File Offset: 0x00140417
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.BeginBufferedArray();
			this.elementInfo.WriteMetadata(collector, name, format);
			collector.EndBufferedArray();
		}

		// Token: 0x060062C5 RID: 25285 RVA: 0x00142234 File Offset: 0x00140434
		public override void WriteData(TraceLoggingDataCollector collector, ref ElementType[] value)
		{
			int num = collector.BeginBufferedArray();
			int num2 = 0;
			if (value != null)
			{
				num2 = value.Length;
				for (int i = 0; i < value.Length; i++)
				{
					this.elementInfo.WriteData(collector, ref value[i]);
				}
			}
			collector.EndBufferedArray(num, num2);
		}

		// Token: 0x060062C6 RID: 25286 RVA: 0x00142280 File Offset: 0x00140480
		public override object GetData(object value)
		{
			ElementType[] array = (ElementType[])value;
			object[] array2 = new object[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = this.elementInfo.GetData(array[i]);
			}
			return array2;
		}

		// Token: 0x04003133 RID: 12595
		private readonly TraceLoggingTypeInfo<ElementType> elementInfo;
	}
}
