using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005B0 RID: 1456
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public abstract class SecurityAttribute : Attribute
	{
		// Token: 0x060040C3 RID: 16579 RVA: 0x000E6E83 File Offset: 0x000E5083
		protected SecurityAttribute(SecurityAction action)
		{
			this.Action = action;
		}

		// Token: 0x060040C4 RID: 16580
		public abstract IPermission CreatePermission();

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060040C5 RID: 16581 RVA: 0x000E6E92 File Offset: 0x000E5092
		// (set) Token: 0x060040C6 RID: 16582 RVA: 0x000E6E9A File Offset: 0x000E509A
		public bool Unrestricted
		{
			get
			{
				return this.m_Unrestricted;
			}
			set
			{
				this.m_Unrestricted = value;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x060040C7 RID: 16583 RVA: 0x000E6EA3 File Offset: 0x000E50A3
		// (set) Token: 0x060040C8 RID: 16584 RVA: 0x000E6EAB File Offset: 0x000E50AB
		public SecurityAction Action
		{
			get
			{
				return this.m_Action;
			}
			set
			{
				this.m_Action = value;
			}
		}

		// Token: 0x040020D7 RID: 8407
		private SecurityAction m_Action;

		// Token: 0x040020D8 RID: 8408
		private bool m_Unrestricted;
	}
}
