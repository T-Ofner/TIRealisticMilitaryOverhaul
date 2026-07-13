using System;

namespace System.Security
{
	// Token: 0x02000531 RID: 1329
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	public sealed class SecurityCriticalAttribute : Attribute
	{
		// Token: 0x06003C30 RID: 15408 RVA: 0x00002180 File Offset: 0x00000380
		public SecurityCriticalAttribute()
		{
		}

		// Token: 0x06003C31 RID: 15409 RVA: 0x000D922A File Offset: 0x000D742A
		public SecurityCriticalAttribute(SecurityCriticalScope scope)
		{
			this._val = scope;
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06003C32 RID: 15410 RVA: 0x000D9239 File Offset: 0x000D7439
		[Obsolete("SecurityCriticalScope is only used for .NET 2.0 transparency compatibility.")]
		public SecurityCriticalScope Scope
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04001F2F RID: 7983
		private SecurityCriticalScope _val;
	}
}
