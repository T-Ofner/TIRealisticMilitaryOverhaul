using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.UI.Canvas_Prefabs.FleetsScreen
{
	// Token: 0x02000920 RID: 2336
	public class ShipModuleListItemEntry : MonoBehaviour
	{
		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x0600591E RID: 22814 RVA: 0x0028D213 File Offset: 0x0028B413
		public float preferredWidth
		{
			get
			{
				return this.textElement.preferredWidth;
			}
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x0600591F RID: 22815 RVA: 0x0028D220 File Offset: 0x0028B420
		public ShipModuleListItem row
		{
			get
			{
				return base.GetComponentInParent<ShipModuleListItem>();
			}
		}

		// Token: 0x06005920 RID: 22816 RVA: 0x0028D228 File Offset: 0x0028B428
		public void OnClick()
		{
			if (this.isLabel)
			{
				int index = this.row.entries.IndexOf(this);
				Func<ShipModuleListItem, IComparable> func = (ShipModuleListItem row) => row.entries.ElementAt<ShipModuleListItemEntry>(index).value;
				bool flag = this.row.table.rows.MinBy_IComparable<ShipModuleListItem, IComparable>((ShipModuleListItem row) => row.entries.ElementAt<ShipModuleListItemEntry>(index).value).transform.GetSiblingIndex() > 0;
				this.row.table.rowsContainer.SortChildren<ShipModuleListItem>(func, flag);
				return;
			}
			base.GetComponentInParent<ShipModuleListItem>().OnClickItem();
		}

		// Token: 0x06005921 RID: 22817 RVA: 0x0028D2BC File Offset: 0x0028B4BC
		public void SetWidth(float newWidth)
		{
			RectTransform rectTransform = base.transform as RectTransform;
			rectTransform.sizeDelta = new Vector2(newWidth, rectTransform.sizeDelta.y);
			this.layout.preferredWidth = newWidth;
		}

		// Token: 0x06005922 RID: 22818 RVA: 0x0028D2F8 File Offset: 0x0028B4F8
		public void SetIsLabel(bool isLabel)
		{
			if (this.isLabel != isLabel)
			{
				this.isLabel = isLabel;
				if (isLabel)
				{
					this.backgroundImage.sprite = this.tableHeader;
					return;
				}
				this.backgroundImage.sprite = this.tableItem;
			}
		}

		// Token: 0x04004022 RID: 16418
		public TextMeshProUGUI textElement;

		// Token: 0x04004023 RID: 16419
		public Image backgroundImage;

		// Token: 0x04004024 RID: 16420
		public Sprite tableHeader;

		// Token: 0x04004025 RID: 16421
		public Sprite tableItem;

		// Token: 0x04004026 RID: 16422
		public LayoutElement layout;

		// Token: 0x04004027 RID: 16423
		public IComparable value;

		// Token: 0x04004028 RID: 16424
		private bool isLabel;
	}
}
