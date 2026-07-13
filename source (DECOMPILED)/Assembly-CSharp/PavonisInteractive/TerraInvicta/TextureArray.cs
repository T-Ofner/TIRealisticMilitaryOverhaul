using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020005A6 RID: 1446
	[CreateAssetMenu(menuName = "TerraInvicta/VFX/TextureArray")]
	public class TextureArray : ScriptableObject
	{
		// Token: 0x04001CEA RID: 7402
		public List<Texture2D> Images = new List<Texture2D>();

		// Token: 0x04001CEB RID: 7403
		public bool isLinear;
	}
}
