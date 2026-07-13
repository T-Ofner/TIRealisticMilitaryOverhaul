using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.UI;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200087B RID: 2171
	public class IntelSpaceBodyListPane : ListPane<TISpaceBodyState>
	{
		// Token: 0x06005121 RID: 20769 RVA: 0x00239D7D File Offset: 0x00237F7D
		protected override IEnumerable<TISpaceBodyState> ItemsToDisplay()
		{
			return (from n in GameStateManager.AllSpaceBodies()
				where n.objectType != SpaceObjectType.Star
				select n).ToList<TISpaceBodyState>();
		}

		// Token: 0x06005122 RID: 20770 RVA: 0x00239DB0 File Offset: 0x00237FB0
		public void CreateList()
		{
			this.spacebodyItem.Clear();
			for (int i = 0; i < base.gameObject.transform.childCount; i++)
			{
				this.spacebodyItem.Add(base.gameObject.transform.GetChild(i).gameObject);
			}
		}

		// Token: 0x04003598 RID: 13720
		public IntelScreenController intelController;

		// Token: 0x04003599 RID: 13721
		public List<GameObject> spacebodyItem;
	}
}
