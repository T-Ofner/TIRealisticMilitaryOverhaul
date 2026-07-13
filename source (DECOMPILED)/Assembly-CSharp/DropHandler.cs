using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x02000434 RID: 1076
public class DropHandler : MonoBehaviour, IHasChanged, IEventSystemHandler
{
	// Token: 0x06001641 RID: 5697 RVA: 0x00071DD8 File Offset: 0x0006FFD8
	private void Start()
	{
		this.HasChanged();
	}

	// Token: 0x06001642 RID: 5698 RVA: 0x00071DE0 File Offset: 0x0006FFE0
	public void HasChanged()
	{
	}

	// Token: 0x04001463 RID: 5219
	[SerializeField]
	private Transform DragDestination;
}
