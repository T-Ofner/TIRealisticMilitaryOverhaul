using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.UI.Canvas_Prefabs.FleetsScreen
{
	// Token: 0x02000922 RID: 2338
	public class ShipModuleTable : MonoBehaviour
	{
		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x0600592D RID: 22829 RVA: 0x0028D423 File Offset: 0x0028B623
		public IEnumerable<ShipModuleListItem> rows
		{
			get
			{
				return this.rowsContainer.GetComponentsInChildren<ShipModuleListItem>();
			}
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x0600592E RID: 22830 RVA: 0x0028D430 File Offset: 0x0028B630
		public IEnumerable<ShipModuleListItem> rowsAndLabels
		{
			get
			{
				return new ShipModuleListItem[] { this.labels }.Union<ShipModuleListItem>(this.rows);
			}
		}

		// Token: 0x0600592F RID: 22831 RVA: 0x0028D44C File Offset: 0x0028B64C
		private void Update()
		{
			if (!this.canvas.enabled)
			{
				return;
			}
			float width = (this.rowsContainer as RectTransform).rect.width;
			if (this.cachedContainerWidth != width)
			{
				this.ResizeColumns();
				this.cachedContainerWidth = width;
			}
		}

		// Token: 0x06005930 RID: 22832 RVA: 0x0028D498 File Offset: 0x0028B698
		public void ForceUpdateRefreshColumnWidths()
		{
			this.ResizeColumns();
			this.cachedContainerWidth = (this.rowsContainer as RectTransform).rect.width;
		}

		// Token: 0x06005931 RID: 22833 RVA: 0x0028D4CC File Offset: 0x0028B6CC
		public void ResizeColumns()
		{
			if (this.rows.Count<ShipModuleListItem>() == 0)
			{
				return;
			}
			int i;
			int j;
			for (i = 0; i < this.rows.First<ShipModuleListItem>().entries.Count<ShipModuleListItemEntry>(); i = j + 1)
			{
				float num = this.rowsAndLabels.Select<ShipModuleListItem, float>((ShipModuleListItem row) => row.entries.ToList<ShipModuleListItemEntry>()[i].preferredWidth).Max();
				bool flag = true;
				foreach (ShipModuleListItem shipModuleListItem in this.rowsAndLabels)
				{
					ShipModuleListItemEntry shipModuleListItemEntry = shipModuleListItem.entries.ToList<ShipModuleListItemEntry>()[i];
					shipModuleListItemEntry.SetWidth(num);
					shipModuleListItemEntry.SetIsLabel(flag);
					flag = false;
				}
				j = i;
			}
			LayoutRebuilder.MarkLayoutForRebuild(this.labels.transform as RectTransform);
		}

		// Token: 0x0400402D RID: 16429
		public ShipModuleListItem labels;

		// Token: 0x0400402E RID: 16430
		public Transform rowsContainer;

		// Token: 0x0400402F RID: 16431
		public Canvas canvas;

		// Token: 0x04004030 RID: 16432
		private float cachedContainerWidth = -1f;
	}
}
