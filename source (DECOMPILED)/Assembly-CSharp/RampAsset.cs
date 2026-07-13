using System;
using UnityEngine;

// Token: 0x02000415 RID: 1045
[CreateAssetMenu]
public class RampAsset : ScriptableObject
{
	// Token: 0x0400138A RID: 5002
	public Gradient gradient = new Gradient();

	// Token: 0x0400138B RID: 5003
	public int size = 16;

	// Token: 0x0400138C RID: 5004
	public bool up;

	// Token: 0x0400138D RID: 5005
	public bool overwriteExisting = true;
}
