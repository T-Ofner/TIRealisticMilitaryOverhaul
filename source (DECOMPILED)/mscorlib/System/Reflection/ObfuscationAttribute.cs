using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002F8 RID: 760
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.Delegate, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	public sealed class ObfuscationAttribute : Attribute
	{
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060020F7 RID: 8439 RVA: 0x0007F045 File Offset: 0x0007D245
		// (set) Token: 0x060020F8 RID: 8440 RVA: 0x0007F04D File Offset: 0x0007D24D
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

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060020F9 RID: 8441 RVA: 0x0007F056 File Offset: 0x0007D256
		// (set) Token: 0x060020FA RID: 8442 RVA: 0x0007F05E File Offset: 0x0007D25E
		public bool Exclude
		{
			get
			{
				return this.m_exclude;
			}
			set
			{
				this.m_exclude = value;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060020FB RID: 8443 RVA: 0x0007F067 File Offset: 0x0007D267
		// (set) Token: 0x060020FC RID: 8444 RVA: 0x0007F06F File Offset: 0x0007D26F
		public bool ApplyToMembers
		{
			get
			{
				return this.m_applyToMembers;
			}
			set
			{
				this.m_applyToMembers = value;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060020FD RID: 8445 RVA: 0x0007F078 File Offset: 0x0007D278
		// (set) Token: 0x060020FE RID: 8446 RVA: 0x0007F080 File Offset: 0x0007D280
		public string Feature
		{
			get
			{
				return this.m_feature;
			}
			set
			{
				this.m_feature = value;
			}
		}

		// Token: 0x04001290 RID: 4752
		private bool m_strip = true;

		// Token: 0x04001291 RID: 4753
		private bool m_exclude = true;

		// Token: 0x04001292 RID: 4754
		private bool m_applyToMembers = true;

		// Token: 0x04001293 RID: 4755
		private string m_feature = "all";
	}
}
