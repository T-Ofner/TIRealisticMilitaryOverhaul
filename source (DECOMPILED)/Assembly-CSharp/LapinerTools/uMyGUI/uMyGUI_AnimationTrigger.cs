using System;
using System.Collections;
using UnityEngine;

namespace LapinerTools.uMyGUI
{
	// Token: 0x02000519 RID: 1305
	public class uMyGUI_AnimationTrigger : MonoBehaviour
	{
		// Token: 0x0600202C RID: 8236 RVA: 0x000A746B File Offset: 0x000A566B
		private void OnEnable()
		{
			if (this.m_condition == uMyGUI_AnimationTrigger.ETriggerMode.ON_ENABLE)
			{
				this.Play();
			}
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x000A747B File Offset: 0x000A567B
		private void OnDisable()
		{
			if (this.m_condition == uMyGUI_AnimationTrigger.ETriggerMode.ON_DISABLE)
			{
				this.Play();
			}
		}

		// Token: 0x0600202E RID: 8238 RVA: 0x000A748C File Offset: 0x000A568C
		private void uMyGUI_OnActivateTab()
		{
			if (this.m_condition == uMyGUI_AnimationTrigger.ETriggerMode.ON_UMYGUI_ACTIVATETAB)
			{
				this.Play();
				return;
			}
			if (this.m_condition == uMyGUI_AnimationTrigger.ETriggerMode.REDIRECT_ONMYGUI_EVENTS)
			{
				if (this.m_redirectDestination == null)
				{
					Debug.LogError("LE_AnimationTrigger: uMyGUI_OnActivateTab: REDIRECT_ONMYGUI_EVENTS mode requires m_redirectDestination to be set!");
					return;
				}
				if (this.m_redirectDestination.activeInHierarchy)
				{
					this.m_redirectDestination.SendMessage("uMyGUI_OnActivateTab");
				}
			}
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x000A74E8 File Offset: 0x000A56E8
		private void uMyGUI_OnDeactivateTab()
		{
			if (this.m_condition == uMyGUI_AnimationTrigger.ETriggerMode.ON_UMYGUI_DEACTIVATETAB)
			{
				this.Play();
				return;
			}
			if (this.m_condition == uMyGUI_AnimationTrigger.ETriggerMode.REDIRECT_ONMYGUI_EVENTS)
			{
				if (this.m_redirectDestination == null)
				{
					Debug.LogError("LE_AnimationTrigger: uMyGUI_OnDeactivateTab: REDIRECT_ONMYGUI_EVENTS mode requires m_redirectDestination to be set!");
					return;
				}
				if (this.m_redirectDestination.activeInHierarchy)
				{
					this.m_redirectDestination.SendMessage("uMyGUI_OnDeactivateTab");
				}
			}
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x000A7544 File Offset: 0x000A5744
		private void Play()
		{
			if (this.m_animation != null)
			{
				if (this.m_isActivateOnAnimStart)
				{
					this.m_animation.gameObject.SetActive(true);
				}
				if (this.m_isDeactivateOnAnimEnd && this.m_animation[this.m_clipName] != null)
				{
					((this.m_alternativeCoroutineWorker != null) ? this.m_alternativeCoroutineWorker : this).StartCoroutine(this.DeactivateAfterDelay(this.m_animation.gameObject, this.m_animation[this.m_clipName].length));
				}
				this.m_animation.Play(this.m_clipName);
				return;
			}
			Debug.LogError("LE_AnimationTrigger: OnDisable: lost reference to Animation!");
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x000A75FD File Offset: 0x000A57FD
		private IEnumerator DeactivateAfterDelay(GameObject p_object, float p_delay)
		{
			yield return new WaitForSeconds(p_delay);
			if (p_object != null)
			{
				p_object.SetActive(false);
			}
			yield break;
		}

		// Token: 0x0400189C RID: 6300
		[SerializeField]
		private Animation m_animation;

		// Token: 0x0400189D RID: 6301
		[SerializeField]
		private string m_clipName;

		// Token: 0x0400189E RID: 6302
		[SerializeField]
		private uMyGUI_AnimationTrigger.ETriggerMode m_condition;

		// Token: 0x0400189F RID: 6303
		[SerializeField]
		private bool m_isActivateOnAnimStart;

		// Token: 0x040018A0 RID: 6304
		[SerializeField]
		private bool m_isDeactivateOnAnimEnd;

		// Token: 0x040018A1 RID: 6305
		[SerializeField]
		private MonoBehaviour m_alternativeCoroutineWorker;

		// Token: 0x040018A2 RID: 6306
		[SerializeField]
		private GameObject m_redirectDestination;

		// Token: 0x02000C7E RID: 3198
		public enum ETriggerMode
		{
			// Token: 0x04004E3E RID: 20030
			ON_ENABLE,
			// Token: 0x04004E3F RID: 20031
			ON_DISABLE,
			// Token: 0x04004E40 RID: 20032
			ON_UMYGUI_ACTIVATETAB,
			// Token: 0x04004E41 RID: 20033
			ON_UMYGUI_DEACTIVATETAB,
			// Token: 0x04004E42 RID: 20034
			REDIRECT_ONMYGUI_EVENTS
		}
	}
}
