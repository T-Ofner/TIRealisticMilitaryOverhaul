using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200009B RID: 155
public class TIFactionCondition_tbHasEffect : TIFactionCondition
{
	// Token: 0x06000319 RID: 793 RVA: 0x00011FB8 File Offset: 0x000101B8
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithValue();
	}

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x0600031A RID: 794 RVA: 0x00011FC0 File Offset: 0x000101C0
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetTemplateValue<TIEffectTemplate>(this.strIdx).displayName };
		}
	}

	// Token: 0x0600031B RID: 795 RVA: 0x00011FDE File Offset: 0x000101DE
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, TIEffectsState.CheckForEffectInAnyContext(state.ref_faction, TIUtilities.GetTemplateValue<TIEffectTemplate>(this.strIdx)), TIUtilities.GetBoolValue(this.strValue));
	}
}
