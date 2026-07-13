using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200037C RID: 892
public interface IFleetCommandWithTarget
{
	// Token: 0x0600102C RID: 4140
	void InitiateTargeting(List<TISpaceShipState> ships);

	// Token: 0x0600102D RID: 4141
	void EndTargeting(TIFactionState faction);

	// Token: 0x0600102E RID: 4142
	Type GetTargetingMethod();

	// Token: 0x0600102F RID: 4143
	bool IncludeFriendlyTargets();

	// Token: 0x06001030 RID: 4144
	bool OnlyFriendlyTargets();

	// Token: 0x06001031 RID: 4145
	void OnExecuteFleetCommand(List<TISpaceShipState> playerShips, CombatTargetableState target = null);
}
