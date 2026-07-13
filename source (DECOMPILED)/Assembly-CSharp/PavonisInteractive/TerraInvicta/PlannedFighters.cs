using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007AC RID: 1964
	public class PlannedFighters
	{
		// Token: 0x060042D6 RID: 17110 RVA: 0x001B0716 File Offset: 0x001AE916
		public PlannedFighters(TISpaceShipTemplate fighter, int count)
		{
			this.SetDesign(fighter);
			this.SetCount(count);
		}

		// Token: 0x060042D7 RID: 17111 RVA: 0x001B0737 File Offset: 0x001AE937
		public PlannedFighters()
		{
		}

		// Token: 0x060042D8 RID: 17112 RVA: 0x001B074A File Offset: 0x001AE94A
		public void SetDesign(TISpaceShipTemplate fighter)
		{
			this.fighter = fighter;
		}

		// Token: 0x060042D9 RID: 17113 RVA: 0x001B0753 File Offset: 0x001AE953
		public void SetCount(int count)
		{
			this.count = count;
		}

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x060042DA RID: 17114 RVA: 0x001B075C File Offset: 0x001AE95C
		public float singleFighterBoostCost
		{
			get
			{
				return this.fighter.wetMass_tons * TemplateManager.global.spaceResourceToTons;
			}
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x060042DB RID: 17115 RVA: 0x001B0774 File Offset: 0x001AE974
		public float boostCost
		{
			get
			{
				return (float)this.count * this.singleFighterBoostCost;
			}
		}

		// Token: 0x060042DC RID: 17116 RVA: 0x001B0784 File Offset: 0x001AE984
		public void AddFighterState(TISpaceShipState fighter)
		{
			this.fighterStates.AddUnique(fighter);
		}

		// Token: 0x040027A4 RID: 10148
		public TINationState nation;

		// Token: 0x040027A5 RID: 10149
		public TISpaceShipTemplate fighter;

		// Token: 0x040027A6 RID: 10150
		public int count;

		// Token: 0x040027A7 RID: 10151
		public List<TISpaceShipState> fighterStates = new List<TISpaceShipState>();
	}
}
