using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using TMPro;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009F7 RID: 2551
	public class SpaceCombatSpeedController : MonoBehaviour
	{
		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x060061E0 RID: 25056 RVA: 0x002D673A File Offset: 0x002D493A
		public bool IsPaused
		{
			get
			{
				return this.gameTime.Paused;
			}
		}

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x060061E1 RID: 25057 RVA: 0x002D6747 File Offset: 0x002D4947
		public string combatTimeString
		{
			get
			{
				return this.combatTimeText.text;
			}
		}

		// Token: 0x060061E2 RID: 25058 RVA: 0x002D6754 File Offset: 0x002D4954
		private void OnEnable()
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			this.Pause();
			GameControl.eventManager.AddListener<CombatSecond>(new EventManager.EventDelegate<CombatSecond>(this.OnCombatSecond), null, null, true, false);
			this.combatTimeText.SetText("00:00");
			this.TimePipsList.SetListSize<PipListItemController>(TemplateManager.global.combatLayerSpeedSettings.Count - 1, false, false);
		}

		// Token: 0x060061E3 RID: 25059 RVA: 0x002D67BF File Offset: 0x002D49BF
		private void OnDisable()
		{
			GameControl.eventManager.RemoveListener<CombatSecond>(new EventManager.EventDelegate<CombatSecond>(this.OnCombatSecond), null);
		}

		// Token: 0x060061E4 RID: 25060 RVA: 0x002D67D8 File Offset: 0x002D49D8
		private void OnDestroy()
		{
			GameControl.eventManager.RemoveListener<CombatSecond>(new EventManager.EventDelegate<CombatSecond>(this.OnCombatSecond), null);
		}

		// Token: 0x060061E5 RID: 25061 RVA: 0x002D67F1 File Offset: 0x002D49F1
		public void Play()
		{
			this.gameTime.Play();
			this.SetSpeedString(this.gameTime.CurrentSpeedSetting);
			this.pauseButton.SetActive(true);
			this.playButton.SetActive(false);
		}

		// Token: 0x060061E6 RID: 25062 RVA: 0x002D6827 File Offset: 0x002D4A27
		public void Pause()
		{
			this.gameTime.Pause();
			this.SetSpeedString(this.gameTime.CurrentSpeedSetting);
			this.pauseButton.SetActive(false);
			this.playButton.SetActive(true);
		}

		// Token: 0x060061E7 RID: 25063 RVA: 0x002D685D File Offset: 0x002D4A5D
		public void TogglePause()
		{
			if (this.gameTime.Paused)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_UnPause", false, false);
				this.Play();
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_Pause", false, false);
			this.Pause();
		}

		// Token: 0x060061E8 RID: 25064 RVA: 0x002D6891 File Offset: 0x002D4A91
		public void PauseNoToggle()
		{
			if (!this.gameTime.Paused)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_Pause", false, false);
				this.Pause();
			}
		}

		// Token: 0x060061E9 RID: 25065 RVA: 0x002D68B2 File Offset: 0x002D4AB2
		public void IncreaseSpeed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_SpeedUp", false, false);
			this.gameTime.IncreaseSpeed();
			this.SetSpeedString(this.gameTime.CurrentSpeedSetting);
		}

		// Token: 0x060061EA RID: 25066 RVA: 0x002D68DD File Offset: 0x002D4ADD
		public void DecreaseSpeed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_SlowDown", false, false);
			this.gameTime.DecreaseSpeed();
			this.SetSpeedString(this.gameTime.CurrentSpeedSetting);
		}

		// Token: 0x060061EB RID: 25067 RVA: 0x002D6908 File Offset: 0x002D4B08
		public void SetSpeed(int speedIndex)
		{
			this.gameTime.SetSpeed(speedIndex, false);
			this.SetSpeedString(this.gameTime.CurrentSpeedSetting);
		}

		// Token: 0x060061EC RID: 25068 RVA: 0x002D6928 File Offset: 0x002D4B28
		private void SetSpeedString(SpeedSetting speed)
		{
			this.speedText.SetText(speed.description);
			int num = 1;
			using (IEnumerator<object> enumerator = this.TimePipsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SpaceCombatSpeedController.<>o__21.<>p__0 == null)
					{
						SpaceCombatSpeedController.<>o__21.<>p__0 = CallSite<Func<CallSite, object, PipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PipListItemController), typeof(SpaceCombatSpeedController)));
					}
					PipListItemController pipListItemController = SpaceCombatSpeedController.<>o__21.<>p__0.Target(SpaceCombatSpeedController.<>o__21.<>p__0, enumerator.Current);
					if (speed.multiplier != 0f)
					{
						if (this.gameTime.currentSpeedIndex < num)
						{
							pipListItemController.SetPipStatus(false, false);
						}
						else
						{
							pipListItemController.SetPipStatus(true, false);
						}
					}
					else if (this.gameTime.lastSpeedIndex < num)
					{
						pipListItemController.SetPipStatus(false, false);
					}
					else
					{
						pipListItemController.SetPipStatus(true, false);
					}
					num++;
				}
			}
		}

		// Token: 0x060061ED RID: 25069 RVA: 0x002D6A1C File Offset: 0x002D4C1C
		private void OnCombatSecond(CombatSecond e)
		{
			this.UpdateClock();
		}

		// Token: 0x060061EE RID: 25070 RVA: 0x002D6A24 File Offset: 0x002D4C24
		private void UpdateClock()
		{
			this.combatTimeText.SetText(this.ToTimeString((int)GameControl.spaceCombat.combatDuration_s));
		}

		// Token: 0x060061EF RID: 25071 RVA: 0x002D6A42 File Offset: 0x002D4C42
		public void UpdateClockDisplay()
		{
			this.SetSpeedString(this.gameTime.CurrentSpeedSetting);
		}

		// Token: 0x060061F0 RID: 25072 RVA: 0x002D6A58 File Offset: 0x002D4C58
		private string ToTimeString(int seconds)
		{
			int num = seconds / 60;
			seconds %= 60;
			if (num >= 60)
			{
				int num2 = num / 60;
				num %= 60;
				return string.Format("{0,2:D2}:{1,2:D2}:{2,2:D2}", num2, num, seconds);
			}
			return string.Format("{0,2:D2}:{1,2:D2}", num, seconds);
		}

		// Token: 0x04004488 RID: 17544
		public GameObject pauseButton;

		// Token: 0x04004489 RID: 17545
		public GameObject playButton;

		// Token: 0x0400448A RID: 17546
		[SerializeField]
		private TMP_Text combatTimeText;

		// Token: 0x0400448B RID: 17547
		[SerializeField]
		private TMP_Text speedText;

		// Token: 0x0400448C RID: 17548
		[SerializeField]
		private TMP_Text speedPausedText;

		// Token: 0x0400448D RID: 17549
		public ListManagerBase TimePipsList;

		// Token: 0x0400448E RID: 17550
		private GameTimeManager gameTime;
	}
}
