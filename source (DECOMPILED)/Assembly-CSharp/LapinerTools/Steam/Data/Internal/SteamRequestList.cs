using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Steamworks;

namespace LapinerTools.Steam.Data.Internal
{
	// Token: 0x0200053B RID: 1339
	public class SteamRequestList
	{
		// Token: 0x0600223C RID: 8764 RVA: 0x000B16FC File Offset: 0x000AF8FC
		public void Add<T>(CallResult<T> p_request)
		{
			Type typeFromHandle = typeof(T);
			List<object> list;
			if (!this.m_requests.TryGetValue(typeFromHandle, out list))
			{
				list = new List<object>();
				this.m_requests.Add(typeFromHandle, list);
			}
			list.Add(p_request);
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x000B173E File Offset: 0x000AF93E
		public int Count()
		{
			return this.m_requests.Values.Sum<List<object>>((List<object> requestList) => requestList.Count);
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x000B1770 File Offset: 0x000AF970
		public int Count<T>()
		{
			Type typeFromHandle = typeof(T);
			List<object> list;
			if (this.m_requests.TryGetValue(typeFromHandle, out list))
			{
				return list.Count;
			}
			return 0;
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x000B17A0 File Offset: 0x000AF9A0
		public void Clear<T>()
		{
			Type typeFromHandle = typeof(T);
			List<object> list;
			if (this.m_requests.TryGetValue(typeFromHandle, out list))
			{
				list.Clear();
			}
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x000B17D0 File Offset: 0x000AF9D0
		public void RemoveInactive()
		{
			foreach (KeyValuePair<Type, List<object>> keyValuePair in this.m_requests)
			{
				base.GetType().GetMethod("RemoveInactiveInternal", BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(new Type[] { keyValuePair.Key })
					.Invoke(this, new object[] { keyValuePair.Value });
			}
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x000B185C File Offset: 0x000AFA5C
		public void RemoveInactive<T>()
		{
			Type typeFromHandle = typeof(T);
			List<object> list;
			if (this.m_requests.TryGetValue(typeFromHandle, out list))
			{
				base.GetType().GetMethod("RemoveInactiveInternal", BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(new Type[] { typeFromHandle })
					.Invoke(this, new object[] { list });
			}
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x000B18B8 File Offset: 0x000AFAB8
		public void Cancel()
		{
			foreach (KeyValuePair<Type, List<object>> keyValuePair in this.m_requests)
			{
				base.GetType().GetMethod("CancelInternal", BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(new Type[] { keyValuePair.Key })
					.Invoke(this, new object[] { keyValuePair.Value });
			}
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x000B1944 File Offset: 0x000AFB44
		public void Cancel<T>()
		{
			Type typeFromHandle = typeof(T);
			List<object> list;
			if (this.m_requests.TryGetValue(typeFromHandle, out list))
			{
				base.GetType().GetMethod("CancelInternal", BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(new Type[] { typeFromHandle })
					.Invoke(this, new object[] { list });
			}
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x000B19A0 File Offset: 0x000AFBA0
		private static void CancelInternal<T>(List<object> p_requests)
		{
			for (int i = p_requests.Count - 1; i >= 0; i--)
			{
				(p_requests[i] as CallResult<T>).Cancel();
			}
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x000B19D4 File Offset: 0x000AFBD4
		private static void RemoveInactiveInternal<T>(List<object> p_requests)
		{
			for (int i = p_requests.Count - 1; i >= 0; i--)
			{
				if (!(p_requests[i] as CallResult<T>).IsActive())
				{
					p_requests.RemoveAt(i);
				}
			}
		}

		// Token: 0x040019B8 RID: 6584
		private Dictionary<Type, List<object>> m_requests = new Dictionary<Type, List<object>>();
	}
}
