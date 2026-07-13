using System;
using System.Text;
using AOT;
using Steamworks;
using UnityEngine;

// Token: 0x02000414 RID: 1044
[DisallowMultipleComponent]
public class SteamManager : MonoBehaviour
{
	// Token: 0x17000324 RID: 804
	// (get) Token: 0x060015C8 RID: 5576 RVA: 0x0006EF82 File Offset: 0x0006D182
	protected static SteamManager Instance
	{
		get
		{
			if (SteamManager.s_instance == null)
			{
				return new GameObject("SteamManager").AddComponent<SteamManager>();
			}
			return SteamManager.s_instance;
		}
	}

	// Token: 0x17000325 RID: 805
	// (get) Token: 0x060015C9 RID: 5577 RVA: 0x0006EFA6 File Offset: 0x0006D1A6
	public static bool Initialized
	{
		get
		{
			return SteamManager.Instance.m_bInitialized;
		}
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x0006EFB2 File Offset: 0x0006D1B2
	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	protected static void SteamAPIDebugTextHook(int nSeverity, StringBuilder pchDebugText)
	{
		Debug.LogWarning(pchDebugText);
	}

	// Token: 0x060015CB RID: 5579 RVA: 0x0006EFBA File Offset: 0x0006D1BA
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void InitOnPlayMode()
	{
		SteamManager.s_EverInitialized = false;
		SteamManager.s_instance = null;
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x0006EFC8 File Offset: 0x0006D1C8
	protected virtual void Awake()
	{
		if (SteamManager.s_instance != null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		SteamManager.s_instance = this;
		if (SteamManager.s_EverInitialized)
		{
			throw new Exception("Tried to Initialize the SteamAPI twice in one session!");
		}
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (!Packsize.Test())
		{
			Debug.LogError("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.", this);
		}
		if (!DllCheck.Test())
		{
			Debug.LogError("[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.", this);
		}
		if (Application.isEditor)
		{
			return;
		}
		this.m_bInitialized = SteamAPI.Init();
		if (!this.m_bInitialized)
		{
			Debug.LogError("[Steamworks.NET] SteamAPI_Init() failed. Refer to Valve's documentation or the comment above this line for more information.", this);
			return;
		}
		Debug.Log("Steam successfully initialized");
		SteamManager.s_EverInitialized = true;
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x0006F06C File Offset: 0x0006D26C
	protected virtual void OnEnable()
	{
		if (SteamManager.s_instance == null)
		{
			SteamManager.s_instance = this;
		}
		if (!this.m_bInitialized)
		{
			return;
		}
		if (this.m_SteamAPIWarningMessageHook == null)
		{
			this.m_SteamAPIWarningMessageHook = new SteamAPIWarningMessageHook_t(SteamManager.SteamAPIDebugTextHook);
			SteamClient.SetWarningMessageHook(this.m_SteamAPIWarningMessageHook);
		}
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x0006F0BA File Offset: 0x0006D2BA
	protected virtual void OnDestroy()
	{
		if (SteamManager.s_instance != this)
		{
			return;
		}
		SteamManager.s_instance = null;
		if (!this.m_bInitialized)
		{
			return;
		}
		SteamAPI.Shutdown();
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x0006F0DE File Offset: 0x0006D2DE
	protected virtual void Update()
	{
		if (!this.m_bInitialized)
		{
			return;
		}
		SteamAPI.RunCallbacks();
	}

	// Token: 0x04001386 RID: 4998
	protected static bool s_EverInitialized;

	// Token: 0x04001387 RID: 4999
	protected static SteamManager s_instance;

	// Token: 0x04001388 RID: 5000
	protected bool m_bInitialized;

	// Token: 0x04001389 RID: 5001
	protected SteamAPIWarningMessageHook_t m_SteamAPIWarningMessageHook;
}
