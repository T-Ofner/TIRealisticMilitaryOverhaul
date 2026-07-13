using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005AE RID: 1454
	public abstract class CombatantShipController : CombatantController
	{
		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06002781 RID: 10113
		// (set) Token: 0x06002782 RID: 10114
		public abstract TISpaceShipState ShipState { get; protected set; }

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06002783 RID: 10115
		// (set) Token: 0x06002784 RID: 10116
		public abstract ShipModelController ModelController { get; protected set; }

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06002785 RID: 10117 RVA: 0x000D7740 File Offset: 0x000D5940
		public override CombatTargetableState combatTargetableState
		{
			get
			{
				return this.ShipState;
			}
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x000D7748 File Offset: 0x000D5948
		public override float GetCrossSectionalArea_m2(float angle)
		{
			return this.ShipState.GetCrossSectionalArea_m2(angle);
		}
	}
}
