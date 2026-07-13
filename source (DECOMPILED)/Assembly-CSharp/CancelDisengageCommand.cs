using System;
using System.Text;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;

// Token: 0x020003A9 RID: 937
public class CancelDisengageCommand : TIShipCommandTemplate
{
	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x06001161 RID: 4449 RVA: 0x00055C74 File Offset: 0x00053E74
	public override bool TriggersManeuver
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x00055C77 File Offset: 0x00053E77
	public override int IconPosition()
	{
		return 10;
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x00055C7C File Offset: 0x00053E7C
	public override string GetDescription(TISpaceShipState ship = null)
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".description").ToString(), new object[]
		{
			2000f.ToString("N0"),
			30f.ToString("N0")
		});
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x00055CDD File Offset: 0x00053EDD
	public override bool CommandVisibleToActor(TISpaceShipState ship)
	{
		return !ship.combatAIControl && !ship.ShipDestroyed() && ship.disengageFromCombat;
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x00055CF7 File Offset: 0x00053EF7
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return !ship.ShipDestroyed() && ship.disengageFromCombat;
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x00055D09 File Offset: 0x00053F09
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.faction.playerControl.StartAction(new SetDisengageStatus(ship, false));
		base.OnExecuteCommand(ship);
	}

	// Token: 0x0400105F RID: 4191
	public const float combatDurationTillAllowed_min = 30f;

	// Token: 0x04001060 RID: 4192
	public const float minDistanceToTrigger_km = 2000f;
}
