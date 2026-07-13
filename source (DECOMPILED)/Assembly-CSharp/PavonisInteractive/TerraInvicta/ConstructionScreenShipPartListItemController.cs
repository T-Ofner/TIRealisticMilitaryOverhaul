using System;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000841 RID: 2113
	public class ConstructionScreenShipPartListItemController : MonoBehaviour
	{
		// Token: 0x06004C92 RID: 19602 RVA: 0x00207C30 File Offset: 0x00205E30
		public void SetListItem(TIShipPartTemplate part)
		{
			this.partStr.SetText(part.displayName);
		}

		// Token: 0x04002F19 RID: 12057
		public TMP_Text partStr;
	}
}
