using System;
using System.IO;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000416 RID: 1046
	internal class PdbDebugException : IOException
	{
		// Token: 0x06001666 RID: 5734 RVA: 0x00045D11 File Offset: 0x00043F11
		internal PdbDebugException(string format, params object[] args)
			: base(string.Format(format, args))
		{
		}
	}
}
