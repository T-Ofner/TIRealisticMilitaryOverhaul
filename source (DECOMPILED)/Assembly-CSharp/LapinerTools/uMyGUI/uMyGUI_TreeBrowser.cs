using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LapinerTools.uMyGUI
{
	// Token: 0x02000528 RID: 1320
	public class uMyGUI_TreeBrowser : MonoBehaviour
	{
		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060020DA RID: 8410 RVA: 0x000AA041 File Offset: 0x000A8241
		// (set) Token: 0x060020DB RID: 8411 RVA: 0x000AA049 File Offset: 0x000A8249
		public GameObject InnerNodePrefab
		{
			get
			{
				return this.m_innerNodePrefab;
			}
			set
			{
				this.m_innerNodePrefab = value;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x000AA052 File Offset: 0x000A8252
		// (set) Token: 0x060020DD RID: 8413 RVA: 0x000AA05A File Offset: 0x000A825A
		public GameObject LeafNodePrefab
		{
			get
			{
				return this.m_leafNodePrefab;
			}
			set
			{
				this.m_leafNodePrefab = value;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060020DE RID: 8414 RVA: 0x000AA063 File Offset: 0x000A8263
		// (set) Token: 0x060020DF RID: 8415 RVA: 0x000AA06B File Offset: 0x000A826B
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

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x000AA074 File Offset: 0x000A8274
		// (set) Token: 0x060020E1 RID: 8417 RVA: 0x000AA07C File Offset: 0x000A827C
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

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060020E2 RID: 8418 RVA: 0x000AA085 File Offset: 0x000A8285
		// (set) Token: 0x060020E3 RID: 8419 RVA: 0x000AA08D File Offset: 0x000A828D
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

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060020E4 RID: 8420 RVA: 0x000AA096 File Offset: 0x000A8296
		// (set) Token: 0x060020E5 RID: 8421 RVA: 0x000AA09E File Offset: 0x000A829E
		public float IndentSize
		{
			get
			{
				return this.m_indentSize;
			}
			set
			{
				this.m_indentSize = value;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060020E6 RID: 8422 RVA: 0x000AA0A7 File Offset: 0x000A82A7
		// (set) Token: 0x060020E7 RID: 8423 RVA: 0x000AA0AF File Offset: 0x000A82AF
		public float ForcedEntryHeight
		{
			get
			{
				return this.m_forcedEntryHeight;
			}
			set
			{
				this.m_forcedEntryHeight = value;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060020E8 RID: 8424 RVA: 0x000AA0B8 File Offset: 0x000A82B8
		// (set) Token: 0x060020E9 RID: 8425 RVA: 0x000AA0C0 File Offset: 0x000A82C0
		public bool UseExplicitNavigation
		{
			get
			{
				return this.m_useExplicitNavigation;
			}
			set
			{
				this.m_useExplicitNavigation = value;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060020EA RID: 8426 RVA: 0x000AA0C9 File Offset: 0x000A82C9
		// (set) Token: 0x060020EB RID: 8427 RVA: 0x000AA0D1 File Offset: 0x000A82D1
		public float NavScrollSpeed
		{
			get
			{
				return this.m_navScrollSpeed;
			}
			set
			{
				this.m_navScrollSpeed = value;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060020EC RID: 8428 RVA: 0x000AA0DA File Offset: 0x000A82DA
		// (set) Token: 0x060020ED RID: 8429 RVA: 0x000AA0E2 File Offset: 0x000A82E2
		public float NavScrollSmooth
		{
			get
			{
				return this.m_navScrollSmooth;
			}
			set
			{
				this.m_navScrollSmooth = value;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060020EE RID: 8430 RVA: 0x000AA0EB File Offset: 0x000A82EB
		public ScrollRect ParentScroller
		{
			get
			{
				return this.m_parentScroller;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060020EF RID: 8431 RVA: 0x000AA0F4 File Offset: 0x000A82F4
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

		// Token: 0x060020F0 RID: 8432 RVA: 0x000AA125 File Offset: 0x000A8325
		public void BuildTree(uMyGUI_TreeBrowser.Node[] p_rootNodes)
		{
			this.BuildTree(p_rootNodes, 0, 0);
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x000AA130 File Offset: 0x000A8330
		public void BuildTree(uMyGUI_TreeBrowser.Node[] p_rootNodes, int p_insertAt, int p_indentLevel)
		{
			if (this.m_innerNodePrefab != null && this.m_leafNodePrefab != null)
			{
				List<uMyGUI_TreeBrowser.InternalNode> list = new List<uMyGUI_TreeBrowser.InternalNode>();
				float num = 0f;
				float num2 = ((this.m_nodes.Count >= p_insertAt && p_insertAt > 0) ? this.m_nodes[p_insertAt - 1].m_minY : (-this.m_offsetStart));
				for (int i = 0; i < p_rootNodes.Length; i++)
				{
					if (p_rootNodes[i] != null)
					{
						bool flag = p_rootNodes[i].Children != null && p_rootNodes[i].Children.Length != 0;
						GameObject gameObject;
						if (flag)
						{
							gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.m_innerNodePrefab);
						}
						else
						{
							gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.m_leafNodePrefab);
						}
						RectTransform component = gameObject.GetComponent<RectTransform>();
						if (this.m_forcedEntryHeight != 0f)
						{
							component.sizeDelta = new Vector2(component.sizeDelta.x, this.m_forcedEntryHeight);
						}
						float height = component.rect.height;
						if (p_rootNodes[i].SendMessageData != null)
						{
							if (!gameObject.activeInHierarchy)
							{
								Debug.LogError("uMyGUI_TreeBrowser: BuildTree: node has SendMessageData set, but instance is inactive! SendMessage call will fail! Make your prefab active!");
							}
							gameObject.SendMessage("uMyGUI_TreeBrowser_InitNode", p_rootNodes[i].SendMessageData);
						}
						uMyGUI_TreeBrowser.InternalNode internalNode = new uMyGUI_TreeBrowser.InternalNode(p_rootNodes[i], gameObject, p_indentLevel);
						list.Add(internalNode);
						if (flag)
						{
							this.SetupInnerNode(internalNode);
						}
						else
						{
							this.SetupLeafNode(internalNode);
						}
						num2 = this.SetRectTransformPosition(component, num2, height, p_indentLevel);
						internalNode.m_minY = component.anchoredPosition.y - height;
						num = internalNode.m_minY;
						if (this.OnNodeInstantiate != null)
						{
							this.OnNodeInstantiate(this, new uMyGUI_TreeBrowser.NodeInstantiateEventArgs(p_rootNodes[i], gameObject));
						}
					}
				}
				if (p_insertAt < this.m_nodes.Count)
				{
					float num3;
					if (p_insertAt == 0)
					{
						num3 = num;
					}
					else
					{
						num3 = num - this.m_nodes[p_insertAt - 1].m_minY;
					}
					this.UpdateNodePosition(p_insertAt, num3);
				}
				if (p_insertAt < this.m_nodes.Count)
				{
					this.m_nodes.InsertRange(p_insertAt, list);
				}
				else
				{
					this.m_nodes.AddRange(list);
				}
				if (this.m_nodes.Count > 0)
				{
					this.RTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Abs(this.m_nodes[this.m_nodes.Count - 1].m_minY - this.RTransform.rect.yMax - this.m_offsetEnd));
				}
				if (this.m_useExplicitNavigation)
				{
					this.SetExplicitNavigationTargets();
					return;
				}
			}
			else
			{
				Debug.LogError("uMyGUI_TreeBrowser: BuildTree: you must provide the InnerNodePrefab and LeafNodePrefab in the inspector or via script!");
			}
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x000AA3A8 File Offset: 0x000A85A8
		public void Clear()
		{
			for (int i = 0; i < this.m_nodes.Count; i++)
			{
				global::UnityEngine.Object.Destroy(this.m_nodes[i].m_instance);
			}
			this.m_nodes.Clear();
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x000AA3EC File Offset: 0x000A85EC
		private void Start()
		{
			this.m_parentScroller = base.GetComponentInParent<ScrollRect>();
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x000AA3FC File Offset: 0x000A85FC
		private void LateUpdate()
		{
			if (this.m_parentScroller == null)
			{
				return;
			}
			EventSystem current = EventSystem.current;
			GameObject currentSelectedGameObject;
			if (current != null && (currentSelectedGameObject = current.currentSelectedGameObject) != null && currentSelectedGameObject.transform.IsChildOf(base.transform))
			{
				if (currentSelectedGameObject != this.m_lastSelectedGO)
				{
					this.m_lastSelectedGO = currentSelectedGameObject;
					Transform transform = currentSelectedGameObject.transform;
					while (transform.parent != base.transform && transform.parent != null)
					{
						transform = transform.parent;
					}
					RectTransform component = transform.GetComponent<RectTransform>();
					if (component == null)
					{
						return;
					}
					Vector3[] array = new Vector3[4];
					component.GetWorldCorners(array);
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = this.m_parentScroller.transform.InverseTransformPoint(array[i]);
					}
					Vector3 vector = Vector3.Min(Vector3.Min(array[0], array[1]), Vector3.Min(array[2], array[3]));
					Vector3 vector2 = Vector3.Max(Vector3.Max(array[0], array[1]), Vector3.Max(array[2], array[3]));
					this.m_parentScroller.GetComponent<RectTransform>().GetLocalCorners(array);
					Vector3 vector3 = Vector3.Min(Vector3.Min(array[0], array[1]), Vector3.Min(array[2], array[3]));
					Vector3 vector4 = Vector3.Max(Vector3.Max(array[0], array[1]), Vector3.Max(array[2], array[3]));
					if (vector.y < vector3.y)
					{
						if (this.m_parentScroller.verticalNormalizedPosition >= 1f)
						{
							this.m_parentScroller.verticalNormalizedPosition = 0.999f;
						}
						this.m_parentScroller.velocity = Vector3.up * Mathf.Max(5f, this.m_navScrollSpeed * ((this.m_navScrollSmooth != 0f) ? ((vector3.y - vector.y) / this.m_navScrollSmooth) : 1f));
						this.m_lastSelectedGO = null;
						return;
					}
					if (vector2.y > vector4.y)
					{
						if (this.m_parentScroller.verticalNormalizedPosition <= 0f)
						{
							this.m_parentScroller.verticalNormalizedPosition = 0.001f;
						}
						this.m_parentScroller.velocity = Vector3.down * Mathf.Max(5f, this.m_navScrollSpeed * ((this.m_navScrollSmooth != 0f) ? ((vector2.y - vector4.y) / this.m_navScrollSmooth) : 1f));
						this.m_lastSelectedGO = null;
						return;
					}
				}
			}
			else
			{
				this.m_lastSelectedGO = null;
			}
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x000AA6F0 File Offset: 0x000A88F0
		private void OnDestroy()
		{
			this.OnInnerNodeClick = null;
			this.OnLeafNodeClick = null;
			this.OnNodeInstantiate = null;
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x000AA708 File Offset: 0x000A8908
		private void SetExplicitNavigationTargets()
		{
			if (this.m_nodes.Count > 2)
			{
				RectTransform rectTransform = this.m_nodes[0].m_transform;
				RectTransform rectTransform2 = this.m_nodes[1].m_transform;
				Selectable[] array = rectTransform.GetComponentsInChildren<Selectable>();
				Selectable[] array2 = rectTransform2.GetComponentsInChildren<Selectable>();
				this.SetAutomaticNavigation(this.m_nodes[0].m_transform);
				this.SetAutomaticNavigation(this.m_nodes[this.m_nodes.Count - 1].m_transform);
				for (int i = 1; i < this.m_nodes.Count - 1; i++)
				{
					global::UnityEngine.Object @object = rectTransform;
					rectTransform = rectTransform2;
					rectTransform2 = this.m_nodes[i + 1].m_transform;
					Selectable[] array3 = array;
					array = array2;
					array2 = rectTransform2.GetComponentsInChildren<Selectable>();
					if (@object != null && rectTransform != null && rectTransform2 != null && array3.Length == array.Length && array2.Length == array.Length)
					{
						for (int j = 0; j < array.Length; j++)
						{
							Navigation navigation = array[j].navigation;
							navigation.mode = Navigation.Mode.Explicit;
							navigation.selectOnUp = array3[j];
							navigation.selectOnDown = array2[j];
							array[j].navigation = navigation;
						}
					}
				}
			}
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x000AA850 File Offset: 0x000A8A50
		private void SetAutomaticNavigation(RectTransform p_nodeTransform)
		{
			if (p_nodeTransform != null)
			{
				Selectable[] componentsInChildren = p_nodeTransform.GetComponentsInChildren<Selectable>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					Navigation navigation = componentsInChildren[i].navigation;
					navigation.mode = Navigation.Mode.Automatic;
					componentsInChildren[i].navigation = navigation;
				}
			}
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x000AA898 File Offset: 0x000A8A98
		private float SetRectTransformPosition(RectTransform p_transform, float p_currY, float p_size, int p_indentLevel)
		{
			p_transform.SetParent(this.RTransform, false);
			Vector2 anchoredPosition = p_transform.anchoredPosition;
			anchoredPosition.x += (float)p_indentLevel * this.m_indentSize;
			anchoredPosition.y += p_currY;
			p_currY -= this.m_padding + p_size;
			p_transform.anchoredPosition = anchoredPosition;
			return p_currY;
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x000AA8F0 File Offset: 0x000A8AF0
		private void UpdateNodePosition(int p_startIndex, float p_moveDist)
		{
			for (int i = p_startIndex; i < this.m_nodes.Count; i++)
			{
				Vector2 anchoredPosition = this.m_nodes[i].m_transform.anchoredPosition;
				anchoredPosition.y += p_moveDist;
				this.m_nodes[i].m_transform.anchoredPosition = anchoredPosition;
				this.m_nodes[i].m_minY = anchoredPosition.y - this.m_nodes[i].m_transform.rect.height;
			}
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x000AA988 File Offset: 0x000A8B88
		private void SetupInnerNode(uMyGUI_TreeBrowser.InternalNode p_node)
		{
			if (p_node.m_instance.GetComponent<Button>() != null)
			{
				p_node.m_instance.GetComponent<Button>().onClick.AddListener(delegate
				{
					this.ToggleInnerNodeFoldout(p_node);
				});
				return;
			}
			if (p_node.m_instance.GetComponent<Toggle>() != null)
			{
				p_node.m_instance.GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool p_isOn)
				{
					this.ToggleInnerNodeFoldout(p_node);
				});
				return;
			}
			Debug.LogError("uMyGUI_TreeBrowser: BuildTree: the inner node prefabs must have either a Button or a Toggle script attached to the root. Otherwise they cannot fold out!");
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x000AAA34 File Offset: 0x000A8C34
		private void SetupLeafNode(uMyGUI_TreeBrowser.InternalNode p_node)
		{
			if (p_node.m_instance.GetComponent<Button>() != null)
			{
				p_node.m_instance.GetComponent<Button>().onClick.AddListener(delegate
				{
					this.SafeCallOnLeafNodeClick(p_node);
				});
			}
			else if (p_node.m_instance.GetComponent<Toggle>() != null)
			{
				p_node.m_instance.GetComponent<Toggle>().onValueChanged.AddListener(delegate(bool p_isOn)
				{
					this.SafeCallOnLeafNodeClick(p_node);
				});
			}
			EventTrigger eventTrigger = p_node.m_instance.GetComponent<EventTrigger>();
			if (eventTrigger == null)
			{
				eventTrigger = p_node.m_instance.AddComponent<EventTrigger>();
			}
			EventTrigger.Entry entry = new EventTrigger.Entry();
			entry.eventID = EventTriggerType.PointerDown;
			EventTrigger.TriggerEvent triggerEvent = new EventTrigger.TriggerEvent();
			triggerEvent.AddListener(delegate(BaseEventData p_downEvent)
			{
				this.SafeCallOnLeafNodePointerDown(p_node);
			});
			entry.callback = triggerEvent;
			if (eventTrigger.triggers == null)
			{
				eventTrigger.triggers = new List<EventTrigger.Entry>();
			}
			eventTrigger.triggers.Add(entry);
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x000AAB4C File Offset: 0x000A8D4C
		private void ToggleInnerNodeFoldout(uMyGUI_TreeBrowser.InternalNode p_node)
		{
			int num = this.m_nodes.IndexOf(p_node);
			p_node.m_isFoldout = !p_node.m_isFoldout;
			if (p_node.m_isFoldout)
			{
				this.BuildTree(p_node.m_node.Children, num + 1, p_node.m_indentLevel + 1);
			}
			else
			{
				float num2 = 0f;
				for (int i = 0; i < p_node.m_node.Children.Length; i++)
				{
					int num3 = num + p_node.m_node.Children.Length - i;
					uMyGUI_TreeBrowser.InternalNode internalNode = this.m_nodes[num3];
					num2 += internalNode.m_transform.rect.height;
					if (i + 1 < p_node.m_node.Children.Length)
					{
						num2 += this.m_padding;
					}
					if (internalNode.m_isFoldout)
					{
						this.ToggleInnerNodeFoldout(internalNode);
					}
					this.m_nodes.RemoveAt(num3);
					global::UnityEngine.Object.Destroy(internalNode.m_instance);
				}
				this.UpdateNodePosition(num + 1, num2);
				this.RTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, this.RTransform.sizeDelta.y - num2);
			}
			if (this.OnInnerNodeClick != null)
			{
				this.OnInnerNodeClick(this, new uMyGUI_TreeBrowser.NodeClickEventArgs(p_node.m_node));
			}
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x000AAC85 File Offset: 0x000A8E85
		private void SafeCallOnLeafNodePointerDown(uMyGUI_TreeBrowser.InternalNode p_node)
		{
			if (this.OnLeafNodePointerDown != null)
			{
				this.OnLeafNodePointerDown(this, new uMyGUI_TreeBrowser.NodeClickEventArgs(p_node.m_node));
			}
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x000AACA6 File Offset: 0x000A8EA6
		private void SafeCallOnLeafNodeClick(uMyGUI_TreeBrowser.InternalNode p_node)
		{
			if (this.OnLeafNodeClick != null)
			{
				this.OnLeafNodeClick(this, new uMyGUI_TreeBrowser.NodeClickEventArgs(p_node.m_node));
			}
		}

		// Token: 0x04001913 RID: 6419
		[SerializeField]
		private GameObject m_innerNodePrefab;

		// Token: 0x04001914 RID: 6420
		[SerializeField]
		private GameObject m_leafNodePrefab;

		// Token: 0x04001915 RID: 6421
		[SerializeField]
		private float m_offsetStart;

		// Token: 0x04001916 RID: 6422
		[SerializeField]
		private float m_offsetEnd;

		// Token: 0x04001917 RID: 6423
		[SerializeField]
		private float m_padding = 4f;

		// Token: 0x04001918 RID: 6424
		[SerializeField]
		private float m_indentSize = 20f;

		// Token: 0x04001919 RID: 6425
		[SerializeField]
		private float m_forcedEntryHeight;

		// Token: 0x0400191A RID: 6426
		[SerializeField]
		private bool m_useExplicitNavigation;

		// Token: 0x0400191B RID: 6427
		[SerializeField]
		private float m_navScrollSpeed = 200f;

		// Token: 0x0400191C RID: 6428
		[SerializeField]
		private float m_navScrollSmooth = 20f;

		// Token: 0x0400191D RID: 6429
		private ScrollRect m_parentScroller;

		// Token: 0x0400191E RID: 6430
		public EventHandler<uMyGUI_TreeBrowser.NodeClickEventArgs> OnInnerNodeClick;

		// Token: 0x0400191F RID: 6431
		public EventHandler<uMyGUI_TreeBrowser.NodeClickEventArgs> OnLeafNodeClick;

		// Token: 0x04001920 RID: 6432
		public EventHandler<uMyGUI_TreeBrowser.NodeClickEventArgs> OnLeafNodePointerDown;

		// Token: 0x04001921 RID: 6433
		public EventHandler<uMyGUI_TreeBrowser.NodeInstantiateEventArgs> OnNodeInstantiate;

		// Token: 0x04001922 RID: 6434
		private RectTransform m_rectTransform;

		// Token: 0x04001923 RID: 6435
		private List<uMyGUI_TreeBrowser.InternalNode> m_nodes = new List<uMyGUI_TreeBrowser.InternalNode>();

		// Token: 0x04001924 RID: 6436
		private GameObject m_lastSelectedGO;

		// Token: 0x02000C8A RID: 3210
		public class Node
		{
			// Token: 0x06006CB2 RID: 27826 RVA: 0x002FEE1B File Offset: 0x002FD01B
			public Node(object p_sendMessageData, uMyGUI_TreeBrowser.Node[] p_children)
			{
				this.SendMessageData = p_sendMessageData;
				this.Children = p_children;
			}

			// Token: 0x04004E60 RID: 20064
			public readonly object SendMessageData;

			// Token: 0x04004E61 RID: 20065
			public readonly uMyGUI_TreeBrowser.Node[] Children;
		}

		// Token: 0x02000C8B RID: 3211
		public class NodeClickEventArgs : EventArgs
		{
			// Token: 0x06006CB3 RID: 27827 RVA: 0x002FEE31 File Offset: 0x002FD031
			public NodeClickEventArgs(uMyGUI_TreeBrowser.Node p_clickedNode)
			{
				this.ClickedNode = p_clickedNode;
			}

			// Token: 0x04004E62 RID: 20066
			public readonly uMyGUI_TreeBrowser.Node ClickedNode;
		}

		// Token: 0x02000C8C RID: 3212
		public class NodeInstantiateEventArgs : EventArgs
		{
			// Token: 0x06006CB4 RID: 27828 RVA: 0x002FEE40 File Offset: 0x002FD040
			public NodeInstantiateEventArgs(uMyGUI_TreeBrowser.Node p_node, GameObject p_instance)
			{
				this.Node = p_node;
				this.Instance = p_instance;
			}

			// Token: 0x04004E63 RID: 20067
			public readonly uMyGUI_TreeBrowser.Node Node;

			// Token: 0x04004E64 RID: 20068
			public readonly GameObject Instance;
		}

		// Token: 0x02000C8D RID: 3213
		private class InternalNode
		{
			// Token: 0x06006CB5 RID: 27829 RVA: 0x002FEE56 File Offset: 0x002FD056
			public InternalNode(uMyGUI_TreeBrowser.Node p_node, GameObject p_instance, int p_indentLevel)
			{
				this.m_node = p_node;
				this.m_instance = p_instance;
				this.m_indentLevel = p_indentLevel;
				this.m_transform = this.m_instance.GetComponent<RectTransform>();
			}

			// Token: 0x04004E65 RID: 20069
			public readonly uMyGUI_TreeBrowser.Node m_node;

			// Token: 0x04004E66 RID: 20070
			public GameObject m_instance;

			// Token: 0x04004E67 RID: 20071
			public int m_indentLevel;

			// Token: 0x04004E68 RID: 20072
			public RectTransform m_transform;

			// Token: 0x04004E69 RID: 20073
			public bool m_isFoldout;

			// Token: 0x04004E6A RID: 20074
			public float m_minY;
		}
	}
}
