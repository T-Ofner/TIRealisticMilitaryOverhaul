using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002D7 RID: 727
	[ComVisible(true)]
	public class AssemblyNameProxy : MarshalByRefObject
	{
		// Token: 0x0600204F RID: 8271 RVA: 0x0007E2E3 File Offset: 0x0007C4E3
		public AssemblyName GetAssemblyName(string assemblyFile)
		{
			return AssemblyName.GetAssemblyName(assemblyFile);
		}
	}
}
