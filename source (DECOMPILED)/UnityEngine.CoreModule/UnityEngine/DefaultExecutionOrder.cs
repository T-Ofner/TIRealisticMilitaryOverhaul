using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001DA RID: 474
	[AttributeUsage(AttributeTargets.Class)]
	[UsedByNativeCode]
	public class DefaultExecutionOrder : Attribute
	{
		// Token: 0x060014D9 RID: 5337 RVA: 0x00021C95 File Offset: 0x0001FE95
		public DefaultExecutionOrder(int order)
		{
			this.m_Order = order;
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x00021CA8 File Offset: 0x0001FEA8
		public int order
		{
			get
			{
				return this.m_Order;
			}
		}

		// Token: 0x04000750 RID: 1872
		private int m_Order;
	}
}
