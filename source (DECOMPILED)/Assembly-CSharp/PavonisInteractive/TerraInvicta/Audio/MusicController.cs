using System;
using System.Collections;
using FMOD.Studio;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PavonisInteractive.TerraInvicta.Audio
{
	// Token: 0x020009CE RID: 2510
	public class MusicController : MonoBehaviour
	{
		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x06005E25 RID: 24101 RVA: 0x002C2877 File Offset: 0x002C0A77
		public static MusicController Instance
		{
			get
			{
				return MusicController._instance;
			}
		}

		// Token: 0x06005E26 RID: 24102 RVA: 0x002C287E File Offset: 0x002C0A7E
		private void Awake()
		{
			if (MusicController._instance != null && MusicController._instance != this)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			MusicController._instance = this;
			global::UnityEngine.Object.DontDestroyOnLoad(this);
		}

		// Token: 0x06005E27 RID: 24103 RVA: 0x002C28B2 File Offset: 0x002C0AB2
		private void Start()
		{
			if (this.currentMusicInstance.isValid())
			{
				this.currentMusicInstance.SetVolume(1f);
			}
			this.PlaySceneMusic();
			SceneManager.sceneLoaded += this.ChangedActiveScene;
		}

		// Token: 0x06005E28 RID: 24104 RVA: 0x002C28E9 File Offset: 0x002C0AE9
		public void ChangeMusicScene()
		{
			base.StartCoroutine(this.ChangeMusic());
		}

		// Token: 0x06005E29 RID: 24105 RVA: 0x002C28F8 File Offset: 0x002C0AF8
		public void VolumeUpdated()
		{
			base.StartCoroutine(AudioManager.FadeAudio(this.currentMusicInstance, this.musicFadeTime, TIPlayerProfileManager.musicVolumeModifier()));
		}

		// Token: 0x06005E2A RID: 24106 RVA: 0x002C2918 File Offset: 0x002C0B18
		private void PlaySceneMusic()
		{
			if (SceneManager.GetActiveScene() == SceneManager.GetSceneByBuildIndex(0))
			{
				this.StopFanfare();
				AudioManager.CreateFMODObjects("event:/Music/Menu/trig_Music_MainMenu", out this.currentMusicDescription, out this.currentMusicInstance);
			}
			else if (TIGlobalValuesState.isSpaceCombatEnabled)
			{
				AudioManager.CreateFMODObjects("event:/Music/Battle/trig_Music_BattleLayer_Shuffle", out this.currentMusicDescription, out this.currentMusicInstance);
			}
			else if (GameControl.control.activePlayer != null)
			{
				this.musicProgression = GameControl.control.activePlayer.GetDesiredMusicProgression();
				switch (this.musicProgression)
				{
				case CampaignMusicProgression.EarlyGame:
					AudioManager.CreateFMODObjects("event:/Music/trig_Music_All_Random", out this.currentMusicDescription, out this.currentMusicInstance);
					break;
				case CampaignMusicProgression.MidGame:
					AudioManager.CreateFMODObjects("event:/Music/trig_Music_All_Midgame", out this.currentMusicDescription, out this.currentMusicInstance);
					break;
				case CampaignMusicProgression.LateGame:
					AudioManager.CreateFMODObjects("event:/Music/trig_Music_All_Lategame", out this.currentMusicDescription, out this.currentMusicInstance);
					break;
				}
			}
			this.currentMusicInstance.Play();
			if (!this.playingFanfare)
			{
				base.StartCoroutine(AudioManager.FadeAudio(this.currentMusicInstance, this.musicFadeTime, 1f));
			}
		}

		// Token: 0x06005E2B RID: 24107 RVA: 0x002C2A33 File Offset: 0x002C0C33
		private void ChangedActiveScene(Scene scene, LoadSceneMode loadSceneMode)
		{
			base.StartCoroutine(this.WaitForScene(scene));
		}

		// Token: 0x06005E2C RID: 24108 RVA: 0x002C2A43 File Offset: 0x002C0C43
		private IEnumerator WaitForScene(Scene scene)
		{
			while (!GameControl.bootstrapFinished && scene.buildIndex != 0)
			{
				yield return new WaitForSeconds(1f);
			}
			base.StartCoroutine(this.ChangeMusic());
			yield break;
		}

		// Token: 0x06005E2D RID: 24109 RVA: 0x002C2A59 File Offset: 0x002C0C59
		private IEnumerator ChangeMusic()
		{
			this.currentMusicInstance.Stop(STOP_MODE.ALLOWFADEOUT);
			while (!this.currentMusicInstance.IsStopped())
			{
				yield return new WaitForSeconds(1f);
			}
			this.currentMusicInstance.SetVolume(0f);
			this.PlaySceneMusic();
			yield break;
		}

		// Token: 0x06005E2E RID: 24110 RVA: 0x002C2A68 File Offset: 0x002C0C68
		public void PlayFanfare(string path)
		{
			if (this.playingFanfare)
			{
				return;
			}
			this.playingFanfare = true;
			base.StartCoroutine(this.StartFanfare(path));
		}

		// Token: 0x06005E2F RID: 24111 RVA: 0x002C2A88 File Offset: 0x002C0C88
		private IEnumerator StartFanfare(string path)
		{
			yield return new WaitForSeconds(this.musicFadeTime);
			if (!string.IsNullOrEmpty(path))
			{
				if (AudioManager.VerifyPath(path, false))
				{
					this.currentFanfareInstance = AudioManager.CreateFMODInstance(path);
					if (this.currentFanfareInstance.isValid() && !this.currentFanfareInstance.IsPlaying())
					{
						this.currentFanfareInstance.Play();
					}
					else
					{
						Debug.LogError("Fanfare instance not valid, " + path);
						this.playingFanfare = false;
					}
				}
				else
				{
					this.playingFanfare = false;
					Debug.Log("Failed to Find Fanfare Path, + " + path);
				}
			}
			base.StartCoroutine(AudioManager.FadeAudio(this.currentMusicInstance, this.musicFadeTime / 2f, 0f));
			base.StartCoroutine(this.UpdateFanFare());
			yield break;
		}

		// Token: 0x06005E30 RID: 24112 RVA: 0x002C2A9E File Offset: 0x002C0C9E
		private IEnumerator UpdateFanFare()
		{
			while (this.playingFanfare)
			{
				yield return null;
				if (this.currentFanfareInstance.IsStopped())
				{
					yield return null;
					this.playingFanfare = false;
					this.currentFanfareInstance.Release();
					base.StartCoroutine(AudioManager.FadeAudio(this.currentMusicInstance, this.musicFadeTime, 1f));
				}
			}
			yield break;
		}

		// Token: 0x06005E31 RID: 24113 RVA: 0x002C2AAD File Offset: 0x002C0CAD
		private void StopFanfare()
		{
			if (this.currentFanfareInstance.isValid())
			{
				this.currentFanfareInstance.Stop(STOP_MODE.IMMEDIATE);
			}
		}

		// Token: 0x06005E32 RID: 24114 RVA: 0x002C2AC9 File Offset: 0x002C0CC9
		private void Update()
		{
		}

		// Token: 0x040042EC RID: 17132
		private EventDescription currentMusicDescription;

		// Token: 0x040042ED RID: 17133
		private EventInstance currentMusicInstance;

		// Token: 0x040042EE RID: 17134
		private EventInstance currentFanfareInstance;

		// Token: 0x040042EF RID: 17135
		[SerializeField]
		private float musicFadeTime = 2f;

		// Token: 0x040042F0 RID: 17136
		private static MusicController _instance;

		// Token: 0x040042F1 RID: 17137
		private CampaignMusicProgression musicProgression;

		// Token: 0x040042F2 RID: 17138
		private bool playingFanfare;
	}
}
