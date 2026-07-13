using System;
using UnityEngine;

// Token: 0x02000029 RID: 41
public class CoroutineDummy : MonoBehaviour
{
	// Token: 0x17000009 RID: 9
	// (get) Token: 0x06000107 RID: 263 RVA: 0x00008BA2 File Offset: 0x00006DA2
	public static CoroutineDummy Singleton
	{
		get
		{
			if (CoroutineDummy.singleton == null)
			{
				CoroutineDummy.singleton = new GameObject("Coroutine Dummy").AddComponent<CoroutineDummy>();
			}
			return CoroutineDummy.singleton;
		}
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00008BCA File Offset: 0x00006DCA
	public void StopAll()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00008BD2 File Offset: 0x00006DD2
	public void PauseAll()
	{
		this.pauseAll = true;
	}

	// Token: 0x0600010A RID: 266 RVA: 0x00008BDB File Offset: 0x00006DDB
	public void UnpauseAll()
	{
		this.pauseAll = false;
	}

	// Token: 0x04000104 RID: 260
	private static CoroutineDummy singleton;

	// Token: 0x04000105 RID: 261
	public bool pauseAll;
}
