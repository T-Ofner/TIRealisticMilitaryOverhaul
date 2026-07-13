using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001DF RID: 479
	internal static class ClassLibraryInitializer
	{
		// Token: 0x060014E1 RID: 5345 RVA: 0x00021CC0 File Offset: 0x0001FEC0
		[RequiredByNativeCode]
		private static void Init()
		{
			UnityLogWriter.Init();
		}
	}
}
