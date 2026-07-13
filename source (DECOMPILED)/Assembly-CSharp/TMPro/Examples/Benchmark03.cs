using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x020004F7 RID: 1271
	public class Benchmark03 : MonoBehaviour
	{
		// Token: 0x06001F7C RID: 8060 RVA: 0x000A331A File Offset: 0x000A151A
		private void Awake()
		{
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x000A331C File Offset: 0x000A151C
		private void Start()
		{
			for (int i = 0; i < this.NumberOfNPC; i++)
			{
				if (this.SpawnType == 0)
				{
					TextMeshPro textMeshPro = new GameObject
					{
						transform = 
						{
							position = new Vector3(0f, 0f, 0f)
						}
					}.AddComponent<TextMeshPro>();
					textMeshPro.alignment = TextAlignmentOptions.Center;
					textMeshPro.fontSize = 96f;
					textMeshPro.text = "@";
					textMeshPro.color = new Color32(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue);
				}
				else
				{
					TextMesh textMesh = new GameObject
					{
						transform = 
						{
							position = new Vector3(0f, 0f, 0f)
						}
					}.AddComponent<TextMesh>();
					textMesh.GetComponent<Renderer>().sharedMaterial = this.TheFont.material;
					textMesh.font = this.TheFont;
					textMesh.anchor = TextAnchor.MiddleCenter;
					textMesh.fontSize = 96;
					textMesh.color = new Color32(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue);
					textMesh.text = "@";
				}
			}
		}

		// Token: 0x040017D1 RID: 6097
		public int SpawnType;

		// Token: 0x040017D2 RID: 6098
		public int NumberOfNPC = 12;

		// Token: 0x040017D3 RID: 6099
		public Font TheFont;
	}
}
