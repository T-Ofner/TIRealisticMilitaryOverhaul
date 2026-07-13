using System;

namespace UnityEngine
{
	// Token: 0x0200020C RID: 524
	public sealed class WaitUntil : CustomYieldInstruction
	{
		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600164E RID: 5710 RVA: 0x00024400 File Offset: 0x00022600
		public override bool keepWaiting
		{
			get
			{
				return !this.m_Predicate();
			}
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00024420 File Offset: 0x00022620
		public WaitUntil(Func<bool> predicate)
		{
			this.m_Predicate = predicate;
		}

		// Token: 0x04000797 RID: 1943
		private Func<bool> m_Predicate;
	}
}
