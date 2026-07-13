using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200087B RID: 2171
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
	public sealed class InternalsVisibleToAttribute : Attribute
	{
		// Token: 0x06005464 RID: 21604 RVA: 0x0012796E File Offset: 0x00125B6E
		public InternalsVisibleToAttribute(string assemblyName)
		{
			this._assemblyName = assemblyName;
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06005465 RID: 21605 RVA: 0x00127984 File Offset: 0x00125B84
		public string AssemblyName
		{
			get
			{
				return this._assemblyName;
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06005466 RID: 21606 RVA: 0x0012798C File Offset: 0x00125B8C
		// (set) Token: 0x06005467 RID: 21607 RVA: 0x00127994 File Offset: 0x00125B94
		public bool AllInternalsVisible
		{
			get
			{
				return this._allInternalsVisible;
			}
			set
			{
				this._allInternalsVisible = value;
			}
		}

		// Token: 0x04002BC4 RID: 11204
		private string _assemblyName;

		// Token: 0x04002BC5 RID: 11205
		private bool _allInternalsVisible = true;
	}
}
