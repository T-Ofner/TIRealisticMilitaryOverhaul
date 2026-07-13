using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002F7 RID: 759
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
	[ComVisible(true)]
	public sealed class ObfuscateAssemblyAttribute : Attribute
	{
		// Token: 0x060020F2 RID: 8434 RVA: 0x0007EFEE File Offset: 0x0007D1EE
		public ObfuscateAssemblyAttribute(bool assemblyIsPrivate)
		{
			this.m_assemblyIsPrivate = assemblyIsPrivate;
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060020F3 RID: 8435 RVA: 0x0007F004 File Offset: 0x0007D204
		public bool AssemblyIsPrivate
		{
			get
			{
				return this.m_assemblyIsPrivate;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060020F4 RID: 8436 RVA: 0x0007F00C File Offset: 0x0007D20C
		// (set) Token: 0x060020F5 RID: 8437 RVA: 0x0007F014 File Offset: 0x0007D214
		public bool StripAfterObfuscation
		{
			get
			{
				return this.m_strip;
			}
			set
			{
				this.m_strip = value;
			}
		}

		// Token: 0x0400128E RID: 4750
		private bool m_assemblyIsPrivate;

		// Token: 0x0400128F RID: 4751
		private bool m_strip = true;
	}
}
