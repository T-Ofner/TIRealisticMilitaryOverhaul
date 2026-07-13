using System;
using System.Diagnostics;
using UnityEngine.Scripting;

namespace Unity.Profiling
{
	// Token: 0x0200003D RID: 61
	[UsedByNativeCode]
	[DebuggerDisplay("Value = {Value}; Count = {Count}")]
	public struct ProfilerRecorderSample
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00002860 File Offset: 0x00000A60
		public long Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00002868 File Offset: 0x00000A68
		public long Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x040000F7 RID: 247
		private long value;

		// Token: 0x040000F8 RID: 248
		private long count;

		// Token: 0x040000F9 RID: 249
		private long refValue;
	}
}
