using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000673 RID: 1651
	public class OrbitSelectedEvent : GameEvent
	{
		// Token: 0x0600286E RID: 10350 RVA: 0x000D9867 File Offset: 0x000D7A67
		public OrbitSelectedEvent(TIOrbitState orbit)
		{
			this.orbit = orbit;
		}

		// Token: 0x04001E6C RID: 7788
		public TIOrbitState orbit;
	}
}
