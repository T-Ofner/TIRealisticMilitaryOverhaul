using System;
using UnityEngine;

namespace UnityModManagerNet
{
	/// <summary>
	/// Inserts GUILayout.FlexibleSpace(). [0.29.0]
	/// </summary>
	// Token: 0x0200001B RID: 27
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class DrawFlexibleSpaceAttribute : DrawPropertyAttribute
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00006FCA File Offset: 0x000051CA
		public override void Draw()
		{
			GUILayout.FlexibleSpace();
		}
	}
}
