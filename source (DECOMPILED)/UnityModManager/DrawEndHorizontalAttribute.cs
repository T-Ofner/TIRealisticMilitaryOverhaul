using System;
using UnityEngine;

namespace UnityModManagerNet
{
	/// <summary>
	/// Inserts spaces and GUILayout.EndHorizontal() after any GUI keeping order. [0.29.0]
	/// </summary>
	// Token: 0x0200001E RID: 30
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field, AllowMultiple = false)]
	public class DrawEndHorizontalAttribute : ClosingDrawPropertyAttribute
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00007147 File Offset: 0x00005347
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
			GUILayout.EndHorizontal();
		}

		// Token: 0x0400006A RID: 106
		public bool FlexibleSpace;

		// Token: 0x0400006B RID: 107
		public int Space;
	}
}
