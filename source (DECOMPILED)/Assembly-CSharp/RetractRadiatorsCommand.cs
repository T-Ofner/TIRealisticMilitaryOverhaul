using System;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003A3 RID: 931
public class RetractRadiatorsCommand : TIShipCommandTemplate
{
	// Token: 0x0600113B RID: 4411 RVA: 0x00055666 File Offset: 0x00053866
	public override int IconPosition()
	{
		return 8;
	}

	// Token: 0x0600113C RID: 4412 RVA: 0x00055669 File Offset: 0x00053869
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return base.CommandVisibleToActor(ship) && ship.canIssueRetractRadiatorsCommand;
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x0005567C File Offset: 0x0005387C
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.canIssueRetractRadiatorsCommand && !ship.PartDestroyed(ship.radiatorModule);
	}

	// Token: 0x0600113E RID: 4414 RVA: 0x000556A0 File Offset: 0x000538A0
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new RetractRadiatorsAction(ship));
		base.OnExecuteCommand(ship);
	}
}
