using System;
using UnityEngine;

namespace UnityModManagerNet
{
	/// <summary>
	/// Inserts GUILayout.Label(). [0.29.0]
	/// </summary>
	// Token: 0x0200001C RID: 28
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class DrawHeaderAttribute : DrawPropertyAttribute
	{
		// Token: 0x06000083 RID: 131 RVA: 0x00006FD9 File Offset: 0x000051D9
		public DrawHeaderAttribute(string header)
		{
			this.Header = header;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00006FE8 File Offset: 0x000051E8
		public override void Draw()
		{
			string text = this.Header;
			if (this.Size > 0)
			{
				text = string.Format("<size={0}>{1}</size>", this.Size, text);
			}
			if (this.Bold)
			{
				text = "<b>" + text + "</b>";
			}
			if (this.Italics)
			{
				text = "<i>" + text + "</i>";
			}
			if (!string.IsNullOrEmpty(this.Color))
			{
				string text2 = this.Color;
				if (!this.Color.StartsWith("#"))
				{
					text2 = "#" + this.Color;
				}
				text = string.Concat(new string[] { "<color=", text2, ">", text, "</color>" });
			}
			GUILayout.Label(text, GUI.skin.label, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
		}

		// Token: 0x04000062 RID: 98
		public string Header;

		// Token: 0x04000063 RID: 99
		public int Size;

		/// <summary>
		/// Hex format
		/// </summary>
		// Token: 0x04000064 RID: 100
		public string Color;

		// Token: 0x04000065 RID: 101
		public bool Bold;

		// Token: 0x04000066 RID: 102
		public bool Italics;
	}
}
