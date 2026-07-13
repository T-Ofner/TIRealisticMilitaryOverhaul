using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x0200092A RID: 2346
	public class StaticFactionAIData
	{
		// Token: 0x06005999 RID: 22937 RVA: 0x002933F4 File Offset: 0x002915F4
		public StaticFactionAIData(TIFactionState faction, int index)
		{
			this.otherFactions = (from x in GameStateManager.AllFactions()
				where x != faction
				select x).ToList<TIFactionState>();
			this.enemyFactions = new List<TIFactionState>(this.otherFactions);
			if (faction.IsAlienFaction)
			{
				this.enemyFactions.Remove(GameStateManager.AlienProxy());
			}
			if (faction.IsAlienProxy)
			{
				this.enemyFactions.Remove(GameStateManager.AlienFaction());
			}
			this.enemyHumanFactions = this.enemyFactions.Where<TIFactionState>((TIFactionState x) => x.IsActiveHumanFaction).ToList<TIFactionState>();
			this.every3DaysOffset = index % 3;
			this.every4DaysOffset = index % 4;
			this.every7DaysOffset = index % 7;
			this.every14DaysOffset = index % 14;
			this.every14DaysOffsetLate = (15 - index) % 14;
			TIFactionState.LogAI(string.Concat(new string[]
			{
				"Setting ",
				faction.displayName,
				" timing idx ",
				index.ToString(),
				" ",
				this.every3DaysOffset.ToString(),
				"/3 ",
				this.every4DaysOffset.ToString(),
				"/4 ",
				this.every7DaysOffset.ToString(),
				"/7 ",
				this.every14DaysOffset.ToString(),
				"/14",
				this.every14DaysOffsetLate.ToString(),
				"/14"
			}), false);
		}

		// Token: 0x0400407C RID: 16508
		public readonly List<TIFactionState> otherFactions;

		// Token: 0x0400407D RID: 16509
		public readonly List<TIFactionState> enemyFactions;

		// Token: 0x0400407E RID: 16510
		public readonly List<TIFactionState> enemyHumanFactions;

		// Token: 0x0400407F RID: 16511
		public readonly int every3DaysOffset;

		// Token: 0x04004080 RID: 16512
		public readonly int every4DaysOffset;

		// Token: 0x04004081 RID: 16513
		public readonly int every7DaysOffset;

		// Token: 0x04004082 RID: 16514
		public readonly int every14DaysOffset;

		// Token: 0x04004083 RID: 16515
		public readonly int every14DaysOffsetLate;
	}
}
