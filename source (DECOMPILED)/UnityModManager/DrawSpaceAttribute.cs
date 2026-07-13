using System;
using UnityEngine;

namespace UnityModManagerNet
{
	/// <summary>
	/// Inserts GUILayout.Space(). [0.29.0]
	/// </summary>
	// Token: 0x0200001A RID: 26
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class DrawSpaceAttribute : DrawPropertyAttribute
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00006FA7 File Offset: 0x000051A7
		public DrawSpaceAttribute(float height)
		{
			this.Height = height;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00006FB6 File Offset: 0x000051B6
		public override void Draw()
		{
			GUILayout.Space((float)UnityModManager.UI.Scale((int)this.Height));
		}

		// Token: 0x04000061 RID: 97
		public float Height;
	}
}
