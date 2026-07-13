using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200085A RID: 2138
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false, AllowMultiple = false)]
	public sealed class TypeForwardedFromAttribute : Attribute
	{
		// Token: 0x0600542D RID: 21549 RVA: 0x00002180 File Offset: 0x00000380
		private TypeForwardedFromAttribute()
		{
		}

		// Token: 0x0600542E RID: 21550 RVA: 0x001274A7 File Offset: 0x001256A7
		public TypeForwardedFromAttribute(string assemblyFullName)
		{
			if (string.IsNullOrEmpty(assemblyFullName))
			{
				throw new ArgumentNullException("assemblyFullName");
			}
			this.assemblyFullName = assemblyFullName;
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x0600542F RID: 21551 RVA: 0x001274C9 File Offset: 0x001256C9
		public string AssemblyFullName
		{
			get
			{
				return this.assemblyFullName;
			}
		}

		// Token: 0x04002BB1 RID: 11185
		private string assemblyFullName;
	}
}
