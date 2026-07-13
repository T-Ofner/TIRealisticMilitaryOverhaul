using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002CA RID: 714
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyFileVersionAttribute : Attribute
	{
		// Token: 0x06002035 RID: 8245 RVA: 0x0007E1D1 File Offset: 0x0007C3D1
		public AssemblyFileVersionAttribute(string version)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this._version = version;
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06002036 RID: 8246 RVA: 0x0007E1EE File Offset: 0x0007C3EE
		public string Version
		{
			get
			{
				return this._version;
			}
		}

		// Token: 0x0400116D RID: 4461
		private string _version;
	}
}
