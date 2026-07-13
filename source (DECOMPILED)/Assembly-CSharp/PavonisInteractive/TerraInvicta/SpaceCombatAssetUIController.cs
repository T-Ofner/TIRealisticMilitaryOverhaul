using System;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008C6 RID: 2246
	public abstract class SpaceCombatAssetUIController : MonoBehaviour
	{
		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x060055F5 RID: 22005 RVA: 0x002736BD File Offset: 0x002718BD
		// (set) Token: 0x060055F6 RID: 22006 RVA: 0x002736C5 File Offset: 0x002718C5
		[HideInInspector]
		public CombatantListItemController combatantListItemController { get; protected set; }

		// Token: 0x060055F7 RID: 22007
		public abstract void InitializeForCombat(CombatantController combatantController, CombatantListItemController listItemController);

		// Token: 0x04003CE8 RID: 15592
		public bool maintainAnimation;
	}
}
