using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003A2 RID: 930
public class ExtendRadiatorsCommand : TIShipCommandTemplate
{
	// Token: 0x06001136 RID: 4406 RVA: 0x00055605 File Offset: 0x00053805
	public override int IconPosition()
	{
		return 8;
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x00055608 File Offset: 0x00053808
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return base.CommandVisibleToActor(ship) && ship.canIssueExtendRadiatorsCommand;
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x0005561B File Offset: 0x0005381B
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.canIssueExtendRadiatorsCommand && !ship.PartDestroyed(ship.radiatorModule);
	}

	// Token: 0x06001139 RID: 4409 RVA: 0x0005563F File Offset: 0x0005383F
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new ExtendRadiatorsAction(ship));
		base.OnExecuteCommand(ship);
	}
}
