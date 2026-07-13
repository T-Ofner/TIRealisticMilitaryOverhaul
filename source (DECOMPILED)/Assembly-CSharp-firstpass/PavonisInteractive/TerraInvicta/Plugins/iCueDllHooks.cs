using System;
using Corsair.GameSDK;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Plugins
{
	// Token: 0x02000003 RID: 3
	public class iCueDllHooks : IDisposable
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002188 File Offset: 0x00000388
		public static iCueDllHooks Instance
		{
			get
			{
				if (Application.platform != RuntimePlatform.WindowsEditor && Application.platform != RuntimePlatform.WindowsPlayer)
				{
					return null;
				}
				if (!iCueDllHooks._disposed && iCueDllHooks.s_instance == null)
				{
					iCueDllHooks.s_instance = new iCueDllHooks();
				}
				iCueDllHooks iCueDllHooks = iCueDllHooks.s_instance;
				if (iCueDllHooks == null || !iCueDllHooks.SuccessfullyInitialized)
				{
					return null;
				}
				return iCueDllHooks.s_instance;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000021DC File Offset: 0x000003DC
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000021E4 File Offset: 0x000003E4
		public bool SuccessfullyInitialized { get; private set; }

		// Token: 0x0600000A RID: 10 RVA: 0x000021F0 File Offset: 0x000003F0
		public iCueDllHooks()
		{
			try
			{
				this._sdk = CgSdkClient.GetInstance();
				this._protocolDetails = this._sdk.PerformProtocolHandshake();
				this._sdk.RequestControl();
				this._sdk.SetGame("TerraInvicta");
				this.SuccessfullyInitialized = true;
			}
			catch (Exception ex)
			{
				Debug.LogError("iCue failed to initialize. " + ex.Message);
				this.SuccessfullyInitialized = false;
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002274 File Offset: 0x00000474
		public void Dispose()
		{
			iCueDllHooks._disposed = true;
			this._sdk.ReleaseControl();
			this._sdk = null;
			iCueDllHooks.s_instance = null;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002295 File Offset: 0x00000495
		public void ClearState(string stateName)
		{
			this._sdk.ClearState(stateName);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022A4 File Offset: 0x000004A4
		public void SetState(string stateName)
		{
			this._sdk.SetState(stateName);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022B3 File Offset: 0x000004B3
		public void TriggerEvent(string eventName)
		{
			this._sdk.SetEvent(eventName);
		}

		// Token: 0x04000003 RID: 3
		private static bool _disposed;

		// Token: 0x04000004 RID: 4
		private static iCueDllHooks s_instance;

		// Token: 0x04000005 RID: 5
		private CgSdkClient _sdk;

		// Token: 0x04000006 RID: 6
		private ProtocolDetails _protocolDetails;
	}
}
