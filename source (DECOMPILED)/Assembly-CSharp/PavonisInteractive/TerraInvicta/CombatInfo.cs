using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007AA RID: 1962
	public class CombatInfo
	{
		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x060042D0 RID: 17104 RVA: 0x001B0600 File Offset: 0x001AE800
		public IEnumerable<TIFactionState> factions
		{
			get
			{
				IEnumerable<TIFactionState> enumerable = this.ships.Select<TISpaceShipState, TIFactionState>((TISpaceShipState x) => x.faction);
				TIHabState tihabState = this.hab;
				return (from x in enumerable.Append((tihabState != null) ? tihabState.faction : null)
					where x != null
					select x).Distinct<TIFactionState>();
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x060042D1 RID: 17105 RVA: 0x001B0677 File Offset: 0x001AE877
		public TIFactionState factionA
		{
			get
			{
				return this.factions.First<TIFactionState>();
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x060042D2 RID: 17106 RVA: 0x001B0684 File Offset: 0x001AE884
		public TIFactionState factionB
		{
			get
			{
				return this.factions.First<TIFactionState>((TIFactionState x) => x != this.factionA);
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x060042D3 RID: 17107 RVA: 0x001B06A0 File Offset: 0x001AE8A0
		public IEnumerable<TISpaceFleetState> fleets
		{
			get
			{
				return (from x in this.ships
					select x.fleet into x
					where x != null
					select x).Distinct<TISpaceFleetState>();
			}
		}

		// Token: 0x04002799 RID: 10137
		public TISpaceCombatState Combat;

		// Token: 0x0400279A RID: 10138
		public IEnumerable<TISpaceShipState> ships;

		// Token: 0x0400279B RID: 10139
		public TIHabState hab;

		// Token: 0x0400279C RID: 10140
		public CombatRecord combatRecord;
	}
}
