using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001D2 RID: 466
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	[RequiredByNativeCode]
	public sealed class RequireComponent : Attribute
	{
		// Token: 0x060014C2 RID: 5314 RVA: 0x00021B2A File Offset: 0x0001FD2A
		public RequireComponent(Type requiredComponent)
		{
			this.m_Type0 = requiredComponent;
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x00021B3B File Offset: 0x0001FD3B
		public RequireComponent(Type requiredComponent, Type requiredComponent2)
		{
			this.m_Type0 = requiredComponent;
			this.m_Type1 = requiredComponent2;
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x00021B53 File Offset: 0x0001FD53
		public RequireComponent(Type requiredComponent, Type requiredComponent2, Type requiredComponent3)
		{
			this.m_Type0 = requiredComponent;
			this.m_Type1 = requiredComponent2;
			this.m_Type2 = requiredComponent3;
		}

		// Token: 0x04000742 RID: 1858
		public Type m_Type0;

		// Token: 0x04000743 RID: 1859
		public Type m_Type1;

		// Token: 0x04000744 RID: 1860
		public Type m_Type2;
	}
}
