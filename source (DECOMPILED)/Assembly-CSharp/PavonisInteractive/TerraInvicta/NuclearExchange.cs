using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200077B RID: 1915
	public struct NuclearExchange
	{
		// Token: 0x06003BE5 RID: 15333 RVA: 0x0016ADC4 File Offset: 0x00168FC4
		public NuclearExchange(TINationState attacker, TIRegionState target, TINationState enemyTargeted)
		{
			this.attacker = attacker;
			this.target = target;
			this.enemyTargeted = enemyTargeted;
		}

		// Token: 0x040025D6 RID: 9686
		public TINationState attacker;

		// Token: 0x040025D7 RID: 9687
		public TIRegionState target;

		// Token: 0x040025D8 RID: 9688
		public TINationState enemyTargeted;
	}
}
