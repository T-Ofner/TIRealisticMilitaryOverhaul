using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200008D RID: 141
public class TIFactionCondition_eIdeology : TIFactionCondition
{
	// Token: 0x060002E7 RID: 743 RVA: 0x0001195F File Offset: 0x0000FB5F
	public override string GetDescriptionPath()
	{
		return base.GetDescriptionPathWithSign();
	}

	// Token: 0x1700004C RID: 76
	// (get) Token: 0x060002E8 RID: 744 RVA: 0x00011968 File Offset: 0x0000FB68
	public override List<string> descriptionParams
	{
		get
		{
			TIFactionState factionByIdeology = TIFactionIdeologyTemplate.GetFactionByIdeology(this.strValue.ToEnum(FactionIdeology.None));
			if (factionByIdeology != null)
			{
				return new List<string>(1) { factionByIdeology.GetDisplayName(GameControl.control.activePlayer) };
			}
			FactionIdeology ideology = this.strValue.ToEnum(FactionIdeology.None);
			List<string> list = new List<string>(1);
			TIFactionIdeologyTemplate tifactionIdeologyTemplate = TemplateManager.IterateByClass<TIFactionIdeologyTemplate>(true).FirstOrDefault<TIFactionIdeologyTemplate>((TIFactionIdeologyTemplate x) => x.ideology == ideology);
			list.Add(((tifactionIdeologyTemplate != null) ? tifactionIdeologyTemplate.ideologyStrGeneric : null) ?? "ERROR");
			return list;
		}
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x000119FD File Offset: 0x0000FBFD
	public override bool PassesCondition(TIGameState state)
	{
		return state.ref_faction != null && TICondition.PassesComparison(this.sign, (int)this.strValue.ToEnum(FactionIdeology.None), (int)state.ref_faction.ideology.ideology);
	}
}
