using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FMOD.Studio;
using FMODUnity;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200057F RID: 1407
	public abstract class ShipModelController : MonoBehaviour
	{
		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x0600250D RID: 9485 RVA: 0x000C79DE File Offset: 0x000C5BDE
		private ParticleSystem frontRightVectorThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[0];
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600250E RID: 9486 RVA: 0x000C79E8 File Offset: 0x000C5BE8
		private ParticleSystem frontLeftVectorThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[1];
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x0600250F RID: 9487 RVA: 0x000C79F2 File Offset: 0x000C5BF2
		private ParticleSystem backRightVectorThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[2];
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06002510 RID: 9488 RVA: 0x000C79FC File Offset: 0x000C5BFC
		private ParticleSystem backLeftVectorThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[3];
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06002511 RID: 9489 RVA: 0x000C7A06 File Offset: 0x000C5C06
		private ParticleSystem frontDorsalVectorThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[4];
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06002512 RID: 9490 RVA: 0x000C7A10 File Offset: 0x000C5C10
		private ParticleSystem frontVentralVectorThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[5];
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06002513 RID: 9491 RVA: 0x000C7A1A File Offset: 0x000C5C1A
		private ParticleSystem backDorsalVectorThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[6];
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06002514 RID: 9492 RVA: 0x000C7A24 File Offset: 0x000C5C24
		private ParticleSystem backVentralVectorThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[7];
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06002515 RID: 9493 RVA: 0x000C7A2E File Offset: 0x000C5C2E
		private ParticleSystem forwardRollRightThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[8];
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06002516 RID: 9494 RVA: 0x000C7A38 File Offset: 0x000C5C38
		private ParticleSystem forwardRollLeftThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[9];
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06002517 RID: 9495 RVA: 0x000C7A43 File Offset: 0x000C5C43
		private ParticleSystem rearRollRightThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[10];
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06002518 RID: 9496 RVA: 0x000C7A4E File Offset: 0x000C5C4E
		private ParticleSystem rearRollLeftThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[11];
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06002519 RID: 9497 RVA: 0x000C7A59 File Offset: 0x000C5C59
		private ParticleSystem forwardCounterRollRightThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[12];
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x0600251A RID: 9498 RVA: 0x000C7A64 File Offset: 0x000C5C64
		private ParticleSystem forwardCounterRollLeftThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[13];
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x0600251B RID: 9499 RVA: 0x000C7A6F File Offset: 0x000C5C6F
		private ParticleSystem rearCounterRollRightThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[14];
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x0600251C RID: 9500 RVA: 0x000C7A7A File Offset: 0x000C5C7A
		private ParticleSystem rearCounterRollLeftThrusterEffect
		{
			get
			{
				return this.vectorThrusterEffect[15];
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x0600251D RID: 9501 RVA: 0x000C7A85 File Offset: 0x000C5C85
		// (set) Token: 0x0600251E RID: 9502 RVA: 0x000C7A8D File Offset: 0x000C5C8D
		public bool RadiatorsEmitting { get; protected set; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x0600251F RID: 9503 RVA: 0x000C7A96 File Offset: 0x000C5C96
		// (set) Token: 0x06002520 RID: 9504 RVA: 0x000C7A9E File Offset: 0x000C5C9E
		public bool RadiatorsExtended { get; protected set; }

		// Token: 0x06002521 RID: 9505
		public abstract void SetRadiators(TISpaceShipTemplate ship);

		// Token: 0x06002522 RID: 9506
		public abstract List<GameObject> WhichRadiators(TISpaceShipTemplate ship);

		// Token: 0x06002523 RID: 9507
		public abstract void SetSkin(TISpaceShipTemplate ship);

		// Token: 0x06002524 RID: 9508
		public abstract int SlotToWeaponMountIndex(int slot, Mount mount);

		// Token: 0x06002525 RID: 9509 RVA: 0x000C7AA7 File Offset: 0x000C5CA7
		public Vector3 GetMouseColliderDimensions(TIShipHullTemplate hull)
		{
			return new Vector3(hull.width_m, hull.length_m, 0f);
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06002526 RID: 9510 RVA: 0x000C7ABF File Offset: 0x000C5CBF
		// (set) Token: 0x06002527 RID: 9511 RVA: 0x000C7AC7 File Offset: 0x000C5CC7
		public MarkerController.MarkerAnimations currentSelectionAnimation { get; private set; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06002528 RID: 9512 RVA: 0x000C7AD0 File Offset: 0x000C5CD0
		public List<ShipWeaponVisController> allWeaponControllers
		{
			get
			{
				return this.noseWeaponControllers.Concat<ShipWeaponVisController>(this.dorsalHullWeaponControllers).Concat<ShipWeaponVisController>(this.ventralHullWeaponControllers).ToList<ShipWeaponVisController>();
			}
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x000C7AF4 File Offset: 0x000C5CF4
		public void UpdateReticle()
		{
			if (!this.selectionAnimObject.activeSelf && !this.groupSelectionAnimObject.activeSelf && !this.padlockIconObject.activeSelf)
			{
				return;
			}
			if (this.mainCamT == null)
			{
				this.mainCamT = Camera.main.transform;
			}
			float num = Vector3.Distance(this.selectionAnimObject.transform.position, this.mainCamT.position);
			if (this.selectionAnimObject.activeSelf)
			{
				this.selectionAnimObject.transform.LookAt(this.mainCamT.position);
				this.selectionAnimObject.transform.localScale = this.baseScale + new Vector3(num * this.modScale, num * this.modScale, num * this.modScale);
			}
			if (this.groupSelectionAnimObject.activeSelf)
			{
				this.groupSelectionAnimObject.transform.LookAt(this.mainCamT.position);
				this.groupSelectionAnimObject.transform.localScale = this.baseScale * 1.33f + new Vector3(num * this.modScale, num * this.modScale, num * this.modScale);
			}
			if (this.padlockIconObject.activeSelf)
			{
				this.padlockIconObject.transform.LookAt(this.mainCamT.position);
				this.padlockIconObject.transform.localScale = 1.66f * new Vector3(1f + num * this.modScale, 1f + num * this.modScale, 1f + num * this.modScale);
			}
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x000C7CA3 File Offset: 0x000C5EA3
		public void ResetManeuverCommandUI()
		{
			this.padlockIconObject.SetActive(false);
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x000C7CB1 File Offset: 0x000C5EB1
		public void InitDamageLayer()
		{
			this.ship.InitDamageLayer(this.damageLayer);
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x000C7CC4 File Offset: 0x000C5EC4
		public TISpaceShipState GetRefShipState()
		{
			return this.ship;
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x000C7CCC File Offset: 0x000C5ECC
		public void ActivateThrusters(bool playAudio)
		{
			for (int i = 0; i < this.thrusters; i++)
			{
				this.thrusterEffectContainers[i].Play();
			}
			if (playAudio)
			{
				if (!this.eventInstance.isValid() && TIGlobalValuesState.isSpaceCombatEnabled)
				{
					this.eventInstance = AudioManager.CreateFMODInstance(this.ship.ThrusterSFXString());
					if (TIGlobalValuesState.isSpaceCombatEnabled)
					{
						this.eventInstance.SetDistance(AudioManager.GetCombatAudioMaxDistance(this.eventInstance), 1f);
					}
				}
				this.PlayThrusterAudio();
				return;
			}
			this.StopThrusterAudio();
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x000C7D5C File Offset: 0x000C5F5C
		public void DeactivateThrusters()
		{
			for (int i = 0; i < this.thrusters; i++)
			{
				this.thrusterEffectContainers[i].Stop();
			}
			this.StopThrusterAudio();
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x000C7D94 File Offset: 0x000C5F94
		public void PlayThrusterAudio()
		{
			if (this.eventInstance.isValid() && !this.eventInstance.IsPlaying())
			{
				RuntimeManager.AttachInstanceToGameObject(this.eventInstance, base.transform);
				this.eventInstance.Play(base.gameObject);
			}
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x000C7DD3 File Offset: 0x000C5FD3
		public void StopThrusterAudio()
		{
			if (this.eventInstance.isValid() && this.eventInstance.IsPlaying())
			{
				this.eventInstance.Stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
			}
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x000C7DFC File Offset: 0x000C5FFC
		public ParticleSystem ActivateRandomThruster()
		{
			if (!this.initVectorThrusters)
			{
				this.SetVectorThrusters(this.ship.template.driveTemplate, this.ship.template.designingFaction);
			}
			int num = global::UnityEngine.Random.Range(0, 12);
			ParticleSystem particleSystem = null;
			switch (num)
			{
			case 0:
				particleSystem = this.backRightVectorThrusterEffect;
				break;
			case 1:
				particleSystem = this.frontLeftVectorThrusterEffect;
				break;
			case 2:
				particleSystem = this.backLeftVectorThrusterEffect;
				break;
			case 3:
				particleSystem = this.frontRightVectorThrusterEffect;
				break;
			case 4:
				particleSystem = this.frontDorsalVectorThrusterEffect;
				break;
			case 5:
				particleSystem = this.frontVentralVectorThrusterEffect;
				break;
			case 6:
				particleSystem = this.backDorsalVectorThrusterEffect;
				break;
			case 7:
				particleSystem = this.backVentralVectorThrusterEffect;
				break;
			case 8:
				particleSystem = this.forwardRollRightThrusterEffect;
				break;
			case 9:
				particleSystem = this.forwardRollLeftThrusterEffect;
				break;
			case 10:
				particleSystem = this.rearRollRightThrusterEffect;
				break;
			case 11:
				particleSystem = this.rearRollLeftThrusterEffect;
				break;
			}
			if (particleSystem.isStopped)
			{
				particleSystem.Play();
			}
			return particleSystem;
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x000C7EF4 File Offset: 0x000C60F4
		public void ActivateLeftTurnVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				this.SetVectorThrusters(this.ship.template.driveTemplate, this.ship.template.designingFaction);
			}
			if (this.backRightVectorThrusterEffect == null || this.frontDorsalVectorThrusterEffect == null)
			{
				Debug.LogWarning("Left Turn Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backRightVectorThrusterEffect.isStopped)
			{
				this.backRightVectorThrusterEffect.Play();
			}
			if (this.frontLeftVectorThrusterEffect.isStopped)
			{
				this.frontLeftVectorThrusterEffect.Play();
			}
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x000C7F98 File Offset: 0x000C6198
		public void DeactivateLeftTurnVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				return;
			}
			if (this.backRightVectorThrusterEffect == null || this.frontLeftVectorThrusterEffect == null)
			{
				Debug.LogWarning("Left Turn Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backRightVectorThrusterEffect.isPlaying)
			{
				this.backRightVectorThrusterEffect.Stop();
			}
			if (this.frontLeftVectorThrusterEffect.isPlaying)
			{
				this.frontLeftVectorThrusterEffect.Stop();
			}
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x000C8018 File Offset: 0x000C6218
		public void ActivateRightTurnVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				this.SetVectorThrusters(this.ship.template.driveTemplate, this.ship.template.designingFaction);
			}
			if (this.backLeftVectorThrusterEffect == null || this.frontRightVectorThrusterEffect == null)
			{
				Debug.LogWarning("Right Turn Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backLeftVectorThrusterEffect.isStopped)
			{
				this.backLeftVectorThrusterEffect.Play();
			}
			if (this.frontRightVectorThrusterEffect.isStopped)
			{
				this.frontRightVectorThrusterEffect.Play();
			}
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x000C80BC File Offset: 0x000C62BC
		public void DeactivateRightTurnVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				return;
			}
			if (this.backLeftVectorThrusterEffect == null || this.frontRightVectorThrusterEffect == null)
			{
				Debug.LogWarning("Right Turn Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backLeftVectorThrusterEffect.isPlaying)
			{
				this.backLeftVectorThrusterEffect.Stop();
			}
			if (this.frontRightVectorThrusterEffect.isPlaying)
			{
				this.frontRightVectorThrusterEffect.Stop();
			}
		}

		// Token: 0x06002536 RID: 9526 RVA: 0x000C813C File Offset: 0x000C633C
		public void ActivatePitchDownVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				this.SetVectorThrusters(this.ship.template.driveTemplate, this.ship.template.designingFaction);
			}
			if (this.backVentralVectorThrusterEffect == null || this.frontDorsalVectorThrusterEffect == null)
			{
				Debug.LogWarning("Pitch Down Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backVentralVectorThrusterEffect.isStopped)
			{
				this.backVentralVectorThrusterEffect.Play();
			}
			if (this.frontDorsalVectorThrusterEffect.isStopped)
			{
				this.frontDorsalVectorThrusterEffect.Play();
			}
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x000C81E0 File Offset: 0x000C63E0
		public void DeactivatePitchDownVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				return;
			}
			if (this.backVentralVectorThrusterEffect == null || this.frontDorsalVectorThrusterEffect == null)
			{
				Debug.LogWarning("Pitch Down Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backVentralVectorThrusterEffect.isPlaying)
			{
				this.backVentralVectorThrusterEffect.Stop();
			}
			if (this.frontDorsalVectorThrusterEffect.isPlaying)
			{
				this.frontDorsalVectorThrusterEffect.Stop();
			}
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x000C8260 File Offset: 0x000C6460
		public void ActivatePitchUpVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				this.SetVectorThrusters(this.ship.template.driveTemplate, this.ship.template.designingFaction);
			}
			if (this.backDorsalVectorThrusterEffect == null || this.frontVentralVectorThrusterEffect == null)
			{
				Debug.LogWarning("Pitch Up Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backDorsalVectorThrusterEffect.isStopped)
			{
				this.backDorsalVectorThrusterEffect.Play();
			}
			if (this.frontVentralVectorThrusterEffect.isStopped)
			{
				this.frontVentralVectorThrusterEffect.Play();
			}
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x000C8304 File Offset: 0x000C6504
		public void DeactivatePitchUpVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				return;
			}
			if (this.backDorsalVectorThrusterEffect == null || this.frontVentralVectorThrusterEffect == null)
			{
				Debug.LogWarning("Pitch Up Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backDorsalVectorThrusterEffect.isPlaying)
			{
				this.backDorsalVectorThrusterEffect.Stop();
			}
			if (this.frontVentralVectorThrusterEffect.isPlaying)
			{
				this.frontVentralVectorThrusterEffect.Stop();
			}
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x000C8384 File Offset: 0x000C6584
		public void ActivateSlideLeftVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				this.SetVectorThrusters(this.ship.template.driveTemplate, this.ship.template.designingFaction);
			}
			if (this.backLeftVectorThrusterEffect == null || this.frontLeftVectorThrusterEffect == null)
			{
				Debug.LogWarning("Slide Left Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backLeftVectorThrusterEffect.isStopped)
			{
				this.backLeftVectorThrusterEffect.Play();
			}
			if (this.frontLeftVectorThrusterEffect.isStopped)
			{
				this.frontLeftVectorThrusterEffect.Play();
			}
		}

		// Token: 0x0600253B RID: 9531 RVA: 0x000C8428 File Offset: 0x000C6628
		public void DeactivateSlideLeftVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				return;
			}
			if (this.backLeftVectorThrusterEffect == null || this.frontLeftVectorThrusterEffect == null)
			{
				Debug.LogWarning("Slide Left Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backLeftVectorThrusterEffect.isPlaying)
			{
				this.backLeftVectorThrusterEffect.Stop();
			}
			if (this.frontLeftVectorThrusterEffect.isPlaying)
			{
				this.frontLeftVectorThrusterEffect.Stop();
			}
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x000C84A8 File Offset: 0x000C66A8
		public void ActivateSlideRightVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				this.SetVectorThrusters(this.ship.template.driveTemplate, this.ship.template.designingFaction);
			}
			if (this.backRightVectorThrusterEffect == null || this.frontRightVectorThrusterEffect == null)
			{
				Debug.LogWarning("Slide Right Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backRightVectorThrusterEffect.isStopped)
			{
				this.backRightVectorThrusterEffect.Play();
			}
			if (this.frontRightVectorThrusterEffect.isStopped)
			{
				this.frontRightVectorThrusterEffect.Play();
			}
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x000C854C File Offset: 0x000C674C
		public void DeactivateSlideRightVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				return;
			}
			if (this.backRightVectorThrusterEffect == null || this.frontRightVectorThrusterEffect == null)
			{
				Debug.LogWarning("Slide Right Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backRightVectorThrusterEffect.isPlaying)
			{
				this.backRightVectorThrusterEffect.Stop();
			}
			if (this.frontRightVectorThrusterEffect.isPlaying)
			{
				this.frontRightVectorThrusterEffect.Stop();
			}
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x000C85CC File Offset: 0x000C67CC
		public void ActivateSlideDownVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				this.SetVectorThrusters(this.ship.template.driveTemplate, this.ship.template.designingFaction);
			}
			if (this.backDorsalVectorThrusterEffect == null || this.frontDorsalVectorThrusterEffect == null)
			{
				Debug.LogWarning("Slide Down Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backDorsalVectorThrusterEffect.isStopped)
			{
				this.backDorsalVectorThrusterEffect.Play();
			}
			if (this.frontDorsalVectorThrusterEffect.isStopped)
			{
				this.frontDorsalVectorThrusterEffect.Play();
			}
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x000C8670 File Offset: 0x000C6870
		public void DeactivateSlideDownVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				return;
			}
			if (this.backDorsalVectorThrusterEffect == null || this.frontDorsalVectorThrusterEffect == null)
			{
				Debug.LogWarning("Slide Down Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backDorsalVectorThrusterEffect.isPlaying)
			{
				this.backDorsalVectorThrusterEffect.Stop();
			}
			if (this.frontDorsalVectorThrusterEffect.isPlaying)
			{
				this.frontDorsalVectorThrusterEffect.Stop();
			}
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x000C86F0 File Offset: 0x000C68F0
		public void ActivateSlideUpVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				this.SetVectorThrusters(this.ship.template.driveTemplate, this.ship.template.designingFaction);
			}
			if (this.backVentralVectorThrusterEffect == null || this.frontVentralVectorThrusterEffect == null)
			{
				Debug.LogWarning("Slide Up Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backVentralVectorThrusterEffect.isStopped)
			{
				this.backVentralVectorThrusterEffect.Play();
			}
			if (this.frontVentralVectorThrusterEffect.isStopped)
			{
				this.frontVentralVectorThrusterEffect.Play();
			}
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x000C8794 File Offset: 0x000C6994
		public void DeactivateSlideUpVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				return;
			}
			if (this.backVentralVectorThrusterEffect == null || this.frontVentralVectorThrusterEffect == null)
			{
				Debug.LogWarning("Slide Up Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.backVentralVectorThrusterEffect.isPlaying)
			{
				this.backVentralVectorThrusterEffect.Stop();
			}
			if (this.frontVentralVectorThrusterEffect.isPlaying)
			{
				this.frontVentralVectorThrusterEffect.Stop();
			}
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x000C8814 File Offset: 0x000C6A14
		public void ActivateRollRightVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				this.SetVectorThrusters(this.ship.template.driveTemplate, this.ship.template.designingFaction);
			}
			if (this.forwardRollRightThrusterEffect == null || this.rearRollRightThrusterEffect == null)
			{
				Debug.LogWarning("Roll Right Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.forwardRollRightThrusterEffect.isStopped)
			{
				this.forwardRollRightThrusterEffect.Play();
			}
			if (this.rearRollRightThrusterEffect.isStopped)
			{
				this.rearRollRightThrusterEffect.Play();
			}
			if (this.forwardCounterRollRightThrusterEffect.isStopped)
			{
				this.forwardCounterRollRightThrusterEffect.Play();
			}
			if (this.rearCounterRollRightThrusterEffect.isStopped)
			{
				this.rearCounterRollRightThrusterEffect.Play();
			}
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x000C88E8 File Offset: 0x000C6AE8
		public void DeactivateRollRightVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				return;
			}
			if (this.forwardRollRightThrusterEffect == null || this.rearRollRightThrusterEffect == null)
			{
				Debug.LogWarning("Roll Right Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.forwardRollRightThrusterEffect.isPlaying)
			{
				this.forwardRollRightThrusterEffect.Stop();
			}
			if (this.rearRollRightThrusterEffect.isPlaying)
			{
				this.rearRollRightThrusterEffect.Stop();
			}
			if (this.forwardCounterRollRightThrusterEffect.isPlaying)
			{
				this.forwardCounterRollRightThrusterEffect.Stop();
			}
			if (this.rearCounterRollRightThrusterEffect.isPlaying)
			{
				this.rearCounterRollRightThrusterEffect.Stop();
			}
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x000C8998 File Offset: 0x000C6B98
		public void ActivateRollLeftVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				this.SetVectorThrusters(this.ship.template.driveTemplate, this.ship.template.designingFaction);
			}
			if (this.forwardRollLeftThrusterEffect == null || this.rearRollLeftThrusterEffect == null)
			{
				Debug.LogWarning("Roll Left Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.forwardRollLeftThrusterEffect.isStopped)
			{
				this.forwardRollLeftThrusterEffect.Play();
			}
			if (this.rearRollLeftThrusterEffect.isStopped)
			{
				this.rearRollLeftThrusterEffect.Play();
			}
			if (this.forwardCounterRollLeftThrusterEffect.isStopped)
			{
				this.forwardCounterRollLeftThrusterEffect.Play();
			}
			if (this.rearCounterRollLeftThrusterEffect.isStopped)
			{
				this.rearCounterRollLeftThrusterEffect.Play();
			}
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x000C8A6C File Offset: 0x000C6C6C
		public void DeactivateRollLeftVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				return;
			}
			if (this.forwardRollLeftThrusterEffect == null || this.rearRollLeftThrusterEffect == null)
			{
				Debug.LogWarning("Roll Left Vector Thruster Effects Missing! - " + this.ship.displayName);
				return;
			}
			if (this.forwardRollLeftThrusterEffect.isPlaying)
			{
				this.forwardRollLeftThrusterEffect.Stop();
			}
			if (this.rearRollLeftThrusterEffect.isPlaying)
			{
				this.rearRollLeftThrusterEffect.Stop();
			}
			if (this.forwardCounterRollLeftThrusterEffect.isPlaying)
			{
				this.forwardCounterRollLeftThrusterEffect.Stop();
			}
			if (this.rearCounterRollLeftThrusterEffect.isPlaying)
			{
				this.rearCounterRollLeftThrusterEffect.Stop();
			}
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x000C8B19 File Offset: 0x000C6D19
		public void DeactivateAllVectorThrusters()
		{
			if (!this.initVectorThrusters)
			{
				return;
			}
			this.DeactivateLeftTurnVectorThrusters();
			this.DeactivateRightTurnVectorThrusters();
			this.DeactivatePitchDownVectorThrusters();
			this.DeactivatePitchUpVectorThrusters();
			this.DeactivateRollRightVectorThrusters();
			this.DeactivateRollLeftVectorThrusters();
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06002547 RID: 9543 RVA: 0x000C8B48 File Offset: 0x000C6D48
		// (set) Token: 0x06002548 RID: 9544 RVA: 0x000C8B50 File Offset: 0x000C6D50
		public List<ParticleSystem> smallExplosionParticleSystems { get; protected set; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06002549 RID: 9545 RVA: 0x000C8B59 File Offset: 0x000C6D59
		// (set) Token: 0x0600254A RID: 9546 RVA: 0x000C8B61 File Offset: 0x000C6D61
		public ParticleSystem destructionExplosionParticleSystem { get; protected set; }

		// Token: 0x0600254B RID: 9547 RVA: 0x000C8B6A File Offset: 0x000C6D6A
		public void StartDestructionSequence()
		{
			this.destructionEffectController.Play();
		}

		// Token: 0x0600254C RID: 9548 RVA: 0x000C8B78 File Offset: 0x000C6D78
		public void AddExplosions()
		{
			if (this.destructionEffectController)
			{
				this.destructionEffectController.OnStarted += this.OnDestructionStart;
				this.destructionEffectController.OnCompleted += this.OnDestructionComplete;
				return;
			}
			this.smallExplosionParticleSystems = new List<ParticleSystem>();
			MeshRenderer[] componentsInChildren = base.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(GameControl.assetLoader.LoadAsset<GameObject>("spaceCombat/BigExplosion"), meshRenderer.transform);
				ParticleSystem component = gameObject.GetComponent<ParticleSystem>();
				this.smallExplosionParticleSystems.Add(component);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = new Vector3(Vector3.one.x / gameObject.transform.lossyScale.x, Vector3.one.y / gameObject.transform.lossyScale.y, Vector3.one.z / gameObject.transform.lossyScale.z) * global::UnityEngine.Random.Range(1.5f, 8f);
				gameObject.SetActive(false);
			}
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(GameControl.assetLoader.LoadAsset<GameObject>("spaceCombat/FinalExplosion"), componentsInChildren[0].transform);
			this.destructionExplosionParticleSystem = gameObject2.GetComponent<ParticleSystem>();
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.SetActive(false);
			gameObject2.transform.localScale = new Vector3(Vector3.one.x / gameObject2.transform.lossyScale.x, Vector3.one.y / gameObject2.transform.lossyScale.y, Vector3.one.z / gameObject2.transform.lossyScale.z) * global::UnityEngine.Random.Range(1f, 1.1f);
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x000C8D68 File Offset: 0x000C6F68
		public void OnDestructionStart()
		{
			this.StopSelectionAnimation();
			this.StopGroupSelectionAnimation();
			this.padlockIconObject.SetActive(false);
			this.mainHullDestroyed = true;
			SphereCollider[] componentsInChildren = base.GetComponentsInChildren<SphereCollider>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
			CapsuleCollider[] componentsInChildren2 = base.GetComponentsInChildren<CapsuleCollider>();
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				componentsInChildren2[i].enabled = false;
			}
			BoxCollider[] componentsInChildren3 = base.GetComponentsInChildren<BoxCollider>();
			for (int i = 0; i < componentsInChildren3.Length; i++)
			{
				componentsInChildren3[i].enabled = false;
			}
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x000C8DF0 File Offset: 0x000C6FF0
		public void OnDestructionComplete()
		{
			if (this.onDestructionCompleteAlreadyCalled)
			{
				return;
			}
			this.onDestructionCompleteAlreadyCalled = true;
			MeshRenderer[] componentsInChildren = base.GetComponentsInChildren<MeshRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
			foreach (ParticleSystem particleSystem in this.vectorThrusterEffect)
			{
				if (particleSystem != null)
				{
					TIVFXManager.ReturnVFX(this.vectorThrusterFXPath, particleSystem.gameObject);
				}
			}
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x000C8E60 File Offset: 0x000C7060
		public void ApplyDamageVisualizations(Vector3 hitPoint, DamageType damageType, float damageValue)
		{
			if (this.damageLayer == null)
			{
				Debug.LogError("Prefab is missing assigned DamageLayerComponent");
				return;
			}
			damageValue *= 1f + (float)this.ship.damagedParts.Count * 0.025f;
			this.damageLayer.AddDamagePoint(hitPoint, damageValue, damageType);
			this.ship.damagePoints = this.damageLayer.GetDamagePoints();
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x000C8ECB File Offset: 0x000C70CB
		public virtual int MaxShipBuildSteps { get; } = 4;

		// Token: 0x06002551 RID: 9553 RVA: 0x000C8ED4 File Offset: 0x000C70D4
		public void SetRadiatorsActive(TISpaceShipTemplate ship, bool active)
		{
			foreach (GameObject gameObject in this.WhichRadiators(ship))
			{
				gameObject.SetActive(active);
			}
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x000C8F28 File Offset: 0x000C7128
		public void SetWeaponsActive(bool active)
		{
			foreach (ShipWeaponVisController shipWeaponVisController in this.noseWeaponControllers)
			{
				shipWeaponVisController.gameObject.SetActive(active);
			}
			foreach (ShipWeaponVisController shipWeaponVisController2 in this.dorsalHullWeaponControllers)
			{
				shipWeaponVisController2.gameObject.SetActive(active);
			}
			foreach (ShipWeaponVisController shipWeaponVisController3 in this.ventralHullWeaponControllers)
			{
				shipWeaponVisController3.gameObject.SetActive(active);
			}
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x000C9008 File Offset: 0x000C7208
		public void SetDrive(string resource, GameObject targetObject, int thrusters, TIDriveTemplate drive, TIFactionState faction, bool variableMaterial, int hullAppearanceIndex, bool simpleHull)
		{
			GameObject gameObject2;
			if (!simpleHull)
			{
				GameObject gameObject = GameControl.assetLoader.LoadAsset<GameObject>(resource);
				targetObject.GetComponent<MeshFilter>().sharedMesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
				MeshRenderer component = targetObject.GetComponent<MeshRenderer>();
				if (variableMaterial)
				{
					component.sharedMaterial = GameControl.assetLoader.LoadAsset<Material>(drive.GetMaterialPath(faction, hullAppearanceIndex));
				}
				else if (GameControl.control.skirmishMode && faction.IsAlienFaction && !this.ship.isAlien)
				{
					component.sharedMaterial = GameControl.assetLoader.LoadAsset<Material>(drive.GetMaterialPath(GameStateManager.AlienProxy(), hullAppearanceIndex));
				}
				else
				{
					component.sharedMaterial = gameObject.GetComponent<MeshRenderer>().sharedMaterial;
				}
				targetObject.transform.localScale = gameObject.transform.localScale;
				gameObject2 = gameObject;
			}
			else
			{
				gameObject2 = targetObject;
			}
			targetObject.SetActive(true);
			List<Transform> list = new List<Transform>();
			foreach (Transform transform in gameObject2.GetComponentsInChildren<Transform>())
			{
				if ((transform.name.Contains("ThrusterPoint") || transform.name.Contains("Thruster") || transform.name.Contains("thruster")) && !transform.name.Contains("Thruster_Alien"))
				{
					list.Add(transform);
				}
			}
			GameObject gameObject3 = AssetCacheManager.thrusterFXPrefabs[drive.MainThrusterFXResource(faction.IsAlienFaction)];
			this.thrusterEffectContainers = new List<MultiEffectContainer>();
			for (int j = 0; j < this.thrusterLocations.Length; j++)
			{
				if (j < thrusters)
				{
					if (list.Count > j && list[j] != null)
					{
						this.thrusterLocations[j].transform.localPosition = list[j].localPosition;
						GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject3, this.thrusterLocations[j].transform);
						gameObject4.transform.localScale = base.transform.localScale;
						gameObject4.transform.localPosition = Vector3.zero;
						this.thrusterEffectContainers.Add(new MultiEffectContainer(gameObject4.GetComponentsInChildren<ParticleSystem>(true).ToList<ParticleSystem>()));
						this.thrusterLocations[j].SetActive(true);
					}
				}
				else
				{
					this.thrusterLocations[j].SetActive(false);
				}
			}
			if (this.eventInstance.isValid())
			{
				this.eventInstance.SetVolume(0.5f);
			}
			this.DeactivateThrusters();
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x000C9284 File Offset: 0x000C7484
		public void SetVectorThrusters(TIDriveTemplate drive, TIFactionState faction)
		{
			if (this.initVectorThrusters)
			{
				return;
			}
			this.vectorThrusterFXPath = drive.VectorThrusterFXResource(faction.IsAlienFaction);
			for (int i = 0; i < 16; i++)
			{
				if (i > 11)
				{
					Transform transform = this.vectorThrusterGOs[i - 4].transform;
					GameObject gameObject = new GameObject(TIUtilities.CombineStrings(new string[] { transform.name, "Counter" }));
					gameObject.transform.SetParent(transform.transform.parent, true);
					gameObject.transform.localPosition = new Vector3(transform.localPosition.x, -transform.localPosition.y, transform.localPosition.z);
					gameObject.transform.localScale = new Vector3(transform.localScale.x, -transform.localScale.y, transform.localScale.z);
					gameObject.transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, -transform.localEulerAngles.y, transform.localEulerAngles.z);
					this.vectorThrusterGOs.Add(gameObject);
				}
				GameObject vfx = TIVFXManager.GetVFX(this.vectorThrusterFXPath, this.vectorThrusterGOs[i].transform);
				vfx.SetActive(true);
				this.vectorThrusterEffect[i] = vfx.GetComponentsInChildren<ParticleSystem>()[0];
				vfx.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
				vfx.transform.localPosition = Vector3.zero;
				vfx.transform.localScale = Vector3.one;
			}
			this.DeactivateAllVectorThrusters();
			this.initVectorThrusters = true;
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x000C9438 File Offset: 0x000C7638
		public static void SetShipPart(string resource, GameObject targetObject)
		{
			GameObject gameObject = GameControl.assetLoader.LoadAsset<GameObject>(resource);
			targetObject.GetComponent<MeshFilter>().sharedMesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
			targetObject.GetComponent<MeshRenderer>().sharedMaterial = gameObject.GetComponent<MeshRenderer>().sharedMaterial;
			targetObject.transform.localScale = gameObject.transform.localScale;
			targetObject.SetActive(true);
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x000C949C File Offset: 0x000C769C
		public static void SetWeapon(string resource, ShipVisController parentController, ShipWeaponVisController targetController, ModuleDataEntry moduleDataEntry, bool forVisualizationOnly)
		{
			targetController.Initialize(parentController, moduleDataEntry, forVisualizationOnly);
			GameObject gameObject = GameControl.assetLoader.LoadAsset<GameObject>(resource);
			Transform child = gameObject.transform.GetChild(0);
			targetController.baseObject.GetComponent<MeshFilter>().sharedMesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
			targetController.baseObject.GetComponent<MeshRenderer>().sharedMaterial = gameObject.GetComponent<MeshRenderer>().sharedMaterial;
			targetController.weaponObject.GetComponent<MeshFilter>().sharedMesh = child.GetComponent<MeshFilter>().sharedMesh;
			targetController.weaponObject.GetComponent<MeshRenderer>().sharedMaterial = child.GetComponent<MeshRenderer>().sharedMaterial;
			targetController.weaponObject.transform.localPosition = child.transform.localPosition;
			if (targetController.weaponModuleData.moduleTemplate.ref_weapon.staticLauncher)
			{
				targetController.weaponObject.transform.localRotation = child.transform.localRotation;
			}
			if (child.transform.childCount > 0)
			{
				targetController.firePoint.transform.localPosition = child.transform.GetChild(0).localPosition;
			}
			else
			{
				Log.Error("Missing FirePoint for resource " + resource, Array.Empty<object>());
			}
			TISpaceShipState shipState = targetController.shipVisController.shipState;
			if (shipState != null && !shipState.hull.simpleHull)
			{
				targetController.baseObject.transform.localScale = gameObject.transform.localScale;
				targetController.weaponObject.transform.localScale = child.transform.localScale;
			}
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x000C9624 File Offset: 0x000C7824
		public void BuildShip(ShipVisController parentController, TISpaceShipTemplate ship, TISpaceShipState shipState = null, bool buildVectorThrusters = false)
		{
			this.ship = shipState;
			this.SetSkin(ship);
			this.BuildDrives(ship);
			if (buildVectorThrusters)
			{
				this.BuildVectorThrusters(ship);
			}
			this.SetRadiators(ship);
			this.BuildWeapons(parentController, ship, shipState);
			this.AddExplosions();
			this.SetShadows(true);
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x000C9680 File Offset: 0x000C7880
		private void BuildDrives(TISpaceShipTemplate ship)
		{
			if (ship.driveTemplate != null)
			{
				this.thrusters = ship.driveTemplate.thrusters * ship.hullTemplate.thrusterMultiplier;
				this.SetDrive(ship.driveTemplate.modelResource(ship.hullTemplate, ship.hullAppearanceIndex), this.thrusterModel, this.thrusters, ship.driveTemplate, ship.designingFaction, ship.designingFaction.IsActiveHumanFaction, ship.hullAppearanceIndex, ship.hullTemplate.simpleHull);
				return;
			}
			this.thrusterModel.SetActive(false);
			this.thrusters = 0;
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x000C9717 File Offset: 0x000C7917
		private void BuildVectorThrusters(TISpaceShipTemplate ship)
		{
			if (ship.driveTemplate != null)
			{
				this.SetVectorThrusters(ship.driveTemplate, ship.designingFaction);
			}
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x000C9734 File Offset: 0x000C7934
		private void BuildWeapons(ShipVisController parentController, TISpaceShipTemplate ship, TISpaceShipState shipState = null)
		{
			foreach (ShipWeaponVisController shipWeaponVisController in this.allWeaponControllers)
			{
				shipWeaponVisController.baseObject.SetActive(false);
			}
			foreach (ModuleDataEntry moduleDataEntry in ship.noseWeapons)
			{
				ShipWeaponVisController shipWeaponVisController2 = this.noseWeaponControllers[this.SlotToWeaponMountIndex(moduleDataEntry.slotIndex, moduleDataEntry.moduleTemplate.ref_weapon.mount)];
				shipWeaponVisController2.weaponTemplate = moduleDataEntry.moduleTemplate.ref_weapon;
				ShipModelController.SetWeapon(moduleDataEntry.moduleTemplate.modelResource, parentController, shipWeaponVisController2, moduleDataEntry, shipState == null);
				shipWeaponVisController2.baseObject.SetActive(true);
			}
			foreach (ModuleDataEntry moduleDataEntry2 in ship.hullWeapons)
			{
				if (this.dorsalHullWeaponControllers.Count > 0)
				{
					ShipWeaponVisController shipWeaponVisController3 = this.dorsalHullWeaponControllers[this.SlotToWeaponMountIndex(moduleDataEntry2.slotIndex, moduleDataEntry2.moduleTemplate.ref_weapon.mount)];
					shipWeaponVisController3.weaponTemplate = moduleDataEntry2.moduleTemplate.ref_weapon;
					ShipModelController.SetWeapon(moduleDataEntry2.moduleTemplate.modelResource, parentController, this.dorsalHullWeaponControllers[this.SlotToWeaponMountIndex(moduleDataEntry2.slotIndex, moduleDataEntry2.moduleTemplate.ref_weapon.mount)], moduleDataEntry2, shipState == null);
					shipWeaponVisController3.baseObject.SetActive(true);
				}
				if (this.ventralHullWeaponControllers.Count > 0)
				{
					ShipWeaponVisController shipWeaponVisController4 = this.ventralHullWeaponControllers[this.SlotToWeaponMountIndex(moduleDataEntry2.slotIndex, moduleDataEntry2.moduleTemplate.ref_weapon.mount)];
					shipWeaponVisController4.weaponTemplate = moduleDataEntry2.moduleTemplate.ref_weapon;
					ShipModelController.SetWeapon(moduleDataEntry2.moduleTemplate.modelResource, parentController, this.ventralHullWeaponControllers[this.SlotToWeaponMountIndex(moduleDataEntry2.slotIndex, moduleDataEntry2.moduleTemplate.ref_weapon.mount)], moduleDataEntry2, shipState == null);
					shipWeaponVisController4.baseObject.SetActive(true);
				}
			}
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x000C99B4 File Offset: 0x000C7BB4
		private void SetShadows(bool off)
		{
			MeshRenderer[] componentsInChildren = base.GetComponentsInChildren<MeshRenderer>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].shadowCastingMode = (off ? ShadowCastingMode.Off : ShadowCastingMode.On);
			}
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x000C99E6 File Offset: 0x000C7BE6
		public void SetShipCopy(TISpaceShipState ship)
		{
			this.selectionAnimObject.SetActive(false);
			this.groupSelectionAnimObject.SetActive(false);
			this.padlockIconObject.SetActive(false);
		}

		// Token: 0x0600255D RID: 9565 RVA: 0x000C9A0C File Offset: 0x000C7C0C
		public void OnWeaponsRepaired()
		{
			foreach (ShipWeaponVisController shipWeaponVisController in this.allWeaponControllers)
			{
				if (shipWeaponVisController.weaponObject != null && shipWeaponVisController.baseObject != null)
				{
					shipWeaponVisController.OnWeaponRepaired();
				}
				else if (this.ship != null)
				{
					TISpaceFleetState fleet = this.ship.fleet;
					string text = ((fleet != null) ? fleet.ID.ToString() : null);
					Debug.LogError(string.Concat(new string[]
					{
						"Missing weapon objects from ",
						this.ship.ID.ToString(),
						", ",
						this.ship.displayName,
						text
					}));
				}
				else
				{
					Debug.LogError("Missing weapon objects");
				}
			}
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x000C9B14 File Offset: 0x000C7D14
		public void SetRadiatorEmissiveKelvinRange(double low, double high)
		{
			if (this.radiatorEmissivesFx == null)
			{
				return;
			}
			foreach (ColorAnimationEffect colorAnimationEffect in this.radiatorEmissivesFx)
			{
				colorAnimationEffect.SetColors(new Color[]
				{
					this.ConvertKelvinToRGB(low),
					this.ConvertKelvinToRGB(high)
				});
			}
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x000C9B90 File Offset: 0x000C7D90
		public Color ConvertKelvinToRGB(double kelvin)
		{
			double num = kelvin / 100.0;
			Color white = Color.white;
			if (num <= 66.0)
			{
				white.r = 1f;
			}
			else
			{
				double num2 = num - 60.0;
				num2 = 329.698727446 * Math.Pow(num2, -0.1332047592);
				if (num2 < 0.0)
				{
					num2 = 0.0;
				}
				if (num2 > 255.0)
				{
					num2 = 255.0;
				}
				white.r = (float)num2 / 255f;
			}
			double num3;
			if (num <= 66.0)
			{
				num3 = num;
				num3 = 99.4708025861 * Math.Log(num3) - 161.1195681661;
				if (num3 < 0.0)
				{
					num3 = 0.0;
				}
				if (num3 > 255.0)
				{
					num3 = 255.0;
				}
			}
			else
			{
				num3 = num - 60.0;
				num3 = 288.1221695283 * Math.Pow(num3, -0.0755148492);
				if (num3 < 0.0)
				{
					num3 = 0.0;
				}
				if (num3 > 255.0)
				{
					num3 = 255.0;
				}
			}
			white.g = (float)num3 / 255f;
			double num4;
			if (num >= 66.0)
			{
				num4 = 255.0;
			}
			else if (num <= 19.0)
			{
				num4 = 0.0;
			}
			else
			{
				num4 = num - 10.0;
				num4 = 138.5177312231 * Math.Log(num4) - 305.0447927307;
				if (num4 < 0.0)
				{
					num4 = 0.0;
				}
				if (num4 > 255.0)
				{
					num4 = 255.0;
				}
			}
			white.b = (float)num4 / 255f;
			return white;
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x000C9D80 File Offset: 0x000C7F80
		public void EnableRadiatorEmissives()
		{
			if (!this.RadiatorsEmitting)
			{
				this.RadiatorsEmitting = true;
				foreach (ColorAnimationEffect colorAnimationEffect in this.radiatorEmissivesFx)
				{
					colorAnimationEffect.Play();
				}
			}
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x000C9DE0 File Offset: 0x000C7FE0
		public void DisableRadiatorEmissives()
		{
			if (this.RadiatorsEmitting)
			{
				this.RadiatorsEmitting = false;
				foreach (ColorAnimationEffect colorAnimationEffect in this.radiatorEmissivesFx)
				{
					colorAnimationEffect.PlayReversed();
				}
			}
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x000C9E40 File Offset: 0x000C8040
		public void ResetRadiatorEmissives()
		{
			foreach (ColorAnimationEffect colorAnimationEffect in this.radiatorEmissivesFx)
			{
				colorAnimationEffect.CleanUp();
			}
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x000C9E90 File Offset: 0x000C8090
		private void OnRetractRadiatorsInitiate(InitiateRetractRadiatorsEvent e)
		{
			this.RadiatorsExtended = false;
			foreach (Animator animator in this.radiatorAnimators)
			{
				if (!(animator == null))
				{
					animator.SetBool("RadiatorsExtended", false);
				}
			}
			this.AdjustAnimTime(60f, this.gameTime.currentSpeed);
			this.DisableRadiatorEmissives();
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x000C9F14 File Offset: 0x000C8114
		private void OnExtendRadiatorsInitiate(InitiateExtendRadiatorsEvent e)
		{
			this.RadiatorsExtended = true;
			foreach (Animator animator in this.radiatorAnimators)
			{
				if (!(animator == null))
				{
					animator.SetBool("RadiatorsExtended", true);
				}
			}
			this.AdjustAnimTime(60f, this.gameTime.currentSpeed);
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x000C9F94 File Offset: 0x000C8194
		private void OnGameTimeSpeedChanged(GameTimeSpeedChanged e)
		{
			this.AdjustAnimTime(60f, this.gameTime.currentSpeed);
			this.AdjustRadiatorExplosionsTiming(this.gameTime.currentSpeed);
			this.AdjustWeaponExplosionsTiming(this.gameTime.currentSpeed);
			this.AdjustThrusterVFXTiming(this.gameTime.currentSpeed);
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x000C9FEA File Offset: 0x000C81EA
		private void OnPadlockStateChanged(ShipPadlockStateChanged e)
		{
			this.padlockIconObject.SetActive(e.padlockEnabled);
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x000CA000 File Offset: 0x000C8200
		private void AdjustAnimTime(float targetAnimTime, float speed)
		{
			foreach (Animator animator in this.radiatorAnimators)
			{
				if (animator != null && animator.gameObject.activeInHierarchy && animator.runtimeAnimatorController.animationClips.Length != 0)
				{
					AnimatorClipInfo[] currentAnimatorClipInfo = animator.GetCurrentAnimatorClipInfo(0);
					if (currentAnimatorClipInfo.Length != 0)
					{
						float num = currentAnimatorClipInfo[0].clip.length / targetAnimTime;
						animator.speed = speed * num;
					}
				}
			}
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x000CA09C File Offset: 0x000C829C
		private void AdjustRadiatorExplosionsTiming(float speed)
		{
			foreach (Animator animator in this.radiatorAnimators)
			{
				if (animator != null && animator.gameObject.activeInHierarchy)
				{
					RadiatorVisController component = animator.GetComponent<RadiatorVisController>();
					if (speed == 0f)
					{
						if (component != null)
						{
							component.OnPause();
						}
					}
					else if (component != null)
					{
						component.OnPlay();
					}
				}
			}
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x000CA124 File Offset: 0x000C8324
		private void AdjustWeaponExplosionsTiming(float speed)
		{
			if (speed == 0f)
			{
				using (List<ShipWeaponVisController>.Enumerator enumerator = this.allWeaponControllers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ShipWeaponVisController shipWeaponVisController = enumerator.Current;
						shipWeaponVisController.OnGameTimePause();
					}
					return;
				}
			}
			foreach (ShipWeaponVisController shipWeaponVisController2 in this.allWeaponControllers)
			{
				shipWeaponVisController2.OnGameTimePlay();
			}
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x000CA1BC File Offset: 0x000C83BC
		private void AdjustThrusterVFXTiming(float speed)
		{
			if (speed == 0f)
			{
				using (List<MultiEffectContainer>.Enumerator enumerator = this.thrusterEffectContainers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						MultiEffectContainer multiEffectContainer = enumerator.Current;
						foreach (ParticleSystem particleSystem in multiEffectContainer.effects)
						{
							if (particleSystem != null && particleSystem.isPlaying)
							{
								particleSystem.Pause();
							}
						}
					}
					return;
				}
			}
			foreach (MultiEffectContainer multiEffectContainer2 in this.thrusterEffectContainers)
			{
				foreach (ParticleSystem particleSystem2 in multiEffectContainer2.effects)
				{
					if (particleSystem2 != null && particleSystem2.isPaused)
					{
						particleSystem2.Play();
					}
				}
			}
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x000CA2F0 File Offset: 0x000C84F0
		private void OnRadiatorDestroyed(ShipRadiatorDestroyed e)
		{
			foreach (GameObject gameObject in this.WhichRadiators(this.ship.template))
			{
				if (gameObject != null && !e.ship.hull.simpleHull)
				{
					gameObject.GetComponent<RadiatorVisController>().OnRadiatorDestroyed(!this.ship.radiatorsExtended);
				}
			}
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x000CA37C File Offset: 0x000C857C
		public void OnRadiatorRepaired()
		{
			foreach (GameObject gameObject in this.WhichRadiators(this.ship.template))
			{
				if (gameObject != null && !this.ship.hull.simpleHull)
				{
					gameObject.GetComponent<RadiatorVisController>().OnRadiatorRepaired();
				}
			}
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x000CA3FC File Offset: 0x000C85FC
		public void AssignAnimationToSelectionSprite(MarkerController.MarkerAnimations animationValue)
		{
			if (this.currentSelectionAnimation != animationValue)
			{
				if (this.selectionAnim != null && this.selectionRenderer != null)
				{
					Sprite sprite;
					RuntimeAnimatorController runtimeAnimatorController;
					switch (animationValue)
					{
					case MarkerController.MarkerAnimations.Targeting:
						sprite = Resources.Load<Sprite>("Selection Reticle/ReticleSpriteSheet");
						runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Selection Reticle/TI_selection_reticle");
						this.selectionAnimatorController = runtimeAnimatorController;
						this.selectionRenderer.sprite = sprite;
						goto IL_0156;
					case MarkerController.MarkerAnimations.RedSquare:
						sprite = Resources.Load<Sprite>("Square Reticle/RedSquare/RedSquareReticleSS");
						runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Square Reticle/RedSquare/RedAnimator");
						this.selectionAnimatorController = runtimeAnimatorController;
						this.selectionRenderer.sprite = sprite;
						goto IL_0156;
					case MarkerController.MarkerAnimations.GreenSquare:
						sprite = Resources.Load<Sprite>("Square Reticle/GreenSquare/GreenSquareReticleSS");
						runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Square Reticle/GreenSquare/GreenAnimator");
						this.selectionAnimatorController = runtimeAnimatorController;
						this.selectionRenderer.sprite = sprite;
						goto IL_0156;
					case MarkerController.MarkerAnimations.AlienChevron:
						sprite = Resources.Load<Sprite>("AlienReticle/AlienReticle_Anim_SS");
						runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("AlienReticle/AlienReticle_Anim_Animator");
						this.selectionAnimatorController = runtimeAnimatorController;
						this.selectionRenderer.sprite = sprite;
						goto IL_0156;
					case MarkerController.MarkerAnimations.RedTargetSquare:
						sprite = Resources.Load<Sprite>("Square Reticle/RedTarget/RedTargetZoomSS");
						runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Square Reticle/RedTarget/RedAnimator");
						this.selectionAnimatorController = runtimeAnimatorController;
						this.selectionRenderer.sprite = sprite;
						goto IL_0156;
					}
					sprite = Resources.Load<Sprite>("Square Reticle/CyanSquare/CyanSquareReticleSS");
					runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Square Reticle/CyanSquare/CyanAnimator");
					this.selectionAnimatorController = runtimeAnimatorController;
					this.selectionRenderer.sprite = sprite;
					IL_0156:
					this.selectionAnim.runtimeAnimatorController = runtimeAnimatorController;
				}
				this.currentSelectionAnimation = animationValue;
			}
		}

		// Token: 0x0600256E RID: 9582 RVA: 0x000CA574 File Offset: 0x000C8774
		public void StartSelectionAnimation()
		{
			if (this.selectionAnimObject == null)
			{
				return;
			}
			if (this.selectionAnimating)
			{
				this.StopSelectionAnimation();
			}
			if (this.selectionAnimObject != null)
			{
				this.selectionAnimObject.SetActive(true);
			}
			if (this.selectionAnim != null)
			{
				this.selectionAnim.SetTrigger("Active");
			}
			this.selectionAnimating = true;
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x000CA5E0 File Offset: 0x000C87E0
		public void StopSelectionAnimation()
		{
			if (this.selectionAnimating)
			{
				if (this.selectionAnim != null)
				{
					this.selectionAnim.SetTrigger("Exit");
				}
				if (this.selectionAnimObject != null)
				{
					this.selectionAnimObject.SetActive(false);
				}
				this.selectionAnimating = false;
			}
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x000CA634 File Offset: 0x000C8834
		public void StartGroupSelectionAnimation()
		{
			if (this.groupSelectionAnimObject == null)
			{
				return;
			}
			if (this.groupSelectionAnimating)
			{
				this.StopGroupSelectionAnimation();
			}
			if (this.groupSelectionAnimObject != null)
			{
				this.groupSelectionAnimObject.SetActive(true);
			}
			if (this.groupSelectionAnim != null)
			{
				this.groupSelectionAnim.SetTrigger("Active");
			}
			this.groupSelectionAnimating = true;
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x000CA6A0 File Offset: 0x000C88A0
		public void StopGroupSelectionAnimation()
		{
			if (this.groupSelectionAnimating)
			{
				if (this.groupSelectionAnim != null)
				{
					this.groupSelectionAnim.SetTrigger("Exit");
				}
				if (this.groupSelectionAnimObject != null)
				{
					this.groupSelectionAnimObject.SetActive(false);
				}
				this.groupSelectionAnimating = false;
			}
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x000CA6F4 File Offset: 0x000C88F4
		public SpaceCouncilorController AddCouncilorMarker(TICouncilorState councilor, TISpaceShipState ship, int idx)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(GameControl.assetLoader.LoadAsset<GameObject>("ui/StationCouncilorMarker"), base.transform);
			gameObject.name = new StringBuilder(gameObject.name).Append("_").Append(idx).ToString();
			gameObject.transform.localPosition = new Vector3(0f, this.GetMouseColliderDimensions(ship.hull).x + 8f, (float)(idx * 15 * ((idx % 2 == 0) ? 1 : (-1))));
			gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			SpaceCouncilorController component = gameObject.GetComponent<SpaceCouncilorController>();
			component.Initialize(this, ship);
			component.UpdateController(councilor);
			return component;
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x000CA7AF File Offset: 0x000C89AF
		private void Awake()
		{
			this.RadiatorsExtended = true;
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x000CA7B8 File Offset: 0x000C89B8
		private void OnDisable()
		{
			GameControl.eventManager.RemoveListener<ShipPadlockStateChanged>(new EventManager.EventDelegate<ShipPadlockStateChanged>(this.OnPadlockStateChanged), null);
			GameControl.eventManager.RemoveListener<InitiateExtendRadiatorsEvent>(new EventManager.EventDelegate<InitiateExtendRadiatorsEvent>(this.OnExtendRadiatorsInitiate), null);
			GameControl.eventManager.RemoveListener<InitiateRetractRadiatorsEvent>(new EventManager.EventDelegate<InitiateRetractRadiatorsEvent>(this.OnRetractRadiatorsInitiate), null);
			GameControl.eventManager.RemoveListener<ShipRadiatorDestroyed>(new EventManager.EventDelegate<ShipRadiatorDestroyed>(this.OnRadiatorDestroyed), null);
			GameControl.eventManager.RemoveListener<GameTimeSpeedChanged>(new EventManager.EventDelegate<GameTimeSpeedChanged>(this.OnGameTimeSpeedChanged), null);
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x000CA838 File Offset: 0x000C8A38
		private void OnDestroy()
		{
			this.StopSelectionAnimation();
			this.StopGroupSelectionAnimation();
			GameControl.eventManager.RemoveListener<InitiateExtendRadiatorsEvent>(new EventManager.EventDelegate<InitiateExtendRadiatorsEvent>(this.OnExtendRadiatorsInitiate), null);
			GameControl.eventManager.RemoveListener<InitiateRetractRadiatorsEvent>(new EventManager.EventDelegate<InitiateRetractRadiatorsEvent>(this.OnRetractRadiatorsInitiate), null);
			GameControl.eventManager.RemoveListener<ShipRadiatorDestroyed>(new EventManager.EventDelegate<ShipRadiatorDestroyed>(this.OnRadiatorDestroyed), null);
			GameControl.eventManager.RemoveListener<GameTimeSpeedChanged>(new EventManager.EventDelegate<GameTimeSpeedChanged>(this.OnGameTimeSpeedChanged), null);
			if (this.eventInstance.isValid())
			{
				this.eventInstance.Stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
				this.eventInstance.Release();
			}
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x000CA8D4 File Offset: 0x000C8AD4
		private void OnEnable()
		{
			if (this.ship != null)
			{
				GameControl.eventManager.AddListener<ShipPadlockStateChanged>(new EventManager.EventDelegate<ShipPadlockStateChanged>(this.OnPadlockStateChanged), null, this.ship, true, false);
				GameControl.eventManager.AddListener<InitiateExtendRadiatorsEvent>(new EventManager.EventDelegate<InitiateExtendRadiatorsEvent>(this.OnExtendRadiatorsInitiate), null, this.ship, true, false);
				GameControl.eventManager.AddListener<InitiateRetractRadiatorsEvent>(new EventManager.EventDelegate<InitiateRetractRadiatorsEvent>(this.OnRetractRadiatorsInitiate), null, this.ship, true, false);
				GameControl.eventManager.AddListener<ShipRadiatorDestroyed>(new EventManager.EventDelegate<ShipRadiatorDestroyed>(this.OnRadiatorDestroyed), null, this.ship, true, false);
				GameControl.eventManager.AddListener<GameTimeSpeedChanged>(new EventManager.EventDelegate<GameTimeSpeedChanged>(this.OnGameTimeSpeedChanged), null, null, true, false);
				this.InitDamageLayer();
			}
			if (this.radiatorAnimators != null)
			{
				foreach (Animator animator in this.radiatorAnimators)
				{
					if (animator != null && animator.gameObject.activeSelf)
					{
						if (this.RadiatorsExtended)
						{
							animator.Play("Extend", 0, 1f);
						}
						else
						{
							animator.Play("Collapse", 0, 1f);
						}
					}
				}
			}
		}

		// Token: 0x04001B70 RID: 7024
		protected TISpaceShipState ship;

		// Token: 0x04001B71 RID: 7025
		public Collider[] _shipModalPhysicsColliders;

		// Token: 0x04001B72 RID: 7026
		public GameObject thrusterModel;

		// Token: 0x04001B73 RID: 7027
		public GameObject[] thrusterLocations;

		// Token: 0x04001B74 RID: 7028
		private List<MultiEffectContainer> thrusterEffectContainers;

		// Token: 0x04001B75 RID: 7029
		public List<GameObject> vectorThrusterGOs;

		// Token: 0x04001B76 RID: 7030
		private ParticleSystem[] vectorThrusterEffect = new ParticleSystem[16];

		// Token: 0x04001B77 RID: 7031
		private bool initVectorThrusters;

		// Token: 0x04001B78 RID: 7032
		private string vectorThrusterFXPath;

		// Token: 0x04001B79 RID: 7033
		public EventInstance eventInstance;

		// Token: 0x04001B7A RID: 7034
		public List<ShipWeaponVisController> noseWeaponControllers;

		// Token: 0x04001B7B RID: 7035
		public List<ShipWeaponVisController> dorsalHullWeaponControllers;

		// Token: 0x04001B7C RID: 7036
		public List<ShipWeaponVisController> ventralHullWeaponControllers;

		// Token: 0x04001B7D RID: 7037
		private GameTimeManager gameTime;

		// Token: 0x04001B7E RID: 7038
		[Header("Radiators")]
		public GameObject radiator12;

		// Token: 0x04001B7F RID: 7039
		public GameObject radiator130;

		// Token: 0x04001B80 RID: 7040
		public GameObject radiator3;

		// Token: 0x04001B81 RID: 7041
		public GameObject radiator4;

		// Token: 0x04001B82 RID: 7042
		public GameObject radiator430;

		// Token: 0x04001B83 RID: 7043
		public GameObject radiator6;

		// Token: 0x04001B84 RID: 7044
		public GameObject radiator730;

		// Token: 0x04001B85 RID: 7045
		public GameObject radiator8;

		// Token: 0x04001B86 RID: 7046
		public GameObject radiator9;

		// Token: 0x04001B87 RID: 7047
		public GameObject radiator1030;

		// Token: 0x04001B8A RID: 7050
		protected List<Animator> radiatorAnimators = new List<Animator>();

		// Token: 0x04001B8B RID: 7051
		protected List<ColorAnimationEffect> radiatorEmissivesFx = new List<ColorAnimationEffect>();

		// Token: 0x04001B8C RID: 7052
		public static UnityEvent SpeedChangeEvent;

		// Token: 0x04001B8D RID: 7053
		protected int thrusters;

		// Token: 0x04001B8E RID: 7054
		[HideInInspector]
		public bool mainHullDestroyed;

		// Token: 0x04001B8F RID: 7055
		[Header("Selection UI")]
		public GameObject selectionAnimObject;

		// Token: 0x04001B90 RID: 7056
		public Animator selectionAnim;

		// Token: 0x04001B91 RID: 7057
		public SpriteRenderer selectionRenderer;

		// Token: 0x04001B92 RID: 7058
		private RuntimeAnimatorController selectionAnimatorController;

		// Token: 0x04001B93 RID: 7059
		[HideInInspector]
		public bool selectionAnimating;

		// Token: 0x04001B95 RID: 7061
		public GameObject groupSelectionAnimObject;

		// Token: 0x04001B96 RID: 7062
		public Animator groupSelectionAnim;

		// Token: 0x04001B97 RID: 7063
		public SpriteRenderer groupSelectionRenderer;

		// Token: 0x04001B98 RID: 7064
		[HideInInspector]
		public bool groupSelectionAnimating;

		// Token: 0x04001B99 RID: 7065
		public GameObject padlockIconObject;

		// Token: 0x04001B9A RID: 7066
		private Vector3 baseScale = new Vector3(0.3f, 0.3f, 0.3f);

		// Token: 0x04001B9B RID: 7067
		private float modScale = 0.005f;

		// Token: 0x04001B9C RID: 7068
		private Transform mainCamT;

		// Token: 0x04001B9D RID: 7069
		[Header("VFX")]
		public AbstractEffectController destructionEffectController;

		// Token: 0x04001B9E RID: 7070
		public DamageLayer damageLayer;

		// Token: 0x04001BA1 RID: 7073
		private bool onDestructionCompleteAlreadyCalled;
	}
}
