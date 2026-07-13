using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Tasks;

// Token: 0x0200017F RID: 383
public class TIHabSchematicTemplate : TIDataTemplate
{
	// Token: 0x170000DD RID: 221
	// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0001B0A7 File Offset: 0x000192A7
	public IEnumerable<ArchetypeDecision.HabModuleArchetype> DecisionArchetypes
	{
		get
		{
			return this.decisions.Select<string, ArchetypeDecision.HabModuleArchetype>((string x) => ArchetypeDecision.Archetypes.FirstOrDefault<ArchetypeDecision.HabModuleArchetype>((ArchetypeDecision.HabModuleArchetype y) => x == y.ToString()));
		}
	}

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0001B0D4 File Offset: 0x000192D4
	public HabSchematic HabSchematic
	{
		get
		{
			return new HabSchematic(this.DecisionArchetypes.Select<ArchetypeDecision.HabModuleArchetype, HabSchematicDecision>(delegate(ArchetypeDecision.HabModuleArchetype x)
			{
				if (x == ArchetypeDecision.HabModuleArchetype.None)
				{
					return new WildCardDecision();
				}
				return new ScoreDecision(x);
			}), this, this.preferences.Normalized().Scaled(this.relativeValue));
		}
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x0001B127 File Offset: 0x00019327
	public bool AvailableToFaction(TIFactionState faction)
	{
		return this.factionDataName == null || this.factionDataName == "" || faction.template.dataName == this.factionDataName;
	}

	// Token: 0x040005F4 RID: 1524
	public List<string> decisions;

	// Token: 0x040005F5 RID: 1525
	public HabPreferences preferences;

	// Token: 0x040005F6 RID: 1526
	public string factionDataName;

	// Token: 0x040005F7 RID: 1527
	public float relativeValue = 1f;
}
