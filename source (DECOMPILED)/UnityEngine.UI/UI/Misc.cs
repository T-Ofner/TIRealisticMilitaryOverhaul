using System;

namespace UnityEngine.UI
{
	// Token: 0x0200002D RID: 45
	internal static class Misc
	{
		// Token: 0x060002FE RID: 766 RVA: 0x0000FCA6 File Offset: 0x0000DEA6
		public static void Destroy(Object obj)
		{
			if (obj != null)
			{
				if (Application.isPlaying)
				{
					if (obj is GameObject)
					{
						(obj as GameObject).transform.parent = null;
					}
					Object.Destroy(obj);
					return;
				}
				Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000FCDE File Offset: 0x0000DEDE
		public static void DestroyImmediate(Object obj)
		{
			if (obj != null)
			{
				if (Application.isEditor)
				{
					Object.DestroyImmediate(obj);
					return;
				}
				Object.Destroy(obj);
			}
		}
	}
}
