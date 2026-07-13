using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000808 RID: 2056
	public class BattleLogListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x06004A23 RID: 18979 RVA: 0x001F009C File Offset: 0x001EE29C
		public override void CollectViews()
		{
			base.CollectViews();
			this.BattleLogListItemController = this.root.GetComponent<BattleLogEntry>();
		}

		// Token: 0x06004A24 RID: 18980 RVA: 0x001F00B5 File Offset: 0x001EE2B5
		public void UpdateFromModel(BattleLogListItemModel model, BaseParamsWithPrefab parameters)
		{
			if (GameControl.gameStartedUnloading)
			{
				return;
			}
			this.BattleLogListItemController.Init(model.battleLogEntryData);
		}

		// Token: 0x04002B05 RID: 11013
		public BattleLogEntry BattleLogListItemController;
	}
}
