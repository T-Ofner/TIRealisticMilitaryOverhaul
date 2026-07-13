using System;
using UnityEngine;

namespace UnityModManagerNet
{
	// Token: 0x0200000A RID: 10
	public static class Extensions
	{
		/// <summary>
		/// Only works on ARGB32, RGB24 and Alpha8 textures that are marked readable
		/// </summary>
		/// <param name="tex"></param>
		/// <param name="size"></param>
		// Token: 0x06000041 RID: 65 RVA: 0x00004808 File Offset: 0x00002A08
		public static void ResizeToIfLess(this Texture2D tex, int size)
		{
			float num = (float)size;
			float num2 = Mathf.Max((float)tex.width / num, (float)tex.height / num);
			if (num2 < 1f)
			{
				TextureScale.Bilinear(tex, (int)((float)tex.width / num2), (int)((float)tex.height / num2));
			}
		}

		/// <summary>
		/// Renders fields with mask OnlyDrawAttr. [0.18.0]
		/// </summary>
		// Token: 0x06000042 RID: 66 RVA: 0x00004852 File Offset: 0x00002A52
		public static void Draw<T>(this T instance, UnityModManager.ModEntry mod) where T : class, IDrawable, new()
		{
			UnityModManager.UI.DrawFields<T>(ref instance, mod, DrawFieldMask.OnlyDrawAttr, new Action(instance.OnChange));
		}

		/// <summary>
		/// Renders fields with mask OnlyDrawAttr. [0.22.15]
		/// </summary>
		// Token: 0x06000043 RID: 67 RVA: 0x0000486F File Offset: 0x00002A6F
		public static void Draw<T>(this T instance, UnityModManager.ModEntry mod, int unique) where T : class, IDrawable, new()
		{
			UnityModManager.UI.DrawFields<T>(ref instance, mod, unique, DrawFieldMask.OnlyDrawAttr, new Action(instance.OnChange));
		}

		/// <summary>
		/// [0.18.0]
		/// </summary>
		// Token: 0x06000044 RID: 68 RVA: 0x00004890 File Offset: 0x00002A90
		public static void CopyFieldsTo<T1, T2>(this T1 from, ref T2 to) where T1 : ICopyable, new() where T2 : new()
		{
			object obj = to;
			Utils.CopyFields<T1, T2>(from, obj, CopyFieldMask.OnlyCopyAttr);
			to = (T2)((object)obj);
		}
	}
}
