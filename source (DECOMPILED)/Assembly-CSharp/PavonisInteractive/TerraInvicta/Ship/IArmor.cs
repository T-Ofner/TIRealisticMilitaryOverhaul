using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x02000968 RID: 2408
	public interface IArmor
	{
		// Token: 0x06005BA6 RID: 23462
		Damage ApplyDamage(Damage damage);

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06005BA7 RID: 23463
		CombatShipController ShipController { get; }
	}
}
