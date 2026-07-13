using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007B7 RID: 1975
	public interface CombatTargetableState
	{
		// Token: 0x060044A6 RID: 17574
		TIGameState GetTargetableState();

		// Token: 0x060044A7 RID: 17575
		bool IsAlien();

		// Token: 0x060044A8 RID: 17576
		float ECMValue(TIFactionState attacker, TIHabState alliedHab);
	}
}
