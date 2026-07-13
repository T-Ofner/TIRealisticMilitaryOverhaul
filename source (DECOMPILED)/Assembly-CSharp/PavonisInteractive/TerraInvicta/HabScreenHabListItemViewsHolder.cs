using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000814 RID: 2068
	public class HabScreenHabListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x06004A58 RID: 19032 RVA: 0x001F06D0 File Offset: 0x001EE8D0
		public override void CollectViews()
		{
			base.CollectViews();
			this.HabScreenHabListItem = this.root.GetComponent<HabListItem>();
		}

		// Token: 0x06004A59 RID: 19033 RVA: 0x001F06E9 File Offset: 0x001EE8E9
		public void UpdateFromModel(HabScreenHabListItemModel model, BaseParamsWithPrefab parameters)
		{
			this.HabScreenHabListItem.SetHabState(model.HabScreenHabListItemData.habState, model.HabScreenHabListItemData.controller, model.HabScreenHabListItemData.previewer);
		}

		// Token: 0x04002B16 RID: 11030
		public HabListItem HabScreenHabListItem;
	}
}
