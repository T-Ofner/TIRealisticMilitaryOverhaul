using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008A4 RID: 2212
	[AttributeUsage(AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	[ComVisible(false)]
	public sealed class TypeIdentifierAttribute : Attribute
	{
		// Token: 0x060054DA RID: 21722 RVA: 0x00002180 File Offset: 0x00000380
		public TypeIdentifierAttribute()
		{
		}

		// Token: 0x060054DB RID: 21723 RVA: 0x0012864D File Offset: 0x0012684D
		public TypeIdentifierAttribute(string scope, string identifier)
		{
			this.Scope_ = scope;
			this.Identifier_ = identifier;
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x060054DC RID: 21724 RVA: 0x00128663 File Offset: 0x00126863
		public string Scope
		{
			get
			{
				return this.Scope_;
			}
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x060054DD RID: 21725 RVA: 0x0012866B File Offset: 0x0012686B
		public string Identifier
		{
			get
			{
				return this.Identifier_;
			}
		}

		// Token: 0x04002BF6 RID: 11254
		internal string Scope_;

		// Token: 0x04002BF7 RID: 11255
		internal string Identifier_;
	}
}
