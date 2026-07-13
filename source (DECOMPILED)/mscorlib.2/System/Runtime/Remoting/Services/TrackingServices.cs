using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;

namespace System.Runtime.Remoting.Services
{
	// Token: 0x020007A8 RID: 1960
	[ComVisible(true)]
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
	public class TrackingServices
	{
		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x060045B2 RID: 17842 RVA: 0x000ED034 File Offset: 0x000EC034
		private static object TrackingServicesSyncObject
		{
			get
			{
				if (TrackingServices.s_TrackingServicesSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref TrackingServices.s_TrackingServicesSyncObject, obj, null);
				}
				return TrackingServices.s_TrackingServicesSyncObject;
			}
		}

		// Token: 0x060045B3 RID: 17843 RVA: 0x000ED060 File Offset: 0x000EC060
		public static void RegisterTrackingHandler(ITrackingHandler handler)
		{
			lock (TrackingServices.TrackingServicesSyncObject)
			{
				if (handler == null)
				{
					throw new ArgumentNullException("handler");
				}
				if (-1 != TrackingServices.Match(handler))
				{
					throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_TrackingHandlerAlreadyRegistered"), new object[] { "handler" }));
				}
				if (TrackingServices._Handlers == null || TrackingServices._Size == TrackingServices._Handlers.Length)
				{
					ITrackingHandler[] array = new ITrackingHandler[TrackingServices._Size * 2 + 4];
					if (TrackingServices._Handlers != null)
					{
						Array.Copy(TrackingServices._Handlers, array, TrackingServices._Size);
					}
					TrackingServices._Handlers = array;
				}
				TrackingServices._Handlers[TrackingServices._Size++] = handler;
			}
		}

		// Token: 0x060045B4 RID: 17844 RVA: 0x000ED12C File Offset: 0x000EC12C
		public static void UnregisterTrackingHandler(ITrackingHandler handler)
		{
			lock (TrackingServices.TrackingServicesSyncObject)
			{
				if (handler == null)
				{
					throw new ArgumentNullException("handler");
				}
				int num = TrackingServices.Match(handler);
				if (-1 == num)
				{
					throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_HandlerNotRegistered"), new object[] { handler }));
				}
				Array.Copy(TrackingServices._Handlers, num + 1, TrackingServices._Handlers, num, TrackingServices._Size - num - 1);
				TrackingServices._Size--;
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x060045B5 RID: 17845 RVA: 0x000ED1C8 File Offset: 0x000EC1C8
		public static ITrackingHandler[] RegisteredHandlers
		{
			get
			{
				ITrackingHandler[] array;
				lock (TrackingServices.TrackingServicesSyncObject)
				{
					if (TrackingServices._Size == 0)
					{
						array = new ITrackingHandler[0];
					}
					else
					{
						ITrackingHandler[] array2 = new ITrackingHandler[TrackingServices._Size];
						for (int i = 0; i < TrackingServices._Size; i++)
						{
							array2[i] = TrackingServices._Handlers[i];
						}
						array = array2;
					}
				}
				return array;
			}
		}

		// Token: 0x060045B6 RID: 17846 RVA: 0x000ED234 File Offset: 0x000EC234
		internal static void MarshaledObject(object obj, ObjRef or)
		{
			try
			{
				ITrackingHandler[] handlers = TrackingServices._Handlers;
				for (int i = 0; i < TrackingServices._Size; i++)
				{
					handlers[i].MarshaledObject(obj, or);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060045B7 RID: 17847 RVA: 0x000ED278 File Offset: 0x000EC278
		internal static void UnmarshaledObject(object obj, ObjRef or)
		{
			try
			{
				ITrackingHandler[] handlers = TrackingServices._Handlers;
				for (int i = 0; i < TrackingServices._Size; i++)
				{
					handlers[i].UnmarshaledObject(obj, or);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060045B8 RID: 17848 RVA: 0x000ED2BC File Offset: 0x000EC2BC
		internal static void DisconnectedObject(object obj)
		{
			try
			{
				ITrackingHandler[] handlers = TrackingServices._Handlers;
				for (int i = 0; i < TrackingServices._Size; i++)
				{
					handlers[i].DisconnectedObject(obj);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060045B9 RID: 17849 RVA: 0x000ED300 File Offset: 0x000EC300
		private static int Match(ITrackingHandler handler)
		{
			int num = -1;
			for (int i = 0; i < TrackingServices._Size; i++)
			{
				if (TrackingServices._Handlers[i] == handler)
				{
					num = i;
					break;
				}
			}
			return num;
		}

		// Token: 0x040022A2 RID: 8866
		private static ITrackingHandler[] _Handlers = new ITrackingHandler[0];

		// Token: 0x040022A3 RID: 8867
		private static int _Size = 0;

		// Token: 0x040022A4 RID: 8868
		private static object s_TrackingServicesSyncObject = null;
	}
}
