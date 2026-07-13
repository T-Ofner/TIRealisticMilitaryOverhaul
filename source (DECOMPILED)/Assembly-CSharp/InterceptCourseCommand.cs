using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x020003BD RID: 957
public class InterceptCourseCommand : TIShipManeuverCommandTemplate
{
	// Token: 0x060011C6 RID: 4550 RVA: 0x0005681E File Offset: 0x00054A1E
	public override int IconPosition()
	{
		return 14;
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x00056822 File Offset: 0x00054A22
	public override CombatManeuver Maneuver()
	{
		return CombatManeuver.InterceptCourse;
	}

	// Token: 0x060011C8 RID: 4552 RVA: 0x00056826 File Offset: 0x00054A26
	public override bool ActorCanPerformCommand(TISpaceShipState ship)
	{
		return base.ActorCanPerformCommand(ship) && ship.AvailableDeltaVForCombat_kps() > 0f && ship.CanRotateAndRoll() && ship.combatPrimaryTarget != null;
	}

	// Token: 0x060011C9 RID: 4553 RVA: 0x00056851 File Offset: 0x00054A51
	public override void OnCommandExecute(TISpaceShipState ship, CombatTargetableState target = null)
	{
		ship.activeCombatManeuvers.Clear();
		base.OnCommandExecute(ship, target);
	}
}
