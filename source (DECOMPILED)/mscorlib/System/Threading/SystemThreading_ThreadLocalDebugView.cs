using System;
using System.Collections.Generic;

namespace System.Threading
{
	// Token: 0x02000468 RID: 1128
	internal sealed class SystemThreading_ThreadLocalDebugView<T>
	{
		// Token: 0x060035AD RID: 13741 RVA: 0x000C6E14 File Offset: 0x000C5014
		public SystemThreading_ThreadLocalDebugView(ThreadLocal<T> tlocal)
		{
			this.m_tlocal = tlocal;
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x060035AE RID: 13742 RVA: 0x000C6E23 File Offset: 0x000C5023
		public bool IsValueCreated
		{
			get
			{
				return this.m_tlocal.IsValueCreated;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x060035AF RID: 13743 RVA: 0x000C6E30 File Offset: 0x000C5030
		public T Value
		{
			get
			{
				return this.m_tlocal.ValueForDebugDisplay;
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x060035B0 RID: 13744 RVA: 0x000C6E3D File Offset: 0x000C503D
		public List<T> Values
		{
			get
			{
				return this.m_tlocal.ValuesForDebugDisplay;
			}
		}

		// Token: 0x04001CA1 RID: 7329
		private readonly ThreadLocal<T> m_tlocal;
	}
}
