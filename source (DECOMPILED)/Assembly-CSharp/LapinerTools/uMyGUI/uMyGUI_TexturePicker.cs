using System;
using UnityEngine;
using UnityEngine.UI;

namespace LapinerTools.uMyGUI
{
	// Token: 0x02000527 RID: 1319
	public class uMyGUI_TexturePicker : MonoBehaviour
	{
		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x000A9C24 File Offset: 0x000A7E24
		// (set) Token: 0x060020C5 RID: 8389 RVA: 0x000A9C2C File Offset: 0x000A7E2C
		public GameObject TexturePrefab
		{
			get
			{
				return this.m_texturePrefab;
			}
			set
			{
				this.m_texturePrefab = value;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x000A9C35 File Offset: 0x000A7E35
		// (set) Token: 0x060020C7 RID: 8391 RVA: 0x000A9C3D File Offset: 0x000A7E3D
		public GameObject SelectionPrefab
		{
			get
			{
				return this.m_selectionPrefab;
			}
			set
			{
				this.m_selectionPrefab = value;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x000A9C46 File Offset: 0x000A7E46
		// (set) Token: 0x060020C9 RID: 8393 RVA: 0x000A9C4E File Offset: 0x000A7E4E
		public float OffsetStart
		{
			get
			{
				return this.m_offsetStart;
			}
			set
			{
				this.m_offsetStart = value;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x000A9C57 File Offset: 0x000A7E57
		// (set) Token: 0x060020CB RID: 8395 RVA: 0x000A9C5F File Offset: 0x000A7E5F
		public float OffsetEnd
		{
			get
			{
				return this.m_offsetEnd;
			}
			set
			{
				this.m_offsetEnd = value;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x000A9C68 File Offset: 0x000A7E68
		// (set) Token: 0x060020CD RID: 8397 RVA: 0x000A9C70 File Offset: 0x000A7E70
		public float Padding
		{
			get
			{
				return this.m_padding;
			}
			set
			{
				this.m_padding = value;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x000A9C79 File Offset: 0x000A7E79
		// (set) Token: 0x060020CF RID: 8399 RVA: 0x000A9C81 File Offset: 0x000A7E81
		public Action<int> ButtonCallback
		{
			get
			{
				return this.m_buttonCallback;
			}
			set
			{
				this.m_buttonCallback = value;
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x000A9C8A File Offset: 0x000A7E8A
		// (set) Token: 0x060020D1 RID: 8401 RVA: 0x000A9C92 File Offset: 0x000A7E92
		public Texture2D[] Textures
		{
			get
			{
				return this.m_textures;
			}
			set
			{
				this.m_textures = value;
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x000A9C9C File Offset: 0x000A7E9C
		private RectTransform RTransform
		{
			get
			{
				if (!(this.m_rectTransform != null))
				{
					return this.m_rectTransform = base.GetComponent<RectTransform>();
				}
				return this.m_rectTransform;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x000A9CCD File Offset: 0x000A7ECD
		public GameObject[] Instances
		{
			get
			{
				return this.m_instances;
			}
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x000A9CD8 File Offset: 0x000A7ED8
		public void SetSelection(int p_selectionIndex)
		{
			if (!(this.m_selectionPrefab != null))
			{
				Debug.LogError("uMyGUI_TexturePicker: SetSelection: you have passed a non negative selection index '" + p_selectionIndex.ToString() + "', but the SelectionPrefab was not provided in the inspector or via script!");
				return;
			}
			if (p_selectionIndex < 0 || p_selectionIndex >= this.m_instances.Length)
			{
				global::UnityEngine.Object.Destroy(this.m_selectionInstance);
				this.m_selectionInstance = null;
				return;
			}
			if (this.m_selectionInstance == null)
			{
				this.m_selectionInstance = global::UnityEngine.Object.Instantiate<GameObject>(this.m_selectionPrefab);
			}
			else
			{
				RectTransform component = this.m_selectionInstance.GetComponent<RectTransform>();
				Vector2 anchoredPosition = component.anchoredPosition;
				anchoredPosition.x = this.m_selectionPrefab.GetComponent<RectTransform>().anchoredPosition.x;
				component.anchoredPosition = anchoredPosition;
			}
			this.SetRectTransformPosition(this.m_selectionInstance.GetComponent<RectTransform>(), p_selectionIndex, this.m_elementSize);
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x000A9DA4 File Offset: 0x000A7FA4
		public void SetTextures(Texture2D[] p_textures, int p_selectedIndex)
		{
			if (this.m_texturePrefab != null)
			{
				this.m_textures = p_textures;
				global::UnityEngine.Object.Destroy(this.m_selectionInstance);
				for (int i = 0; i < this.m_instances.Length; i++)
				{
					global::UnityEngine.Object.Destroy(this.m_instances[i]);
				}
				this.m_instances = new GameObject[p_textures.Length];
				float num = 0f;
				for (int j = 0; j < p_textures.Length; j++)
				{
					this.m_instances[j] = global::UnityEngine.Object.Instantiate<GameObject>(this.m_texturePrefab);
					RectTransform component = this.m_instances[j].GetComponent<RectTransform>();
					this.m_elementSize = component.rect.width;
					this.SetRectTransformPosition(component, j, this.m_elementSize);
					RawImage rawImage = this.TryFindComponent<RawImage>(this.m_instances[j]);
					if (rawImage != null)
					{
						rawImage.texture = p_textures[j];
					}
					else
					{
						Debug.LogError("uMyGUI_TexturePicker: SetTextures: TexturePrefab must have a RawImage component attached (can be in children).");
					}
					if (this.m_buttonCallback != null)
					{
						Button button = this.TryFindComponent<Button>(this.m_instances[j]);
						if (button != null)
						{
							int indexCopy = j;
							button.onClick.AddListener(delegate
							{
								this.m_buttonCallback(indexCopy);
							});
						}
					}
					num = component.anchoredPosition.x + this.m_elementSize;
					if (j == p_selectedIndex)
					{
						if (this.m_selectionPrefab != null)
						{
							this.m_selectionInstance = global::UnityEngine.Object.Instantiate<GameObject>(this.m_selectionPrefab);
							this.SetRectTransformPosition(this.m_selectionInstance.GetComponent<RectTransform>(), j, this.m_elementSize);
						}
						else
						{
							Debug.LogError("uMyGUI_TexturePicker: SetTextures: you have passed a non negative selection index '" + p_selectedIndex.ToString() + "', but the SelectionPrefab was not provided in the inspector or via script!");
						}
					}
				}
				this.RTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num - this.RTransform.rect.xMin + this.m_offsetEnd);
				return;
			}
			Debug.LogError("uMyGUI_TexturePicker: SetTextures: you must provide the TexturePrefab in the inspector or via script!");
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x000A9F81 File Offset: 0x000A8181
		private void OnDestroy()
		{
			this.m_buttonCallback = null;
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x000A9F8C File Offset: 0x000A818C
		private void SetRectTransformPosition(RectTransform p_transform, int p_positionIndex, float p_size)
		{
			p_transform.SetParent(this.RTransform, false);
			Vector2 anchoredPosition = p_transform.anchoredPosition;
			anchoredPosition.x += this.m_offsetStart + (float)p_positionIndex * (p_size + this.m_padding);
			p_transform.anchoredPosition = anchoredPosition;
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x000A9FD4 File Offset: 0x000A81D4
		private T TryFindComponent<T>(GameObject p_object) where T : Component
		{
			T t = p_object.GetComponent<T>();
			if (t == null)
			{
				T[] componentsInChildren = p_object.GetComponentsInChildren<T>(true);
				if (componentsInChildren.Length != 0)
				{
					t = componentsInChildren[0];
				}
			}
			return t;
		}

		// Token: 0x04001908 RID: 6408
		[SerializeField]
		private GameObject m_texturePrefab;

		// Token: 0x04001909 RID: 6409
		[SerializeField]
		private GameObject m_selectionPrefab;

		// Token: 0x0400190A RID: 6410
		[SerializeField]
		private float m_offsetStart;

		// Token: 0x0400190B RID: 6411
		[SerializeField]
		private float m_offsetEnd;

		// Token: 0x0400190C RID: 6412
		[SerializeField]
		private float m_padding = 4f;

		// Token: 0x0400190D RID: 6413
		[SerializeField]
		private Action<int> m_buttonCallback;

		// Token: 0x0400190E RID: 6414
		private Texture2D[] m_textures = new Texture2D[0];

		// Token: 0x0400190F RID: 6415
		private RectTransform m_rectTransform;

		// Token: 0x04001910 RID: 6416
		private float m_elementSize = 1f;

		// Token: 0x04001911 RID: 6417
		private GameObject m_selectionInstance;

		// Token: 0x04001912 RID: 6418
		private GameObject[] m_instances = new GameObject[0];
	}
}
