using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.UI;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000875 RID: 2165
	public class IntelHabSiteListPane : ListPane<TIHabSiteState>
	{
		// Token: 0x060050C4 RID: 20676 RVA: 0x002340A9 File Offset: 0x002322A9
		protected override IEnumerable<TIHabSiteState> ItemsToDisplay()
		{
			return GameControl.control.activePlayer.ProspectedSpaceBodies().SelectMany<TISpaceBodyState, TIHabSiteState>((TISpaceBodyState x) => x.habSites);
		}

		// Token: 0x060050C5 RID: 20677 RVA: 0x002340E0 File Offset: 0x002322E0
		public void CreateList()
		{
			this.habSiteItem.Clear();
			for (int i = 0; i < base.gameObject.transform.childCount; i++)
			{
				this.habSiteItem.Add(base.gameObject.transform.GetChild(i).gameObject);
			}
		}

		// Token: 0x040034C9 RID: 13513
		public IntelScreenController intelController;

		// Token: 0x040034CA RID: 13514
		public List<GameObject> habSiteItem;
	}
}
