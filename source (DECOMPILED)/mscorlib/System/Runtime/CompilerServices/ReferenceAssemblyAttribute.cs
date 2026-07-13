using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200084F RID: 2127
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	[Serializable]
	public sealed class ReferenceAssemblyAttribute : Attribute
	{
		// Token: 0x06005400 RID: 21504 RVA: 0x00002180 File Offset: 0x00000380
		public ReferenceAssemblyAttribute()
		{
		}

		// Token: 0x06005401 RID: 21505 RVA: 0x0012712C File Offset: 0x0012532C
		public ReferenceAssemblyAttribute(string description)
		{
			this._description = description;
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06005402 RID: 21506 RVA: 0x0012713B File Offset: 0x0012533B
		public string Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x04002BA3 RID: 11171
		private string _description;
	}
}
