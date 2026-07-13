using System;
using UnityEngine;

// Token: 0x02000404 RID: 1028
public class faceCamera : MonoBehaviour
{
	// Token: 0x0600150F RID: 5391 RVA: 0x000677C1 File Offset: 0x000659C1
	private void Start()
	{
	}

	// Token: 0x06001510 RID: 5392 RVA: 0x000677C3 File Offset: 0x000659C3
	private void Update()
	{
		base.transform.LookAt(Camera.main.transform.position, -Vector3.up);
	}
}
