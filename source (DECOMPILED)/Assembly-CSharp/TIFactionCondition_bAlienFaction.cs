using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200008E RID: 142
public class TIFactionCondition_bAlienFaction : TIFactionCondition
{
	// Token: 0x060002EB RID: 747 RVA: 0x00011A3E File Offset: 0x0000FC3E
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x1700004D RID: 77
	// (get) Token: 0x060002EC RID: 748 RVA: 0x00011A46 File Offset: 0x0000FC46
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { GameStateManager.AlienFaction().GetDisplayName(GameControl.control.activePlayer) };
		}
	}

	// Token: 0x060002ED RID: 749 RVA: 0x00011A68 File Offset: 0x0000FC68
	public override bool PassesCondition(TIGameState state)
	{
		return GameStateManager.CampaignHasAlienFaction() && TICondition.PassesComparison(this.sign, state.ref_faction.IsAlienFaction, TIUtilities.GetBoolValue(this.strValue));
	}
}
