using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008C6 RID: 2246
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Method, AllowMultiple = false)]
	[ComVisible(false)]
	public sealed class DefaultDllImportSearchPathsAttribute : Attribute
	{
		// Token: 0x06005519 RID: 21785 RVA: 0x00128958 File Offset: 0x00126B58
		public DefaultDllImportSearchPathsAttribute(DllImportSearchPath paths)
		{
			this._paths = paths;
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x0600551A RID: 21786 RVA: 0x00128967 File Offset: 0x00126B67
		public DllImportSearchPath Paths
		{
			get
			{
				return this._paths;
			}
		}

		// Token: 0x04002C9B RID: 11419
		internal DllImportSearchPath _paths;
	}
}
