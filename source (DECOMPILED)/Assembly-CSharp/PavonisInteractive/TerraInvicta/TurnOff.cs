using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007F7 RID: 2039
	public class TurnOff : MonoBehaviour
	{
		// Token: 0x060049D0 RID: 18896 RVA: 0x001EE274 File Offset: 0x001EC474
		private void Awake()
		{
			base.gameObject.SetActive(false);
		}
	}
}
