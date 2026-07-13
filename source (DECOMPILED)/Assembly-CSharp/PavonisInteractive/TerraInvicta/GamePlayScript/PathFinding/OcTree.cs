using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.PathFinding
{
	// Token: 0x02000A02 RID: 2562
	public class OcTree
	{
		// Token: 0x06006374 RID: 25460 RVA: 0x002E7BF0 File Offset: 0x002E5DF0
		public OcTreeNode RandomNode()
		{
			int num = TIUtilities.RandomRange(0, this._navVolume.GetLength(0));
			int num2 = TIUtilities.RandomRange(0, this._navVolume.GetLength(1));
			int num3 = TIUtilities.RandomRange(0, this._navVolume.GetLength(2));
			return this._navVolume[num, num2, num3];
		}

		// Token: 0x06006375 RID: 25461 RVA: 0x002E7C44 File Offset: 0x002E5E44
		public OcTree(int volumeSize, float baseNodeSize, Vector3 center)
		{
			this.BASE_MAP_SIZE = volumeSize;
			this.BASE_NODE_SIZE = baseNodeSize;
			this._navVolume = new OcTreeNode[this.BASE_MAP_SIZE, this.BASE_MAP_SIZE, this.BASE_MAP_SIZE];
			Vector3 vector = new Vector3(this.BASE_NODE_SIZE * ((float)(-(float)this.BASE_MAP_SIZE) * 0.5f), this.BASE_NODE_SIZE * ((float)(-(float)this.BASE_MAP_SIZE) * 0.5f), this.BASE_NODE_SIZE * ((float)(-(float)this.BASE_MAP_SIZE) * 0.5f));
			this._offset = center;
			for (int i = 0; i < this.BASE_MAP_SIZE; i++)
			{
				for (int j = 0; j < this.BASE_MAP_SIZE; j++)
				{
					for (int k = 0; k < this.BASE_MAP_SIZE; k++)
					{
						this._navVolume[i, j, k] = new OcTreeNode(this.BASE_NODE_SIZE, vector + this._offset, 0);
						this._offset.z = this._offset.z + this.BASE_NODE_SIZE;
					}
					this._offset.y = this._offset.y + this.BASE_NODE_SIZE;
					this._offset.z = center.z;
				}
				this._offset.x = this._offset.x + this.BASE_NODE_SIZE;
				this._offset.y = center.y;
			}
			this._offset = center;
		}

		// Token: 0x06006376 RID: 25462 RVA: 0x002E7D98 File Offset: 0x002E5F98
		public bool IsValidPosition(Vector3 position, out int x, out int y, out int z)
		{
			x = (int)Math.Round((double)((position.x - this._offset.x) / this.BASE_NODE_SIZE)) + (int)((float)this.BASE_MAP_SIZE * 0.5f);
			y = (int)Math.Round((double)((position.y - this._offset.y) / this.BASE_NODE_SIZE)) + (int)((float)this.BASE_MAP_SIZE * 0.5f);
			z = (int)Math.Round((double)((position.z - this._offset.z) / this.BASE_NODE_SIZE)) + (int)((float)this.BASE_MAP_SIZE * 0.5f);
			return x >= 0 && x < this._navVolume.GetLength(0) && y >= 0 && y < this._navVolume.GetLength(1) && z >= 0 && z < this._navVolume.GetLength(2);
		}

		// Token: 0x06006377 RID: 25463 RVA: 0x002E7E80 File Offset: 0x002E6080
		public OcTreeNode GetChildNodeAtPosition(Vector3 position, int depth)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (!this.IsValidPosition(position, out num, out num2, out num3))
			{
				return null;
			}
			OcTreeNode ocTreeNode = this._navVolume[num, num2, num3].GetChildNode(position);
			if (ocTreeNode != null)
			{
				while (ocTreeNode.Depth > depth)
				{
					OcTreeNode childNode = ocTreeNode.GetChildNode(position);
					if (childNode == null)
					{
						break;
					}
					ocTreeNode = childNode;
				}
			}
			return ocTreeNode;
		}

		// Token: 0x06006378 RID: 25464 RVA: 0x002E7ED8 File Offset: 0x002E60D8
		public OcTreeNode GetChildNodeAtPosition(Vector3 position, OcTree.DepthPriority priority)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (!this.IsValidPosition(position, out num, out num2, out num3))
			{
				return null;
			}
			OcTreeNode ocTreeNode = null;
			switch (priority)
			{
			case OcTree.DepthPriority.Highest:
				ocTreeNode = this._navVolume[num, num2, num3].Root;
				break;
			case OcTree.DepthPriority.Lowest:
				ocTreeNode = this._navVolume[num, num2, num3];
				if (ocTreeNode != null)
				{
					while (ocTreeNode.CanContainChildren)
					{
						OcTreeNode childNode = ocTreeNode.GetChildNode(position);
						if (childNode == null)
						{
							break;
						}
						ocTreeNode = childNode;
					}
				}
				break;
			case OcTree.DepthPriority.LowestAvailable:
				ocTreeNode = this._navVolume[num, num2, num3];
				if (ocTreeNode != null)
				{
					if (!ocTreeNode.HasChildren)
					{
						return ocTreeNode;
					}
					while (ocTreeNode.HasChildren)
					{
						ocTreeNode = ocTreeNode.GetChildNode(position);
					}
				}
				break;
			}
			return ocTreeNode;
		}

		// Token: 0x06006379 RID: 25465 RVA: 0x002E7F84 File Offset: 0x002E6184
		public void DrawGizmos(bool forceAll = false)
		{
			if (this._navVolume != null)
			{
				for (int i = 0; i < this.BASE_MAP_SIZE; i++)
				{
					for (int j = 0; j < this.BASE_MAP_SIZE; j++)
					{
						for (int k = 0; k < this.BASE_MAP_SIZE; k++)
						{
							this._navVolume[i, j, k].DrawAllBounds(forceAll);
						}
					}
				}
			}
		}

		// Token: 0x0600637A RID: 25466 RVA: 0x002E7FE0 File Offset: 0x002E61E0
		public void DrawGizmos(int COUNT, int depth = 0)
		{
			if (this._navVolume != null)
			{
				int num = 0;
				for (int i = 0; i < this.BASE_MAP_SIZE; i++)
				{
					for (int j = 0; j < this.BASE_MAP_SIZE; j++)
					{
						for (int k = 0; k < this.BASE_MAP_SIZE; k++)
						{
							if (num >= COUNT)
							{
								return;
							}
							OcTreeNode ocTreeNode = this._navVolume[i, j, k];
							ocTreeNode.DrawImmediateBounds();
							if (ocTreeNode.Depth < depth)
							{
								ocTreeNode.DrawChildrenNodes(depth);
							}
							num++;
						}
					}
				}
			}
		}

		// Token: 0x04004615 RID: 17941
		private readonly int BASE_MAP_SIZE;

		// Token: 0x04004616 RID: 17942
		private readonly float BASE_NODE_SIZE;

		// Token: 0x04004617 RID: 17943
		private Vector3 _offset;

		// Token: 0x04004618 RID: 17944
		private OcTreeNode[,,] _navVolume;

		// Token: 0x02001397 RID: 5015
		public enum DepthPriority
		{
			// Token: 0x0400716D RID: 29037
			Highest,
			// Token: 0x0400716E RID: 29038
			Lowest,
			// Token: 0x0400716F RID: 29039
			LowestAvailable
		}
	}
}
