using System;
using System.Collections.Generic;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000A9F RID: 2719
	internal sealed class EnumerableTypeInfo<IterableType, ElementType> : TraceLoggingTypeInfo<IterableType> where IterableType : IEnumerable<ElementType>
	{
		// Token: 0x060062E5 RID: 25317 RVA: 0x001428B9 File Offset: 0x00140AB9
		public EnumerableTypeInfo(TraceLoggingTypeInfo<ElementType> elementInfo)
		{
			this.elementInfo = elementInfo;
		}

		// Token: 0x060062E6 RID: 25318 RVA: 0x001428C8 File Offset: 0x00140AC8
		public override void WriteMetadata(TraceLoggingMetadataCollector collector, string name, EventFieldFormat format)
		{
			collector.BeginBufferedArray();
			this.elementInfo.WriteMetadata(collector, name, format);
			collector.EndBufferedArray();
		}

		// Token: 0x060062E7 RID: 25319 RVA: 0x001428E4 File Offset: 0x00140AE4
		public override void WriteData(TraceLoggingDataCollector collector, ref IterableType value)
		{
			int num = collector.BeginBufferedArray();
			int num2 = 0;
			if (value != null)
			{
				foreach (ElementType elementType in value)
				{
					this.elementInfo.WriteData(collector, ref elementType);
					num2++;
				}
			}
			collector.EndBufferedArray(num, num2);
		}

		// Token: 0x060062E8 RID: 25320 RVA: 0x0014295C File Offset: 0x00140B5C
		public override object GetData(object value)
		{
			IterableType iterableType = (IterableType)((object)value);
			List<object> list = new List<object>();
			foreach (ElementType elementType in iterableType)
			{
				list.Add(this.elementInfo.GetData(elementType));
			}
			return list.ToArray();
		}

		// Token: 0x04003143 RID: 12611
		private readonly TraceLoggingTypeInfo<ElementType> elementInfo;
	}
}
