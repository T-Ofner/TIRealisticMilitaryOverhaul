using System;
using System.Diagnostics;

namespace System.Collections
{
	// Token: 0x020009D6 RID: 2518
	[DebuggerDisplay("{value}", Name = "[{key}]", Type = "")]
	internal class KeyValuePairs
	{
		// Token: 0x06005D11 RID: 23825 RVA: 0x00133792 File Offset: 0x00131992
		public KeyValuePairs(object key, object value)
		{
			this.value = value;
			this.key = key;
		}

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x06005D12 RID: 23826 RVA: 0x001337A8 File Offset: 0x001319A8
		public object Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x06005D13 RID: 23827 RVA: 0x001337B0 File Offset: 0x001319B0
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x04002F69 RID: 12137
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private object key;

		// Token: 0x04002F6A RID: 12138
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private object value;
	}
}
