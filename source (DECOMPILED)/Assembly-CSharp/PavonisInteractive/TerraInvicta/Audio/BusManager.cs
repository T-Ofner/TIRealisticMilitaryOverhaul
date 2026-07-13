using System;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Audio
{
	// Token: 0x020009CB RID: 2507
	public static class BusManager
	{
		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x06005DFD RID: 24061 RVA: 0x002C2447 File Offset: 0x002C0647
		// (set) Token: 0x06005DFE RID: 24062 RVA: 0x002C244E File Offset: 0x002C064E
		public static Bus Master { get; private set; }

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x06005DFF RID: 24063 RVA: 0x002C2456 File Offset: 0x002C0656
		// (set) Token: 0x06005E00 RID: 24064 RVA: 0x002C245D File Offset: 0x002C065D
		public static Bus SFX { get; private set; }

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x06005E01 RID: 24065 RVA: 0x002C2465 File Offset: 0x002C0665
		// (set) Token: 0x06005E02 RID: 24066 RVA: 0x002C246C File Offset: 0x002C066C
		public static Bus UI { get; private set; }

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x06005E03 RID: 24067 RVA: 0x002C2474 File Offset: 0x002C0674
		// (set) Token: 0x06005E04 RID: 24068 RVA: 0x002C247B File Offset: 0x002C067B
		public static Bus UI_Special_UI_Reverb { get; private set; }

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x06005E05 RID: 24069 RVA: 0x002C2483 File Offset: 0x002C0683
		// (set) Token: 0x06005E06 RID: 24070 RVA: 0x002C248A File Offset: 0x002C068A
		public static Bus Voice { get; private set; }

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x06005E07 RID: 24071 RVA: 0x002C2492 File Offset: 0x002C0692
		// (set) Token: 0x06005E08 RID: 24072 RVA: 0x002C2499 File Offset: 0x002C0699
		public static Bus Ambient { get; private set; }

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x06005E09 RID: 24073 RVA: 0x002C24A1 File Offset: 0x002C06A1
		// (set) Token: 0x06005E0A RID: 24074 RVA: 0x002C24A8 File Offset: 0x002C06A8
		public static Bus Music { get; private set; }

		// Token: 0x06005E0C RID: 24076 RVA: 0x002C24B2 File Offset: 0x002C06B2
		public static void Initialize()
		{
			BusManager.GetBuses();
			BusManager.SetInitialVolume();
		}

		// Token: 0x06005E0D RID: 24077 RVA: 0x002C24C0 File Offset: 0x002C06C0
		private static void GetBuses()
		{
			BusManager.Master = RuntimeManager.GetBus("bus:/Master");
			BusManager.SFX = RuntimeManager.GetBus("bus:/Master/SFX");
			BusManager.UI = RuntimeManager.GetBus("bus:/Master/UI");
			BusManager.Voice = RuntimeManager.GetBus("bus:/Master/Voice Processing");
			BusManager.Ambient = RuntimeManager.GetBus("bus:/Master/Ambient");
			BusManager.Music = RuntimeManager.GetBus("bus:/Master/Music");
			BusManager.UI_Special_UI_Reverb = RuntimeManager.GetBus("bus:/Master/UI_SPECIAL_UI_REVERB");
		}

		// Token: 0x06005E0E RID: 24078 RVA: 0x002C2538 File Offset: 0x002C0738
		private static void SetInitialVolume()
		{
			BusManager.SetVolume(BusManager.Master, TIPlayerProfileManager.GetFloatByKey("VolumeMaster", 50f) / 100f);
			BusManager.SetVolume(BusManager.SFX, TIPlayerProfileManager.GetFloatByKey("VolumeEffects", 50f) / 100f);
			BusManager.SetVolume(BusManager.UI, TIPlayerProfileManager.GetFloatByKey("VolumeUI", 50f) / 100f);
			BusManager.SetVolume(BusManager.Voice, TIPlayerProfileManager.GetFloatByKey("VolumeVoice", 50f) / 100f);
			BusManager.SetVolume(BusManager.Ambient, TIPlayerProfileManager.GetFloatByKey("VolumeAmbience", 50f) / 100f);
			BusManager.SetVolume(BusManager.Music, TIPlayerProfileManager.GetFloatByKey("VolumeMusic", 50f) / 100f);
			BusManager.SetVolume(BusManager.UI_Special_UI_Reverb, TIPlayerProfileManager.GetFloatByKey("VolumeUI", 50f) / 100f);
		}

		// Token: 0x06005E0F RID: 24079 RVA: 0x002C261E File Offset: 0x002C081E
		public static void SetVolume(Bus bus, float volume)
		{
			bus.setVolume(Mathf.Clamp01(volume));
		}

		// Token: 0x06005E10 RID: 24080 RVA: 0x002C2630 File Offset: 0x002C0830
		public static float GetVolume(Bus bus)
		{
			float num;
			bus.getVolume(out num);
			return num;
		}

		// Token: 0x06005E11 RID: 24081 RVA: 0x002C2648 File Offset: 0x002C0848
		public static void StopAllEvents(Bus bus, FMOD.Studio.STOP_MODE stopMode = FMOD.Studio.STOP_MODE.IMMEDIATE)
		{
			bus.stopAllEvents(stopMode);
		}
	}
}
