using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000389 RID: 905
public abstract class TIFleetManeuverCommandTemplate : TIFleetCommandTemplate
{
	// Token: 0x0600107B RID: 4219 RVA: 0x0005486D File Offset: 0x00052A6D
	public override string GetTooltipText(bool isGroupCommand)
	{
		return new StringBuilder(this.GetDisplayName(false)).AppendLine().AppendLine(this.GetDescription(false)).ToString();
	}

	// Token: 0x0600107C RID: 4220
	public abstract CombatManeuver Maneuver();

	// Token: 0x0600107D RID: 4221 RVA: 0x00054891 File Offset: 0x00052A91
	public override bool CommandVisibleToPlayer(List<TISpaceShipState> playerShips)
	{
		return playerShips.Any<TISpaceShipState>((TISpaceShipState x) => !x.combatAIControl && x.CanPerformShipCommands());
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x000548B8 File Offset: 0x00052AB8
	public override string CommandIconImagePath()
	{
		return new StringBuilder("ui_spacecombat/ICO_").Append(base.GetType().Name.Remove(0, 5)).ToString();
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x000548E0 File Offset: 0x00052AE0
	public override string GetCommandIconImagePath_On()
	{
		return this.GetCommandIconImagePath_Off();
	}

	// Token: 0x0400105B RID: 4187
	public static readonly List<CombatManeuver> exclusiveManeuvers = new List<CombatManeuver>
	{
		CombatManeuver.Padlock,
		CombatManeuver.AllStop,
		CombatManeuver.MatchVelocity,
		CombatManeuver.DefensiveManuevers
	};
}
