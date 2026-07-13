using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.PathFinding
{
	// Token: 0x02000A03 RID: 2563
	public class OcTreeNode
	{
		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x0600637B RID: 25467 RVA: 0x002E805C File Offset: 0x002E625C
		// (set) Token: 0x0600637C RID: 25468 RVA: 0x002E8064 File Offset: 0x002E6264
		private bool Marked { get; set; }

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x0600637D RID: 25469 RVA: 0x002E806D File Offset: 0x002E626D
		public bool HasChildren
		{
			get
			{
				return this._children != null;
			}
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x0600637E RID: 25470 RVA: 0x002E8078 File Offset: 0x002E6278
		public bool CanContainChildren
		{
			get
			{
				return this._depth < 3;
			}
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x0600637F RID: 25471 RVA: 0x002E8083 File Offset: 0x002E6283
		public int Depth
		{
			get
			{
				return this._depth;
			}
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x06006380 RID: 25472 RVA: 0x002E808B File Offset: 0x002E628B
		public float Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x06006381 RID: 25473 RVA: 0x002E8093 File Offset: 0x002E6293
		public Vector3 Center
		{
			get
			{
				return this._center;
			}
		}

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x06006382 RID: 25474 RVA: 0x002E809B File Offset: 0x002E629B
		public OcTreeNode Root
		{
			get
			{
				this._root.Marked = true;
				return this._root;
			}
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x06006383 RID: 25475 RVA: 0x002E80AF File Offset: 0x002E62AF
		public OcTreeNode Parent
		{
			get
			{
				this._parent.Marked = true;
				return this._parent;
			}
		}

		// Token: 0x06006384 RID: 25476 RVA: 0x002E80C3 File Offset: 0x002E62C3
		public OcTreeNode(float length, Vector3 center, int depth = 0)
		{
			this._center = center;
			this._length = length;
			this._depth = depth;
			this._root = this;
			this._parent = this;
			this.SetValues(length, center);
		}

		// Token: 0x06006385 RID: 25477 RVA: 0x002E80F6 File Offset: 0x002E62F6
		public OcTreeNode(OcTreeNode root, OcTreeNode parent, Bounds bounds, float length, int depth = 0)
		{
			this._depth = depth;
			this._root = root;
			this._parent = parent;
			this._center = bounds.center;
			this._length = length;
			this._bounds = bounds;
		}

		// Token: 0x06006386 RID: 25478 RVA: 0x002E8130 File Offset: 0x002E6330
		public OcTreeNode GetChildNode(Vector3 point)
		{
			if (!this.Contains(point))
			{
				return null;
			}
			this.Marked = true;
			if (this._children == null && this.CanContainChildren)
			{
				this.CreateChildren();
			}
			if (this._children != null)
			{
				for (int i = 0; i < this._children.Length; i++)
				{
					this._children[i].Marked = true;
					if (this._children[i].Contains(point))
					{
						return this._children[i];
					}
				}
			}
			return null;
		}

		// Token: 0x06006387 RID: 25479 RVA: 0x002E81A8 File Offset: 0x002E63A8
		public bool Contains(Vector3 p)
		{
			return this._bounds.Contains(p);
		}

		// Token: 0x06006388 RID: 25480 RVA: 0x002E81B6 File Offset: 0x002E63B6
		public bool Intersects(ref Bounds b)
		{
			return this._bounds.Intersects(b);
		}

		// Token: 0x06006389 RID: 25481 RVA: 0x002E81CC File Offset: 0x002E63CC
		private void SetValues(float lengthVal, Vector3 centerVal)
		{
			this._center = centerVal;
			this._length = lengthVal;
			Vector3 vector = new Vector3(lengthVal, lengthVal, lengthVal);
			this._bounds = new Bounds(this._center, vector);
		}

		// Token: 0x0600638A RID: 25482 RVA: 0x002E8204 File Offset: 0x002E6404
		private void CreateChildren()
		{
			this._children = new OcTreeNode[8];
			float num = this._length * 0.25f;
			float num2 = this._length * 0.5f;
			Vector3 vector = new Vector3(num2, num2, num2);
			Bounds[] array = new Bounds[]
			{
				new Bounds(this._center + new Vector3(-num, num, -num), vector),
				new Bounds(this._center + new Vector3(num, num, -num), vector),
				new Bounds(this._center + new Vector3(-num, num, num), vector),
				new Bounds(this._center + new Vector3(num, num, num), vector),
				new Bounds(this._center + new Vector3(-num, -num, -num), vector),
				new Bounds(this._center + new Vector3(num, -num, -num), vector),
				new Bounds(this._center + new Vector3(-num, -num, num), vector),
				new Bounds(this._center + new Vector3(num, -num, num), vector)
			};
			for (int i = 0; i < this._children.Length; i++)
			{
				this._children[i] = new OcTreeNode(this._root, this, array[i], num2, this._depth + 1);
			}
		}

		// Token: 0x0600638B RID: 25483 RVA: 0x002E8394 File Offset: 0x002E6594
		public void DrawAllBounds(bool forceAll = false)
		{
			float num = (float)(this._depth / 3);
			Gizmos.color = new Color(0f, 0f, 1f - num);
			if (this.Marked || forceAll)
			{
				Bounds bounds = new Bounds(this._center, new Vector3(this._length, this._length, this._length));
				Gizmos.DrawWireCube(bounds.center, bounds.size);
			}
			if (this._children != null)
			{
				for (int i = 0; i < this._children.Length; i++)
				{
					this._children[i].DrawAllBounds(forceAll);
				}
			}
			Gizmos.color = Color.white;
		}

		// Token: 0x0600638C RID: 25484 RVA: 0x002E843C File Offset: 0x002E663C
		public void DrawImmediateBounds()
		{
			float num = (float)(this._depth / 3);
			Gizmos.color = new Color(0f, 0f, 1f - num);
			Bounds bounds = new Bounds(this._center, new Vector3(this._length, this._length, this._length));
			Gizmos.DrawWireCube(bounds.center, bounds.size);
		}

		// Token: 0x0600638D RID: 25485 RVA: 0x002E84A8 File Offset: 0x002E66A8
		public void DrawChildrenNodes(int depth)
		{
			if (this._children == null)
			{
				this.CreateChildren();
			}
			foreach (OcTreeNode ocTreeNode in this._children)
			{
				ocTreeNode.DrawImmediateBounds();
				if (ocTreeNode.Depth < depth)
				{
					ocTreeNode.DrawChildrenNodes(depth);
				}
			}
		}

		// Token: 0x04004619 RID: 17945
		private const int MAX_DEPTH = 3;

		// Token: 0x0400461B RID: 17947
		private Bounds _bounds;

		// Token: 0x0400461C RID: 17948
		private Vector3 _center;

		// Token: 0x0400461D RID: 17949
		private int _depth;

		// Token: 0x0400461E RID: 17950
		private float _length;

		// Token: 0x0400461F RID: 17951
		private OcTreeNode _root;

		// Token: 0x04004620 RID: 17952
		private OcTreeNode _parent;

		// Token: 0x04004621 RID: 17953
		private OcTreeNode[] _children;
	}
}
