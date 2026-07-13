using System;

namespace System
{
	// Token: 0x020001FC RID: 508
	internal struct RuntimeMethodHandleInternal
	{
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060017C1 RID: 6081 RVA: 0x0005D014 File Offset: 0x0005B214
		internal static RuntimeMethodHandleInternal EmptyHandle
		{
			get
			{
				return default(RuntimeMethodHandleInternal);
			}
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x0005D02A File Offset: 0x0005B22A
		internal bool IsNullHandle()
		{
			return this.m_handle.IsNull();
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060017C3 RID: 6083 RVA: 0x0005D037 File Offset: 0x0005B237
		internal IntPtr Value
		{
			get
			{
				return this.m_handle;
			}
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x0005D03F File Offset: 0x0005B23F
		internal RuntimeMethodHandleInternal(IntPtr value)
		{
			this.m_handle = value;
		}

		// Token: 0x04000C58 RID: 3160
		internal IntPtr m_handle;
	}
}
