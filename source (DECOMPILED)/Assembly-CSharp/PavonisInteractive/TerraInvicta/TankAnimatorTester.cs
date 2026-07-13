using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000824 RID: 2084
	public class TankAnimatorTester : MonoBehaviour
	{
		// Token: 0x06004A92 RID: 19090 RVA: 0x001F0CB3 File Offset: 0x001EEEB3
		public void GetAllTankAnimatorsInScene()
		{
			this.tankAnimators = new List<Animator>();
			this.tankAnimators.AddRange(global::UnityEngine.Object.FindObjectsOfType<Animator>());
		}

		// Token: 0x06004A93 RID: 19091 RVA: 0x001F0CD0 File Offset: 0x001EEED0
		public void ResetAllTriggers()
		{
			for (int i = 0; i < this.tankAnimators.Count; i++)
			{
				this.tankAnimators[i].ResetTrigger("Idle");
				this.tankAnimators[i].ResetTrigger("Move");
				this.tankAnimators[i].ResetTrigger("Turn Left");
				this.tankAnimators[i].ResetTrigger("Turn Right");
				this.tankAnimators[i].ResetTrigger("Destroyed");
				this.tankAnimators[i].ResetTrigger("Damaged");
				this.tankAnimators[i].ResetTrigger("Attack 1");
			}
		}

		// Token: 0x06004A94 RID: 19092 RVA: 0x001F0D94 File Offset: 0x001EEF94
		public void Idle()
		{
			for (int i = 0; i < this.tankAnimators.Count; i++)
			{
				this.tankAnimators[i].SetTrigger("Idle");
			}
		}

		// Token: 0x06004A95 RID: 19093 RVA: 0x001F0DD0 File Offset: 0x001EEFD0
		public void Move()
		{
			for (int i = 0; i < this.tankAnimators.Count; i++)
			{
				this.tankAnimators[i].SetTrigger("Move");
			}
		}

		// Token: 0x06004A96 RID: 19094 RVA: 0x001F0E0C File Offset: 0x001EF00C
		public void TurnLeft()
		{
			for (int i = 0; i < this.tankAnimators.Count; i++)
			{
				this.tankAnimators[i].SetTrigger("Turn Left");
			}
		}

		// Token: 0x06004A97 RID: 19095 RVA: 0x001F0E48 File Offset: 0x001EF048
		public void TurnRight()
		{
			for (int i = 0; i < this.tankAnimators.Count; i++)
			{
				this.tankAnimators[i].SetTrigger("Turn Right");
			}
		}

		// Token: 0x06004A98 RID: 19096 RVA: 0x001F0E84 File Offset: 0x001EF084
		public void Destroyed()
		{
			for (int i = 0; i < this.tankAnimators.Count; i++)
			{
				this.tankAnimators[i].SetTrigger("Destroyed");
			}
		}

		// Token: 0x06004A99 RID: 19097 RVA: 0x001F0EC0 File Offset: 0x001EF0C0
		public void Damaged()
		{
			for (int i = 0; i < this.tankAnimators.Count; i++)
			{
				this.tankAnimators[i].SetTrigger("Damaged");
			}
		}

		// Token: 0x06004A9A RID: 19098 RVA: 0x001F0EFC File Offset: 0x001EF0FC
		public void Attack()
		{
			for (int i = 0; i < this.tankAnimators.Count; i++)
			{
				this.tankAnimators[i].SetTrigger("Attack 1");
			}
		}

		// Token: 0x04002B26 RID: 11046
		[SerializeField]
		private List<Animator> tankAnimators;

		// Token: 0x04002B27 RID: 11047
		private const string IDLE = "Idle";

		// Token: 0x04002B28 RID: 11048
		private const string MOVE = "Move";

		// Token: 0x04002B29 RID: 11049
		private const string TURN_LEFT = "Turn Left";

		// Token: 0x04002B2A RID: 11050
		private const string TURN_RIGHT = "Turn Right";

		// Token: 0x04002B2B RID: 11051
		private const string DESTROYED = "Destroyed";

		// Token: 0x04002B2C RID: 11052
		private const string DAMAGED = "Damaged";

		// Token: 0x04002B2D RID: 11053
		private const string ATTACK_1 = "Attack 1";
	}
}
