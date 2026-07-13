using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200037A RID: 890
public interface IFleetCommand
{
	// Token: 0x06001011 RID: 4113
	string GetDisplayName(bool isGroupCommand = false);

	// Token: 0x06001012 RID: 4114
	string GetDescription(bool isGroupCommand = false);

	// Token: 0x06001013 RID: 4115
	string GetTooltipText(bool isGroupCommand = false);

	// Token: 0x06001014 RID: 4116
	int IconPosition();

	// Token: 0x06001015 RID: 4117
	string GetCommandIconImagePath_On();

	// Token: 0x06001016 RID: 4118
	string GetCommandIconImagePath_Off();

	// Token: 0x06001017 RID: 4119
	bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips);

	// Token: 0x06001018 RID: 4120
	bool PlayerCanIssueCommand(List<TISpaceShipState> playerShips);

	// Token: 0x06001019 RID: 4121
	List<TISpaceShipState> GetEligibleShips(List<TISpaceShipState> playerShips);

	// Token: 0x0600101A RID: 4122
	void OnExecuteFleetCommand(List<TISpaceShipState> playerShips, CombatTargetableState target = null);

	// Token: 0x0600101B RID: 4123
	bool RequiresTarget();

	// Token: 0x0600101C RID: 4124
	TIFleetCommandTemplate GetTemplate();
}
