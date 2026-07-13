using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200081A RID: 2074
	public class IntelScreenSpacebodyListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x06004A6E RID: 19054 RVA: 0x001F0944 File Offset: 0x001EEB44
		public override void CollectViews()
		{
			base.CollectViews();
			this.IntelScreenSpacebodyListItem = this.root.GetComponent<IntelSpaceBodyListItemController>();
			Loc.SwapFonts(this.root.gameObject);
		}

		// Token: 0x06004A6F RID: 19055 RVA: 0x001F096D File Offset: 0x001EEB6D
		public void UpdateFromModel(IntelScreenSpacebodyListItemModel model, BaseParamsWithPrefab parameters)
		{
			this.IntelScreenSpacebodyListItem.Initialize(model.IntelScreenSpacebodyListItemData.spacebodyState);
		}

		// Token: 0x04002B1C RID: 11036
		public IntelSpaceBodyListItemController IntelScreenSpacebodyListItem;
	}
}
