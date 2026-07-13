using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200039C RID: 924
public interface IShipCommand
{
	// Token: 0x060010FC RID: 4348
	string GetDisplayName();

	// Token: 0x060010FD RID: 4349
	string GetDescription(TISpaceShipState ship = null);

	// Token: 0x060010FE RID: 4350
	string GetTooltipText(TISpaceShipState ship = null);

	// Token: 0x060010FF RID: 4351
	int IconPosition();

	// Token: 0x06001100 RID: 4352
	string GetCommandIconImagePath_On();

	// Token: 0x06001101 RID: 4353
	string GetCommandIconImagePath_Off();

	// Token: 0x06001102 RID: 4354
	bool CommandVisibleToActor(TISpaceShipState ship);

	// Token: 0x06001103 RID: 4355
	bool ActorCanPerformCommand(TISpaceShipState ship);

	// Token: 0x06001104 RID: 4356
	void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null);

	// Token: 0x06001105 RID: 4357
	bool RequiresTarget();

	// Token: 0x06001106 RID: 4358
	TIResourcesCost GetResourcesCost(TISpaceShipState ship);

	// Token: 0x06001107 RID: 4359
	TIShipCommandTemplate GetTemplate();
}
