using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Audio
{
	// Token: 0x020009C9 RID: 2505
	public class AudioInitializer : MonoBehaviour
	{
		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x06005DE3 RID: 24035 RVA: 0x002C1EA1 File Offset: 0x002C00A1
		public static AudioInitializer Instance
		{
			get
			{
				return AudioInitializer._instance;
			}
		}

		// Token: 0x06005DE4 RID: 24036 RVA: 0x002C1EA8 File Offset: 0x002C00A8
		private void Awake()
		{
			if (AudioInitializer._instance != null && AudioInitializer._instance != this)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
			else
			{
				AudioInitializer._instance = this;
				global::UnityEngine.Object.DontDestroyOnLoad(this);
			}
			ModTemplateManager.LoadFMODBankMods();
			this.LoadAllFMODBanks();
			BusManager.Initialize();
			AudioManager.Initialize();
		}

		// Token: 0x06005DE5 RID: 24037 RVA: 0x002C1F00 File Offset: 0x002C0100
		private void LoadAllFMODBanks()
		{
			string[] array = Directory.EnumerateDirectories(Application.streamingAssetsPath + "/Audio/").ToArray<string>();
			List<string> list = new List<string>();
			foreach (string text in array)
			{
				list.AddRange(Directory.GetFiles(text, "*.*", SearchOption.AllDirectories).ToList<string>());
			}
			for (int j = 0; j < list.Count; j++)
			{
				list[j] = list[j].Replace("\\", "/");
			}
			List<string> list2 = list.Where<string>((string s) => s.Contains(".bank") && !s.Contains(".meta")).ToList<string>();
			new List<string>();
			foreach (string text2 in list2)
			{
				Debug.Log("Loading FMOD bank " + text2);
				Bank bank;
				RuntimeManager.StudioSystem.loadBankFile(text2, LOAD_BANK_FLAGS.NORMAL, out bank);
			}
		}

		// Token: 0x040042DB RID: 17115
		private static AudioInitializer _instance;
	}
}
