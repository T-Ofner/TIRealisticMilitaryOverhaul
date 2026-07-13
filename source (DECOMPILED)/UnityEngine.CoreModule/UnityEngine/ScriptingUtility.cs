using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001F3 RID: 499
	internal class ScriptingUtility
	{
		// Token: 0x060015BB RID: 5563 RVA: 0x00022E6C File Offset: 0x0002106C
		[RequiredByNativeCode]
		private static bool IsManagedCodeWorking()
		{
			ScriptingUtility.TestClass testClass = new ScriptingUtility.TestClass
			{
				value = 42
			};
			return testClass.value == 42;
		}

		// Token: 0x020001F4 RID: 500
		private struct TestClass
		{
			// Token: 0x04000764 RID: 1892
			public int value;
		}
	}
}
