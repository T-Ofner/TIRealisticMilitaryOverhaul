using System;
using System.Collections.Generic;
using System.Linq;
using FullSerializer;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x0200093A RID: 2362
	internal class ScoreDecision : ScoreDecisionBase
	{
		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06005A33 RID: 23091 RVA: 0x002A87BC File Offset: 0x002A69BC
		public IEnumerable<HabSchematicDecision> Decisions
		{
			get
			{
				return this.decisions;
			}
		}

		// Token: 0x06005A34 RID: 23092 RVA: 0x002A87C4 File Offset: 0x002A69C4
		public override IEnumerable<TIHabModuleTemplate> GetChoices(TIFactionState faction, TIGameState location, HabSchematicOrder order)
		{
			return this.decisions.SelectMany<HabSchematicDecision, TIHabModuleTemplate>((HabSchematicDecision x) => x.Decide(faction, location, order));
		}

		// Token: 0x06005A35 RID: 23093 RVA: 0x002A8803 File Offset: 0x002A6A03
		public ScoreDecision(IEnumerable<HabSchematicDecision> decisions)
		{
			this.decisions = decisions.ToList<HabSchematicDecision>();
		}

		// Token: 0x06005A36 RID: 23094 RVA: 0x002A8817 File Offset: 0x002A6A17
		public ScoreDecision(params HabSchematicDecision[] decisions)
		{
			this.decisions = decisions.ToList<HabSchematicDecision>();
		}

		// Token: 0x06005A37 RID: 23095 RVA: 0x002A882B File Offset: 0x002A6A2B
		public ScoreDecision(params ArchetypeDecision.HabModuleArchetype[] archetypes)
		{
			this.decisions = archetypes.Select<ArchetypeDecision.HabModuleArchetype, HabSchematicDecision>((ArchetypeDecision.HabModuleArchetype x) => new ArchetypeDecision(x, true)).ToList<HabSchematicDecision>();
		}

		// Token: 0x06005A38 RID: 23096 RVA: 0x002A8863 File Offset: 0x002A6A63
		public ScoreDecision(ArchetypeDecision.HabModuleArchetype archetype)
		{
			this.decisions = Enumerable.Empty<HabSchematicDecision>().Append(new ArchetypeDecision(archetype, true)).ToList<HabSchematicDecision>();
		}

		// Token: 0x040040BD RID: 16573
		[fsProperty]
		private List<HabSchematicDecision> decisions;
	}
}
