using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200008F RID: 143
public class TIFactionCondition_bAlienProxy : TIFactionCondition
{
	// Token: 0x060002EF RID: 751 RVA: 0x00011A9C File Offset: 0x0000FC9C
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x060002F0 RID: 752 RVA: 0x00011AA4 File Offset: 0x0000FCA4
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { GameStateManager.AlienProxy().GetDisplayName(GameControl.control.activePlayer) };
		}
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x00011AC6 File Offset: 0x0000FCC6
	public override bool PassesCondition(TIGameState state)
	{
		return GameStateManager.CampaignHasAlienProxy() && TICondition.PassesComparison(this.sign, state.ref_faction.IsAlienProxy, TIUtilities.GetBoolValue(this.strValue));
	}
}
