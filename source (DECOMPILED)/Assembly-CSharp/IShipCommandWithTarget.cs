using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200039E RID: 926
public interface IShipCommandWithTarget
{
	// Token: 0x06001118 RID: 4376
	void InitiateTargeting(TISpaceShipState ship);

	// Token: 0x06001119 RID: 4377
	void EndTargeting(TIFactionState faction);

	// Token: 0x0600111A RID: 4378
	Type GetTargetingMethod();

	// Token: 0x0600111B RID: 4379
	bool IncludeFriendlyTargets();

	// Token: 0x0600111C RID: 4380
	bool OnlyFriendlyTargets();

	// Token: 0x0600111D RID: 4381
	void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target);
}
