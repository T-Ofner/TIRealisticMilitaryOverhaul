using System;
using System.Threading;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AB4 RID: 2740
	internal class SimpleEventTypes<T> : TraceLoggingEventTypes
	{
		// Token: 0x0600635B RID: 25435 RVA: 0x0014389A File Offset: 0x00141A9A
		private SimpleEventTypes(TraceLoggingTypeInfo<T> typeInfo)
			: base(typeInfo.Name, typeInfo.Tags, new TraceLoggingTypeInfo[] { typeInfo })
		{
			this.typeInfo = typeInfo;
		}

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x0600635C RID: 25436 RVA: 0x001438BF File Offset: 0x00141ABF
		public static SimpleEventTypes<T> Instance
		{
			get
			{
				return SimpleEventTypes<T>.instance ?? SimpleEventTypes<T>.InitInstance();
			}
		}

		// Token: 0x0600635D RID: 25437 RVA: 0x001438D0 File Offset: 0x00141AD0
		private static SimpleEventTypes<T> InitInstance()
		{
			SimpleEventTypes<T> simpleEventTypes = new SimpleEventTypes<T>(TraceLoggingTypeInfo<T>.Instance);
			Interlocked.CompareExchange<SimpleEventTypes<T>>(ref SimpleEventTypes<T>.instance, simpleEventTypes, null);
			return SimpleEventTypes<T>.instance;
		}

		// Token: 0x04003188 RID: 12680
		private static SimpleEventTypes<T> instance;

		// Token: 0x04003189 RID: 12681
		internal readonly TraceLoggingTypeInfo<T> typeInfo;
	}
}
