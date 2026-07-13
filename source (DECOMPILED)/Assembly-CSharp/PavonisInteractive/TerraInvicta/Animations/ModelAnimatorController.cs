using System;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Animations
{
	// Token: 0x02000AA3 RID: 2723
	public class ModelAnimatorController : MonoBehaviour
	{
		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x06006535 RID: 25909 RVA: 0x002F2214 File Offset: 0x002F0414
		// (set) Token: 0x06006536 RID: 25910 RVA: 0x002F221C File Offset: 0x002F041C
		public TerrestrialUnitModel unitModel { get; private set; }

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x06006537 RID: 25911 RVA: 0x002F2225 File Offset: 0x002F0425
		private bool canAnimate
		{
			get
			{
				return this.unitModel != null && this.unitModel.Animator != null;
			}
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x06006538 RID: 25912 RVA: 0x002F2248 File Offset: 0x002F0448
		private string loadedModelName
		{
			get
			{
				if (!(this.unitModel != null))
				{
					return string.Empty;
				}
				return this.unitModel.name;
			}
		}

		// Token: 0x06006539 RID: 25913 RVA: 0x002F226C File Offset: 0x002F046C
		private void OnEnable()
		{
			bool flag;
			if (this.canAnimate)
			{
				flag = this.unitModel.Animator.parameters.Any<AnimatorControllerParameter>((AnimatorControllerParameter x) => x.name == "Idle");
			}
			else
			{
				flag = false;
			}
			this.canIdle = flag;
			bool flag2;
			if (this.canAnimate)
			{
				flag2 = this.unitModel.Animator.parameters.Any<AnimatorControllerParameter>((AnimatorControllerParameter x) => x.name == "Damaged");
			}
			else
			{
				flag2 = false;
			}
			this.canDamaged = flag2;
			this.PlayAnimationState(this.currentState);
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x0600653A RID: 25914 RVA: 0x002F230F File Offset: 0x002F050F
		public ModelAnimatorController.AnimationState GetAnimationState
		{
			get
			{
				return this.currentState;
			}
		}

		// Token: 0x0600653B RID: 25915 RVA: 0x002F2318 File Offset: 0x002F0518
		public void PlayAnimationState(ModelAnimatorController.AnimationState state)
		{
			switch (state)
			{
			case ModelAnimatorController.AnimationState.Idle:
				this.PlayIdle(true);
				return;
			case ModelAnimatorController.AnimationState.Move:
				this.PlayMove(true);
				return;
			case ModelAnimatorController.AnimationState.TurnLeft:
				this.PlayTurnLeft(true);
				return;
			case ModelAnimatorController.AnimationState.TurnRight:
				this.PlayTurnRight(true);
				return;
			case ModelAnimatorController.AnimationState.Destroyed:
				this.PlayDestroyed(true);
				return;
			case ModelAnimatorController.AnimationState.Damaged:
				this.PlayDamaged(true);
				return;
			case ModelAnimatorController.AnimationState.Attack:
				this.PlayAttack(true);
				return;
			default:
				return;
			}
		}

		// Token: 0x0600653C RID: 25916 RVA: 0x002F2380 File Offset: 0x002F0580
		public void UpdateAnimatorController(GameObject prefab)
		{
			if (this.loadedModelName != prefab.name)
			{
				if (this.unitModel != null)
				{
					global::UnityEngine.Object.Destroy(this.unitModel.gameObject);
				}
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(prefab, base.transform);
				this.unitModel = gameObject.GetComponent<TerrestrialUnitModel>();
				if (this.unitModel == null)
				{
					this.unitModel = gameObject.AddComponent<TerrestrialUnitModel>();
				}
			}
		}

		// Token: 0x0600653D RID: 25917 RVA: 0x002F23F1 File Offset: 0x002F05F1
		public void PlayIdle(bool force)
		{
			if (this.canIdle && base.gameObject.activeInHierarchy && (this.currentState > ModelAnimatorController.AnimationState.Idle || force))
			{
				this.unitModel.Animator.SetTrigger("Idle");
			}
			this.currentState = ModelAnimatorController.AnimationState.Idle;
		}

		// Token: 0x0600653E RID: 25918 RVA: 0x002F2434 File Offset: 0x002F0634
		public void PlayMove(bool force)
		{
			if (this.canAnimate && base.gameObject.activeInHierarchy && (this.currentState != ModelAnimatorController.AnimationState.Move || force))
			{
				this.unitModel.Animator.SetTrigger("Move");
			}
			this.currentState = ModelAnimatorController.AnimationState.Move;
		}

		// Token: 0x0600653F RID: 25919 RVA: 0x002F2484 File Offset: 0x002F0684
		public void PlayDamaged(bool force)
		{
			if (this.canDamaged && base.gameObject.activeInHierarchy && (this.currentState != ModelAnimatorController.AnimationState.Damaged || force))
			{
				this.unitModel.Animator.SetTrigger("Damaged");
			}
			this.currentState = ModelAnimatorController.AnimationState.Damaged;
		}

		// Token: 0x06006540 RID: 25920 RVA: 0x002F24D4 File Offset: 0x002F06D4
		public void PlayDestroyed(bool force)
		{
			if (this.canAnimate && base.gameObject.activeInHierarchy && (this.currentState != ModelAnimatorController.AnimationState.Destroyed || force))
			{
				this.unitModel.Animator.SetTrigger("Destroyed");
			}
			this.currentState = ModelAnimatorController.AnimationState.Destroyed;
		}

		// Token: 0x06006541 RID: 25921 RVA: 0x002F2522 File Offset: 0x002F0722
		public void PlayTurnLeft(bool force)
		{
			if (this.canAnimate && base.gameObject.activeInHierarchy)
			{
				this.unitModel.Animator.SetTrigger("Turn Left");
			}
			this.currentState = ModelAnimatorController.AnimationState.TurnLeft;
		}

		// Token: 0x06006542 RID: 25922 RVA: 0x002F2555 File Offset: 0x002F0755
		public void PlayTurnRight(bool force)
		{
			if (this.canAnimate && base.gameObject.activeInHierarchy)
			{
				this.unitModel.Animator.SetTrigger("Turn Right");
			}
			this.currentState = ModelAnimatorController.AnimationState.TurnRight;
		}

		// Token: 0x06006543 RID: 25923 RVA: 0x002F2588 File Offset: 0x002F0788
		public void PlayAttack(bool force)
		{
			if (this.canAnimate && base.gameObject.activeInHierarchy && (this.currentState != ModelAnimatorController.AnimationState.Attack || force))
			{
				int integer = this.unitModel.Animator.GetInteger("AttackTypeCount");
				int num = global::UnityEngine.Random.Range(0, integer);
				switch (num)
				{
				case 0:
					this.unitModel.Animator.SetTrigger("Attack 1");
					break;
				case 1:
					this.unitModel.Animator.SetTrigger("Attack 2");
					break;
				case 2:
					this.unitModel.Animator.SetTrigger("Attack 3");
					break;
				default:
					Log.Warn("ModelAnimatorController.PlayAttack: No attack animation is implemented for index {0}", new object[] { num });
					break;
				}
			}
			this.currentState = ModelAnimatorController.AnimationState.Attack;
		}

		// Token: 0x04004768 RID: 18280
		private const string IDLE = "Idle";

		// Token: 0x04004769 RID: 18281
		private const string MOVE = "Move";

		// Token: 0x0400476A RID: 18282
		private const string TURN_LEFT = "Turn Left";

		// Token: 0x0400476B RID: 18283
		private const string TURN_RIGHT = "Turn Right";

		// Token: 0x0400476C RID: 18284
		private const string DESTROYED = "Destroyed";

		// Token: 0x0400476D RID: 18285
		private const string DAMAGED = "Damaged";

		// Token: 0x0400476E RID: 18286
		private const string ATTACK_1 = "Attack 1";

		// Token: 0x0400476F RID: 18287
		private const string ATTACK_2 = "Attack 2";

		// Token: 0x04004770 RID: 18288
		private const string ATTACK_3 = "Attack 3";

		// Token: 0x04004771 RID: 18289
		private const string ATTACK_TYPE_COUNT = "AttackTypeCount";

		// Token: 0x04004773 RID: 18291
		private bool canIdle;

		// Token: 0x04004774 RID: 18292
		private bool canDamaged;

		// Token: 0x04004775 RID: 18293
		private ModelAnimatorController.AnimationState currentState;

		// Token: 0x020013AF RID: 5039
		public enum AnimationState
		{
			// Token: 0x040071BF RID: 29119
			Idle,
			// Token: 0x040071C0 RID: 29120
			Move,
			// Token: 0x040071C1 RID: 29121
			TurnLeft,
			// Token: 0x040071C2 RID: 29122
			TurnRight,
			// Token: 0x040071C3 RID: 29123
			Destroyed,
			// Token: 0x040071C4 RID: 29124
			Damaged,
			// Token: 0x040071C5 RID: 29125
			Attack
		}
	}
}
