using System;
using TMPro;
using UnityEngine;

// Token: 0x0200042D RID: 1069
public class VersionLabel : MonoBehaviour
{
	// Token: 0x0600162F RID: 5679 RVA: 0x000713CA File Offset: 0x0006F5CA
	private void Start()
	{
		if (base.GetComponent<TextMeshProUGUI>() != null)
		{
			base.GetComponent<TextMeshProUGUI>().SetText(Application.version);
		}
	}
}
