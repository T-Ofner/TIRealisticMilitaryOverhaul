using System;

namespace System.Runtime.Versioning
{
	// Token: 0x020006C5 RID: 1733
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
	public sealed class TargetFrameworkAttribute : Attribute
	{
		// Token: 0x0600498F RID: 18831 RVA: 0x00108291 File Offset: 0x00106491
		public TargetFrameworkAttribute(string frameworkName)
		{
			if (frameworkName == null)
			{
				throw new ArgumentNullException("frameworkName");
			}
			this._frameworkName = frameworkName;
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06004990 RID: 18832 RVA: 0x001082AE File Offset: 0x001064AE
		public string FrameworkName
		{
			get
			{
				return this._frameworkName;
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06004991 RID: 18833 RVA: 0x001082B6 File Offset: 0x001064B6
		// (set) Token: 0x06004992 RID: 18834 RVA: 0x001082BE File Offset: 0x001064BE
		public string FrameworkDisplayName
		{
			get
			{
				return this._frameworkDisplayName;
			}
			set
			{
				this._frameworkDisplayName = value;
			}
		}

		// Token: 0x0400269E RID: 9886
		private string _frameworkName;

		// Token: 0x0400269F RID: 9887
		private string _frameworkDisplayName;
	}
}
