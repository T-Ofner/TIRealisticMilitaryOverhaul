using System;
using UnityEngine;

namespace UnityModManagerNet
{
	/// <summary>
	/// Inserts GUILayout.BeginHorizontal() and spaces before any GUI keeping order. [0.29.0]
	/// </summary>
	// Token: 0x0200001D RID: 29
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class DrawBeginHorizontalAttribute : OpenningDrawPropertyAttribute
	{
		// Token: 0x06000085 RID: 133 RVA: 0x000070D0 File Offset: 0x000052D0
		public DrawBeginHorizontalAttribute()
		{
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000070D8 File Offset: 0x000052D8
		public DrawBeginHorizontalAttribute(string style)
		{
			this.Style = style;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000070E8 File Offset: 0x000052E8
		public override void Draw()
		{
			if (!string.IsNullOrEmpty(this.Style))
			{
				GUILayout.BeginHorizontal(this.Style, new GUILayoutOption[0]);
			}
			else
			{
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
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

		// Token: 0x04000067 RID: 103
		public string Style;

		// Token: 0x04000068 RID: 104
		public bool FlexibleSpace;

		// Token: 0x04000069 RID: 105
		public int Space;
	}
}
