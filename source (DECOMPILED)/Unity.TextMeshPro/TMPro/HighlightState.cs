using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000017 RID: 23
	public struct HighlightState
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00002BD5 File Offset: 0x00000DD5
		public HighlightState(Color32 color, TMP_Offset padding)
		{
			this.color = color;
			this.padding = padding;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002BE5 File Offset: 0x00000DE5
		public static bool operator ==(HighlightState lhs, HighlightState rhs)
		{
			return lhs.color.Compare(rhs.color) && lhs.padding == rhs.padding;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002C0D File Offset: 0x00000E0D
		public static bool operator !=(HighlightState lhs, HighlightState rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002C19 File Offset: 0x00000E19
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00002C2B File Offset: 0x00000E2B
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00002C3E File Offset: 0x00000E3E
		public bool Equals(HighlightState other)
		{
			return base.Equals(other);
		}

		// Token: 0x0400003E RID: 62
		public Color32 color;

		// Token: 0x0400003F RID: 63
		public TMP_Offset padding;
	}
}
