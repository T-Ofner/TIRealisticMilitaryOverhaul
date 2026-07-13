using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000412 RID: 1042
public class SimpleRotatePlanet : MonoBehaviour
{
	// Token: 0x06001540 RID: 5440 RVA: 0x00068DB8 File Offset: 0x00066FB8
	private void Awake()
	{
		string name = SceneManager.GetActiveScene().name;
		if (name == null || !(name == "StartScreenScene"))
		{
			global::UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x00068DE9 File Offset: 0x00066FE9
	private void Update()
	{
		base.transform.Rotate(new Vector3(0f, this.speedY * Time.deltaTime, 0f));
	}

	// Token: 0x0400126B RID: 4715
	public float speedY;
}
