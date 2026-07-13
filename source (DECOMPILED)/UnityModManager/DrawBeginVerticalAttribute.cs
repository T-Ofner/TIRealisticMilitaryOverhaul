using System;
using UnityEngine;

namespace UnityModManagerNet
{
	/// <summary>
	/// Inserts GUILayout.BeginVertical() and spaces before any GUI keeping order. [0.29.0]
	/// </summary>
	// Token: 0x0200001F RID: 31
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field, AllowMultiple = false)]
	public class DrawBeginVerticalAttribute : OpenningDrawPropertyAttribute
	{
		// Token: 0x0600008A RID: 138 RVA: 0x00007179 File Offset: 0x00005379
		public DrawBeginVerticalAttribute()
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00007181 File Offset: 0x00005381
		public DrawBeginVerticalAttribute(string style)
		{
			this.Style = style;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00007190 File Offset: 0x00005390
		public override void Draw()
		{
			if (!string.IsNullOrEmpty(this.Style))
			{
				GUILayout.BeginVertical(this.Style, new GUILayoutOption[0]);
			}
			else
			{
				GUILayout.BeginVertical(new GUILayoutOption[0]);
			}
			if (this.FlexibleSpace)
			{
				GUILayout.FlexibleSpace();
				return;
			}
			if (this.Space != 0)
			{
				GUILayout.Space((float)this.Space);
			}
		}

		// Token: 0x0400006C RID: 108
		public string Style;

		// Token: 0x0400006D RID: 109
		public bool FlexibleSpace;

		// Token: 0x0400006E RID: 110
		public int Space;
	}
}
