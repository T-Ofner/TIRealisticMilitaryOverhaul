using System;
using System.Runtime.InteropServices;

namespace System.Resources
{
	// Token: 0x020002B2 RID: 690
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	[ComVisible(true)]
	public sealed class SatelliteContractVersionAttribute : Attribute
	{
		// Token: 0x06001FAF RID: 8111 RVA: 0x0007CDD0 File Offset: 0x0007AFD0
		public SatelliteContractVersionAttribute(string version)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this._version = version;
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x0007CDED File Offset: 0x0007AFED
		public string Version
		{
			get
			{
				return this._version;
			}
		}

		// Token: 0x04001129 RID: 4393
		private string _version;
	}
}
