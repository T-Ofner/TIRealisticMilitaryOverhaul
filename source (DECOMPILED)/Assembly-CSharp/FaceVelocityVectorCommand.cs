using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003C2 RID: 962
public class FaceVelocityVectorCommand : TIShipManeuverCommandTemplate
{
	// Token: 0x060011E9 RID: 4585 RVA: 0x00056A98 File Offset: 0x00054C98
	public override int IconPosition()
	{
		return 19;
	}

	// Token: 0x060011EA RID: 4586 RVA: 0x00056A9C File Offset: 0x00054C9C
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.FaceVelocityVector;
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x00056AA0 File Offset: 0x00054CA0
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.AvailableDeltaVForCombat_kps() > 0f && ship.CanRotateAndRoll() && !ship.activeCombatManeuvers.Contains(this.Maneuver());
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x00056AD6 File Offset: 0x00054CD6
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.activeCombatManeuvers.Clear();
		base.OnCommandExecute(ship, target);
	}
}
