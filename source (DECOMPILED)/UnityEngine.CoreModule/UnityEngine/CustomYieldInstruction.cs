using System;
using System.Collections;

namespace UnityEngine
{
	// Token: 0x020001E3 RID: 483
	public abstract class CustomYieldInstruction : IEnumerator
	{
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001519 RID: 5401
		public abstract bool keepWaiting { get; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600151A RID: 5402 RVA: 0x000221BC File Offset: 0x000203BC
		public object Current
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x000221D0 File Offset: 0x000203D0
		public bool MoveNext()
		{
			return this.keepWaiting;
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x00004097 File Offset: 0x00002297
		public virtual void Reset()
		{
		}
	}
}
