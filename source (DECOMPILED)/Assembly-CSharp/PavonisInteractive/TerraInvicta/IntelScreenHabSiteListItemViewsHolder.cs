using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000817 RID: 2071
	public class IntelScreenHabSiteListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x06004A63 RID: 19043 RVA: 0x001F0810 File Offset: 0x001EEA10
		public override void CollectViews()
		{
			base.CollectViews();
			this.IntelScreenHabSiteListItem = this.root.GetComponent<IntelHabSiteListItemController>();
			Loc.SwapFonts(this.root.gameObject);
		}

		// Token: 0x06004A64 RID: 19044 RVA: 0x001F0839 File Offset: 0x001EEA39
		public void UpdateFromModel(IntelScreenHabSiteListItemModel model, BaseParamsWithPrefab parameters)
		{
			this.IntelScreenHabSiteListItem.Initialize(model.IntelScreenHabSiteListItemData);
		}

		// Token: 0x04002B19 RID: 11033
		public IntelHabSiteListItemController IntelScreenHabSiteListItem;
	}
}
