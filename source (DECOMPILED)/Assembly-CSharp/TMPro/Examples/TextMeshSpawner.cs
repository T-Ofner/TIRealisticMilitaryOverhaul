using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x02000507 RID: 1287
	public class TextMeshSpawner : MonoBehaviour
	{
		// Token: 0x06001FC3 RID: 8131 RVA: 0x000A5608 File Offset: 0x000A3808
		private void Awake()
		{
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x000A560C File Offset: 0x000A380C
		private void Start()
		{
			for (int i = 0; i < this.NumberOfNPC; i++)
			{
				if (this.SpawnType == 0)
				{
					GameObject gameObject = new GameObject();
					gameObject.transform.position = new Vector3(global::UnityEngine.Random.Range(-95f, 95f), 0.5f, global::UnityEngine.Random.Range(-95f, 95f));
					TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
					textMeshPro.fontSize = 96f;
					textMeshPro.text = "!";
					textMeshPro.color = new Color32(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue);
					this.floatingText_Script = gameObject.AddComponent<TextMeshProFloatingText>();
					this.floatingText_Script.SpawnType = 0;
				}
				else
				{
					GameObject gameObject2 = new GameObject();
					gameObject2.transform.position = new Vector3(global::UnityEngine.Random.Range(-95f, 95f), 0.5f, global::UnityEngine.Random.Range(-95f, 95f));
					TextMesh textMesh = gameObject2.AddComponent<TextMesh>();
					textMesh.GetComponent<Renderer>().sharedMaterial = this.TheFont.material;
					textMesh.font = this.TheFont;
					textMesh.anchor = TextAnchor.LowerCenter;
					textMesh.fontSize = 96;
					textMesh.color = new Color32(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue);
					textMesh.text = "!";
					this.floatingText_Script = gameObject2.AddComponent<TextMeshProFloatingText>();
					this.floatingText_Script.SpawnType = 1;
				}
			}
		}

		// Token: 0x0400183C RID: 6204
		public int SpawnType;

		// Token: 0x0400183D RID: 6205
		public int NumberOfNPC = 12;

		// Token: 0x0400183E RID: 6206
		public Font TheFont;

		// Token: 0x0400183F RID: 6207
		private TextMeshProFloatingText floatingText_Script;
	}
}
