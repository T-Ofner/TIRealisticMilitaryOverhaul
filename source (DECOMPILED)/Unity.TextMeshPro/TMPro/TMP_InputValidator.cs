using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000037 RID: 55
	[Serializable]
	public abstract class TMP_InputValidator : ScriptableObject
	{
		// Token: 0x060002A9 RID: 681
		public abstract char Validate(ref string text, ref int pos, char ch);
	}
}
