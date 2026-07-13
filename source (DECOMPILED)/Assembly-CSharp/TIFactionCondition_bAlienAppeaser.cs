using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000090 RID: 144
public class TIFactionCondition_bAlienAppeaser : TIFactionCondition
{
	// Token: 0x060002F3 RID: 755 RVA: 0x00011AFA File Offset: 0x0000FCFA
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x060002F4 RID: 756 RVA: 0x00011B02 File Offset: 0x0000FD02
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { GameStateManager.AlienAppeaser().GetDisplayName(GameControl.control.activePlayer) };
		}
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x00011B24 File Offset: 0x0000FD24
	public override bool PassesCondition(TIGameState state)
	{
		return GameStateManager.CampaignHasAlienAppeaser() && TICondition.PassesComparison(this.sign, state.ref_faction.isAlienAppeaser, TIUtilities.GetBoolValue(this.strValue));
	}
}
