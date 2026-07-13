using System;
using System.Reflection;
using UnityEngine.Bindings;

namespace UnityEngine.TestTools
{
	// Token: 0x02000445 RID: 1093
	[NativeType(CodegenOptions.Custom, "ManagedCoveredSequencePoint", Header = "Runtime/Scripting/ScriptingCoverage.bindings.h")]
	public struct CoveredSequencePoint
	{
		// Token: 0x04000E6A RID: 3690
		public MethodBase method;

		// Token: 0x04000E6B RID: 3691
		public uint ilOffset;

		// Token: 0x04000E6C RID: 3692
		public uint hitCount;

		// Token: 0x04000E6D RID: 3693
		public string filename;

		// Token: 0x04000E6E RID: 3694
		public uint line;

		// Token: 0x04000E6F RID: 3695
		public uint column;
	}
}
