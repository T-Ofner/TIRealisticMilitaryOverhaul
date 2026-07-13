using System;
using UnityEngine;

namespace DG.Tweening
{
	// Token: 0x0200053E RID: 1342
	public static class DOTweenAnimationExtensions
	{
		// Token: 0x0600226F RID: 8815 RVA: 0x000B2C4E File Offset: 0x000B0E4E
		public static bool IsSameOrSubclassOf<T>(this Component t)
		{
			return t is T;
		}
	}
}
