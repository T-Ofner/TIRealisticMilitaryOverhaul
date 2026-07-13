using System;
using System.Collections;

namespace ModelShark
{
	// Token: 0x020004AE RID: 1198
	public static class WaitFor
	{
		// Token: 0x06001ADD RID: 6877 RVA: 0x00092214 File Offset: 0x00090414
		public static IEnumerator Frames(int frameCount)
		{
			while (frameCount > 0)
			{
				int num = frameCount;
				frameCount = num - 1;
				yield return null;
			}
			yield break;
		}
	}
}
