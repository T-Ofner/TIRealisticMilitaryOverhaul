using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007F6 RID: 2038
	public class TestCodexLink : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x060049CD RID: 18893 RVA: 0x001EE20B File Offset: 0x001EC40B
		private void Start()
		{
			this.pTextMeshPro = base.GetComponent<TextMeshProUGUI>();
		}

		// Token: 0x060049CE RID: 18894 RVA: 0x001EE21C File Offset: 0x001EC41C
		public void OnPointerClick(PointerEventData eventData)
		{
			int num = TMP_TextUtilities.FindIntersectingLink(this.pTextMeshPro, Input.mousePosition, null);
			if (num != -1)
			{
				TMP_LinkInfo tmp_LinkInfo = this.pTextMeshPro.textInfo.linkInfo[num];
				Debug.Log("LinkFound: " + tmp_LinkInfo.GetLinkID());
			}
		}

		// Token: 0x04002A92 RID: 10898
		public TextMeshProUGUI pTextMeshPro;
	}
}
