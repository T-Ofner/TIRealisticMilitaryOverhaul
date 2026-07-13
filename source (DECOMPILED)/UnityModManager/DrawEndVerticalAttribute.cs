using System;
using UnityEngine;

namespace UnityModManagerNet
{
	/// <summary>
	/// Inserts spaces and GUILayout.EndVertical() after any GUI keeping order. [0.29.0]
	/// </summary>
	// Token: 0x02000020 RID: 32
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field, AllowMultiple = false)]
	public class DrawEndVerticalAttribute : ClosingDrawPropertyAttribute
	{
		// Token: 0x0600008D RID: 141 RVA: 0x000071EF File Offset: 0x000053EF
		public override void Draw()
		{
			if (this.FlexibleSpace)
			{
				GUILayout.FlexibleSpace();
			}
			else if (this.Space != 0)
			{
				GUILayout.Space((float)this.Space);
			}
			GUILayout.EndVertical();
		}

		// Token: 0x0400006F RID: 111
		public bool FlexibleSpace;

		// Token: 0x04000070 RID: 112
		public int Space;
	}
}
