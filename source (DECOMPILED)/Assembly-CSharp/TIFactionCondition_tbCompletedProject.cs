using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020000A0 RID: 160
public class TIFactionCondition_tbCompletedProject : TIFactionCondition
{
	// Token: 0x1700005F RID: 95
	// (get) Token: 0x06000327 RID: 807 RVA: 0x0001215E File Offset: 0x0001035E
	public override List<string> descriptionParams
	{
		get
		{
			return new List<string>(1) { TIUtilities.GetTemplateValue<TIProjectTemplate>(this.strValue).displayName };
		}
	}

	// Token: 0x17000060 RID: 96
	// (get) Token: 0x06000328 RID: 808 RVA: 0x0001217C File Offset: 0x0001037C
	public override string symbolResource
	{
		get
		{
			return TemplateManager.global.projectsInlineSpritePath;
		}
	}

	// Token: 0x06000329 RID: 809 RVA: 0x00012188 File Offset: 0x00010388
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison<TIProjectTemplate>(this.sign, TIUtilities.GetTemplateValue<TIProjectTemplate>(this.strValue), state.ref_faction.completedProjects);
	}
}
