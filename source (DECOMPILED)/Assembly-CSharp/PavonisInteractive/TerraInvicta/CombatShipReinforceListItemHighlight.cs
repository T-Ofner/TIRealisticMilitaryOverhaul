using System;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008C2 RID: 2242
	public class CombatShipReinforceListItemHighlight : MonoBehaviour
	{
		// Token: 0x060055DD RID: 21981 RVA: 0x00273288 File Offset: 0x00271488
		private void Awake()
		{
			this.image = base.GetComponent<Image>();
		}

		// Token: 0x060055DE RID: 21982 RVA: 0x00273296 File Offset: 0x00271496
		private void OnEnable()
		{
			this.image.color = this.highlightColor;
			this.transitionTimer = 0f;
		}

		// Token: 0x060055DF RID: 21983 RVA: 0x002732B4 File Offset: 0x002714B4
		private void Update()
		{
			this.transitionTimer += Time.deltaTime;
			this.image.color = Color.Lerp(this.highlightColor, this.transparent, this.transitionTimer / this.transitionTime);
			if (this.transitionTimer >= this.transitionTime)
			{
				this.Turnoff();
			}
		}

		// Token: 0x060055E0 RID: 21984 RVA: 0x00273310 File Offset: 0x00271510
		private void Turnoff()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x04003CD0 RID: 15568
		private Image image;

		// Token: 0x04003CD1 RID: 15569
		private Color highlightColor = new Color(1f, 0.66f, 0f, 1f);

		// Token: 0x04003CD2 RID: 15570
		private Color transparent = new Color(0f, 0f, 0f, 0f);

		// Token: 0x04003CD3 RID: 15571
		private float transitionTime = 6f;

		// Token: 0x04003CD4 RID: 15572
		private float transitionTimer;
	}
}
