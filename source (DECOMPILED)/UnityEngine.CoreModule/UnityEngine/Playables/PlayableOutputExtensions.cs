using System;

namespace UnityEngine.Playables
{
	// Token: 0x02000404 RID: 1028
	public static class PlayableOutputExtensions
	{
		// Token: 0x0600239D RID: 9117 RVA: 0x0003B5D8 File Offset: 0x000397D8
		public static bool IsOutputNull<U>(this U output) where U : struct, IPlayableOutput
		{
			return output.GetHandle().IsNull();
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x0003B600 File Offset: 0x00039800
		public static bool IsOutputValid<U>(this U output) where U : struct, IPlayableOutput
		{
			return output.GetHandle().IsValid();
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x0003B628 File Offset: 0x00039828
		public static Object GetReferenceObject<U>(this U output) where U : struct, IPlayableOutput
		{
			return output.GetHandle().GetReferenceObject();
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x0003B650 File Offset: 0x00039850
		public static void SetReferenceObject<U>(this U output, Object value) where U : struct, IPlayableOutput
		{
			output.GetHandle().SetReferenceObject(value);
		}

		// Token: 0x060023A1 RID: 9121 RVA: 0x0003B678 File Offset: 0x00039878
		public static Object GetUserData<U>(this U output) where U : struct, IPlayableOutput
		{
			return output.GetHandle().GetUserData();
		}

		// Token: 0x060023A2 RID: 9122 RVA: 0x0003B6A0 File Offset: 0x000398A0
		public static void SetUserData<U>(this U output, Object value) where U : struct, IPlayableOutput
		{
			output.GetHandle().SetUserData(value);
		}

		// Token: 0x060023A3 RID: 9123 RVA: 0x0003B6C8 File Offset: 0x000398C8
		public static Playable GetSourcePlayable<U>(this U output) where U : struct, IPlayableOutput
		{
			return new Playable(output.GetHandle().GetSourcePlayable());
		}

		// Token: 0x060023A4 RID: 9124 RVA: 0x0003B6F4 File Offset: 0x000398F4
		public static void SetSourcePlayable<U, V>(this U output, V value) where U : struct, IPlayableOutput where V : struct, IPlayable
		{
			output.GetHandle().SetSourcePlayable(value.GetHandle(), output.GetSourceOutputPort<U>());
		}

		// Token: 0x060023A5 RID: 9125 RVA: 0x0003B72C File Offset: 0x0003992C
		public static void SetSourcePlayable<U, V>(this U output, V value, int port) where U : struct, IPlayableOutput where V : struct, IPlayable
		{
			output.GetHandle().SetSourcePlayable(value.GetHandle(), port);
		}

		// Token: 0x060023A6 RID: 9126 RVA: 0x0003B760 File Offset: 0x00039960
		public static int GetSourceOutputPort<U>(this U output) where U : struct, IPlayableOutput
		{
			return output.GetHandle().GetSourceOutputPort();
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x0003B788 File Offset: 0x00039988
		public static float GetWeight<U>(this U output) where U : struct, IPlayableOutput
		{
			return output.GetHandle().GetWeight();
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x0003B7B0 File Offset: 0x000399B0
		public static void SetWeight<U>(this U output, float value) where U : struct, IPlayableOutput
		{
			output.GetHandle().SetWeight(value);
		}

		// Token: 0x060023A9 RID: 9129 RVA: 0x0003B7D8 File Offset: 0x000399D8
		public static void PushNotification<U>(this U output, Playable origin, INotification notification, object context = null) where U : struct, IPlayableOutput
		{
			output.GetHandle().PushNotification(origin.GetHandle(), notification, context);
		}

		// Token: 0x060023AA RID: 9130 RVA: 0x0003B808 File Offset: 0x00039A08
		public static INotificationReceiver[] GetNotificationReceivers<U>(this U output) where U : struct, IPlayableOutput
		{
			return output.GetHandle().GetNotificationReceivers();
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x0003B830 File Offset: 0x00039A30
		public static void AddNotificationReceiver<U>(this U output, INotificationReceiver receiver) where U : struct, IPlayableOutput
		{
			output.GetHandle().AddNotificationReceiver(receiver);
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x0003B858 File Offset: 0x00039A58
		public static void RemoveNotificationReceiver<U>(this U output, INotificationReceiver receiver) where U : struct, IPlayableOutput
		{
			output.GetHandle().RemoveNotificationReceiver(receiver);
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x0003B880 File Offset: 0x00039A80
		[Obsolete("Method GetSourceInputPort has been renamed to GetSourceOutputPort (UnityUpgradable) -> GetSourceOutputPort<U>(*)", false)]
		public static int GetSourceInputPort<U>(this U output) where U : struct, IPlayableOutput
		{
			return output.GetHandle().GetSourceOutputPort();
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x0003B8A7 File Offset: 0x00039AA7
		[Obsolete("Method SetSourceInputPort has been deprecated. Use SetSourcePlayable(Playable, Port) instead.", false)]
		public static void SetSourceInputPort<U>(this U output, int value) where U : struct, IPlayableOutput
		{
			output.SetSourcePlayable(output.GetSourcePlayable<U>(), value);
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x0003B8A7 File Offset: 0x00039AA7
		[Obsolete("Method SetSourceOutputPort has been deprecated. Use SetSourcePlayable(Playable, Port) instead.", false)]
		public static void SetSourceOutputPort<U>(this U output, int value) where U : struct, IPlayableOutput
		{
			output.SetSourcePlayable(output.GetSourcePlayable<U>(), value);
		}
	}
}
