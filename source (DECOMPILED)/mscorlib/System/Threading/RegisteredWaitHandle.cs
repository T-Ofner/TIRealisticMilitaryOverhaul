using System;
using System.Runtime.InteropServices;
using Unity;

namespace System.Threading
{
	// Token: 0x020004AC RID: 1196
	[ComVisible(true)]
	public sealed class RegisteredWaitHandle : MarshalByRefObject
	{
		// Token: 0x06003820 RID: 14368 RVA: 0x000CBDF8 File Offset: 0x000C9FF8
		internal RegisteredWaitHandle(WaitHandle waitObject, WaitOrTimerCallback callback, object state, TimeSpan timeout, bool executeOnlyOnce)
		{
			this._waitObject = waitObject;
			this._callback = callback;
			this._state = state;
			this._timeout = timeout;
			this._executeOnlyOnce = executeOnlyOnce;
			this._finalEvent = null;
			this._cancelEvent = new ManualResetEvent(false);
			this._callsInProcess = 0;
			this._unregistered = false;
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x000CBE54 File Offset: 0x000CA054
		internal void Wait(object state)
		{
			bool flag = false;
			try
			{
				this._waitObject.SafeWaitHandle.DangerousAddRef(ref flag);
				RegisteredWaitHandle registeredWaitHandle;
				try
				{
					WaitHandle[] array = new WaitHandle[] { this._waitObject, this._cancelEvent };
					do
					{
						int num = WaitHandle.WaitAny(array, this._timeout, false);
						if (!this._unregistered)
						{
							registeredWaitHandle = this;
							lock (registeredWaitHandle)
							{
								this._callsInProcess++;
							}
							ThreadPool.QueueUserWorkItem(new WaitCallback(this.DoCallBack), num == 258);
						}
					}
					while (!this._unregistered && !this._executeOnlyOnce);
				}
				catch
				{
				}
				registeredWaitHandle = this;
				lock (registeredWaitHandle)
				{
					this._unregistered = true;
					if (this._callsInProcess == 0 && this._finalEvent != null)
					{
						NativeEventCalls.SetEvent(this._finalEvent.SafeWaitHandle);
					}
				}
			}
			catch (ObjectDisposedException)
			{
				if (flag)
				{
					throw;
				}
			}
			finally
			{
				if (flag)
				{
					this._waitObject.SafeWaitHandle.DangerousRelease();
				}
			}
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x000CBFA0 File Offset: 0x000CA1A0
		private void DoCallBack(object timedOut)
		{
			try
			{
				if (this._callback != null)
				{
					this._callback(this._state, (bool)timedOut);
				}
			}
			finally
			{
				lock (this)
				{
					this._callsInProcess--;
					if (this._unregistered && this._callsInProcess == 0 && this._finalEvent != null)
					{
						NativeEventCalls.SetEvent(this._finalEvent.SafeWaitHandle);
					}
				}
			}
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x000CC03C File Offset: 0x000CA23C
		[ComVisible(true)]
		public bool Unregister(WaitHandle waitObject)
		{
			bool flag2;
			lock (this)
			{
				if (this._unregistered)
				{
					flag2 = false;
				}
				else
				{
					this._finalEvent = waitObject;
					this._unregistered = true;
					this._cancelEvent.Set();
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal RegisteredWaitHandle()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001D56 RID: 7510
		private WaitHandle _waitObject;

		// Token: 0x04001D57 RID: 7511
		private WaitOrTimerCallback _callback;

		// Token: 0x04001D58 RID: 7512
		private object _state;

		// Token: 0x04001D59 RID: 7513
		private WaitHandle _finalEvent;

		// Token: 0x04001D5A RID: 7514
		private ManualResetEvent _cancelEvent;

		// Token: 0x04001D5B RID: 7515
		private TimeSpan _timeout;

		// Token: 0x04001D5C RID: 7516
		private int _callsInProcess;

		// Token: 0x04001D5D RID: 7517
		private bool _executeOnlyOnce;

		// Token: 0x04001D5E RID: 7518
		private bool _unregistered;
	}
}
