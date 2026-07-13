using System;

namespace UnityEngine
{
	// Token: 0x020001CD RID: 461
	public class ResourcesAPI
	{
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x0600148E RID: 5262 RVA: 0x000214A5 File Offset: 0x0001F6A5
		internal static ResourcesAPI ActiveAPI
		{
			get
			{
				return ResourcesAPI.overrideAPI ?? ResourcesAPI.s_DefaultAPI;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x0600148F RID: 5263 RVA: 0x000214B5 File Offset: 0x0001F6B5
		// (set) Token: 0x06001490 RID: 5264 RVA: 0x000214BC File Offset: 0x0001F6BC
		public static ResourcesAPI overrideAPI { get; set; }

		// Token: 0x06001491 RID: 5265 RVA: 0x00018CE2 File Offset: 0x00016EE2
		protected internal ResourcesAPI()
		{
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x000214C4 File Offset: 0x0001F6C4
		protected internal virtual Object[] FindObjectsOfTypeAll(Type systemTypeInstance)
		{
			return ResourcesAPIInternal.FindObjectsOfTypeAll(systemTypeInstance);
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x000214CC File Offset: 0x0001F6CC
		protected internal virtual Shader FindShaderByName(string name)
		{
			return ResourcesAPIInternal.FindShaderByName(name);
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x000214D4 File Offset: 0x0001F6D4
		protected internal virtual Object Load(string path, Type systemTypeInstance)
		{
			return ResourcesAPIInternal.Load(path, systemTypeInstance);
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x000214DD File Offset: 0x0001F6DD
		protected internal virtual Object[] LoadAll(string path, Type systemTypeInstance)
		{
			return ResourcesAPIInternal.LoadAll(path, systemTypeInstance);
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x000214E8 File Offset: 0x0001F6E8
		protected internal virtual ResourceRequest LoadAsync(string path, Type systemTypeInstance)
		{
			ResourceRequest resourceRequest = ResourcesAPIInternal.LoadAsyncInternal(path, systemTypeInstance);
			resourceRequest.m_Path = path;
			resourceRequest.m_Type = systemTypeInstance;
			return resourceRequest;
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x00021511 File Offset: 0x0001F711
		protected internal virtual void UnloadAsset(Object assetToUnload)
		{
			ResourcesAPIInternal.UnloadAsset(assetToUnload);
		}

		// Token: 0x0400073E RID: 1854
		private static ResourcesAPI s_DefaultAPI = new ResourcesAPI();
	}
}
