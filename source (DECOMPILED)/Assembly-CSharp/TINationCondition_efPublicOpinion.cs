using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x02000058 RID: 88
public class TINationCondition_efPublicOpinion : TINationCondition_Numeric_NoSymbol
{
	// Token: 0x1700003A RID: 58
	// (get) Token: 0x0600025A RID: 602 RVA: 0x000108F6 File Offset: 0x0000EAF6
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(2)
			{
				TemplateManager.Find<TIFactionIdeologyTemplate>(this.strIdx, false).ideologyStrPublicOpinion,
				base.GetNumericComparisonString(false)
			};
		}
	}

	// Token: 0x0600025B RID: 603 RVA: 0x00010924 File Offset: 0x0000EB24
	public override bool PassesCondition(TIGameState state)
	{
		FactionIdeology factionIdeology = this.strIdx.ToEnum(FactionIdeology.None);
		if (state.ref_nation != null)
		{
			if ((from x in GameStateManager.ActiveIdeologies()
				select x.ideology).Contains(factionIdeology))
			{
				return TICondition.PassesComparison(this.sign, state.ref_nation.GetPublicOpinionOfFaction(factionIdeology), TIUtilities.GetFloatValue(this.strValue));
			}
		}
		return false;
	}
}
