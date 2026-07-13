using System;
using UnityEngine;
using UnityEngine.UI;

namespace ModelShark
{
	// Token: 0x020004A6 RID: 1190
	[RequireComponent(typeof(Button))]
	public class HideAllTooltips : MonoBehaviour
	{
		// Token: 0x06001AB3 RID: 6835 RVA: 0x00090802 File Offset: 0x0008EA02
		private void Start()
		{
			base.gameObject.GetComponent<Button>().onClick.AddListener(delegate
			{
				TooltipManager.Instance.HideAll();
			});
		}
	}
}
