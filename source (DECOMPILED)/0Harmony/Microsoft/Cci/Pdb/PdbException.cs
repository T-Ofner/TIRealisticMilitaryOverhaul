using System;
using System.IO;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000417 RID: 1047
	internal class PdbException : IOException
	{
		// Token: 0x06001667 RID: 5735 RVA: 0x00045D11 File Offset: 0x00043F11
		internal PdbException(string format, params object[] args)
			: base(string.Format(format, args))
		{
		}
	}
}
