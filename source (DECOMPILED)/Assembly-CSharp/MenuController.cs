using System;
using UnityEngine;

// Token: 0x0200042B RID: 1067
[RequireComponent(typeof(Menu))]
public abstract class MenuController : MonoBehaviour
{
	// Token: 0x17000328 RID: 808
	// (get) Token: 0x06001615 RID: 5653 RVA: 0x00070CD1 File Offset: 0x0006EED1
	public Menu menu
	{
		get
		{
			return base.GetComponent<Menu>();
		}
	}

	// Token: 0x06001616 RID: 5654 RVA: 0x00070CD9 File Offset: 0x0006EED9
	public virtual void OnOpen()
	{
	}

	// Token: 0x06001617 RID: 5655 RVA: 0x00070CDB File Offset: 0x0006EEDB
	public virtual void OnClose()
	{
	}
}
