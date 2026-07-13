using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO
{
	// Token: 0x020003A4 RID: 932
	[ComVisible(true)]
	[Serializable]
	public abstract class Stream : MarshalByRefObject, IDisposable
	{
		// Token: 0x06002B44 RID: 11076 RVA: 0x0009AA0F File Offset: 0x00098C0F
		internal SemaphoreSlim EnsureAsyncActiveSemaphoreInitialized()
		{
			return LazyInitializer.EnsureInitialized<SemaphoreSlim>(ref this._asyncActiveSemaphore, () => new SemaphoreSlim(1, 1));
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06002B45 RID: 11077
		public abstract bool CanRead { get; }

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06002B46 RID: 11078
		public abstract bool CanSeek { get; }

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06002B47 RID: 11079 RVA: 0x00015ED5 File Offset: 0x000140D5
		[ComVisible(false)]
		public virtual bool CanTimeout
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06002B48 RID: 11080
		public abstract bool CanWrite { get; }

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06002B49 RID: 11081
		public abstract long Length { get; }

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06002B4A RID: 11082
		// (set) Token: 0x06002B4B RID: 11083
		public abstract long Position { get; set; }

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06002B4C RID: 11084 RVA: 0x0009AA3B File Offset: 0x00098C3B
		// (set) Token: 0x06002B4D RID: 11085 RVA: 0x0009AA3B File Offset: 0x00098C3B
		[ComVisible(false)]
		public virtual int ReadTimeout
		{
			get
			{
				throw new InvalidOperationException(Environment.GetResourceString("Timeouts are not supported on this stream."));
			}
			set
			{
				throw new InvalidOperationException(Environment.GetResourceString("Timeouts are not supported on this stream."));
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06002B4E RID: 11086 RVA: 0x0009AA3B File Offset: 0x00098C3B
		// (set) Token: 0x06002B4F RID: 11087 RVA: 0x0009AA3B File Offset: 0x00098C3B
		[ComVisible(false)]
		public virtual int WriteTimeout
		{
			get
			{
				throw new InvalidOperationException(Environment.GetResourceString("Timeouts are not supported on this stream."));
			}
			set
			{
				throw new InvalidOperationException(Environment.GetResourceString("Timeouts are not supported on this stream."));
			}
		}

		// Token: 0x06002B50 RID: 11088 RVA: 0x0009AA4C File Offset: 0x00098C4C
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task CopyToAsync(Stream destination)
		{
			return this.CopyToAsync(destination, 81920);
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x0009AA5A File Offset: 0x00098C5A
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task CopyToAsync(Stream destination, int bufferSize)
		{
			return this.CopyToAsync(destination, bufferSize, CancellationToken.None);
		}

		// Token: 0x06002B52 RID: 11090 RVA: 0x0009AA6C File Offset: 0x00098C6C
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
			}
			if (bufferSize <= 0)
			{
				throw new ArgumentOutOfRangeException("bufferSize", Environment.GetResourceString("Positive number required."));
			}
			if (!this.CanRead && !this.CanWrite)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("Cannot access a closed Stream."));
			}
			if (!destination.CanRead && !destination.CanWrite)
			{
				throw new ObjectDisposedException("destination", Environment.GetResourceString("Cannot access a closed Stream."));
			}
			if (!this.CanRead)
			{
				throw new NotSupportedException(Environment.GetResourceString("Stream does not support reading."));
			}
			if (!destination.CanWrite)
			{
				throw new NotSupportedException(Environment.GetResourceString("Stream does not support writing."));
			}
			return this.CopyToAsyncInternal(destination, bufferSize, cancellationToken);
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x0009AB20 File Offset: 0x00098D20
		private async Task CopyToAsyncInternal(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			byte[] buffer = new byte[bufferSize];
			int bytesRead;
			while ((bytesRead = await this.ReadAsync(buffer, 0, buffer.Length, cancellationToken).ConfigureAwait(false)) != 0)
			{
				await destination.WriteAsync(buffer, 0, bytesRead, cancellationToken).ConfigureAwait(false);
			}
		}

		// Token: 0x06002B54 RID: 11092 RVA: 0x0009AB80 File Offset: 0x00098D80
		public void CopyTo(Stream destination)
		{
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
			}
			if (!this.CanRead && !this.CanWrite)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("Cannot access a closed Stream."));
			}
			if (!destination.CanRead && !destination.CanWrite)
			{
				throw new ObjectDisposedException("destination", Environment.GetResourceString("Cannot access a closed Stream."));
			}
			if (!this.CanRead)
			{
				throw new NotSupportedException(Environment.GetResourceString("Stream does not support reading."));
			}
			if (!destination.CanWrite)
			{
				throw new NotSupportedException(Environment.GetResourceString("Stream does not support writing."));
			}
			this.InternalCopyTo(destination, 81920);
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x0009AC20 File Offset: 0x00098E20
		public virtual void CopyTo(Stream destination, int bufferSize)
		{
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
			}
			if (bufferSize <= 0)
			{
				throw new ArgumentOutOfRangeException("bufferSize", Environment.GetResourceString("Positive number required."));
			}
			if (!this.CanRead && !this.CanWrite)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("Cannot access a closed Stream."));
			}
			if (!destination.CanRead && !destination.CanWrite)
			{
				throw new ObjectDisposedException("destination", Environment.GetResourceString("Cannot access a closed Stream."));
			}
			if (!this.CanRead)
			{
				throw new NotSupportedException(Environment.GetResourceString("Stream does not support reading."));
			}
			if (!destination.CanWrite)
			{
				throw new NotSupportedException(Environment.GetResourceString("Stream does not support writing."));
			}
			this.InternalCopyTo(destination, bufferSize);
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x0009ACD4 File Offset: 0x00098ED4
		private void InternalCopyTo(Stream destination, int bufferSize)
		{
			byte[] array = new byte[bufferSize];
			int num;
			while ((num = this.Read(array, 0, array.Length)) != 0)
			{
				destination.Write(array, 0, num);
			}
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x0009AD02 File Offset: 0x00098F02
		public virtual void Close()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x0009AD11 File Offset: 0x00098F11
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x00002194 File Offset: 0x00000394
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06002B5A RID: 11098
		public abstract void Flush();

		// Token: 0x06002B5B RID: 11099 RVA: 0x0009AD19 File Offset: 0x00098F19
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task FlushAsync()
		{
			return this.FlushAsync(CancellationToken.None);
		}

		// Token: 0x06002B5C RID: 11100 RVA: 0x0009AD26 File Offset: 0x00098F26
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task FlushAsync(CancellationToken cancellationToken)
		{
			return Task.Factory.StartNew(delegate(object state)
			{
				((Stream)state).Flush();
			}, this, cancellationToken, TaskCreationOptions.DenyChildAttach, TaskScheduler.Default);
		}

		// Token: 0x06002B5D RID: 11101 RVA: 0x0009AD59 File Offset: 0x00098F59
		[Obsolete("CreateWaitHandle will be removed eventually.  Please use \"new ManualResetEvent(false)\" instead.")]
		protected virtual WaitHandle CreateWaitHandle()
		{
			return new ManualResetEvent(false);
		}

		// Token: 0x06002B5E RID: 11102 RVA: 0x0009AD61 File Offset: 0x00098F61
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.BeginReadInternal(buffer, offset, count, callback, state, false);
		}

		// Token: 0x06002B5F RID: 11103 RVA: 0x0009AD74 File Offset: 0x00098F74
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		internal IAsyncResult BeginReadInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously)
		{
			if (!this.CanRead)
			{
				__Error.ReadNotSupported();
			}
			if (CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
			{
				return this.BlockingBeginRead(buffer, offset, count, callback, state);
			}
			SemaphoreSlim semaphoreSlim = this.EnsureAsyncActiveSemaphoreInitialized();
			Task task = null;
			if (serializeAsynchronously)
			{
				task = semaphoreSlim.WaitAsync();
			}
			else
			{
				semaphoreSlim.Wait();
			}
			Stream.ReadWriteTask readWriteTask = new Stream.ReadWriteTask(true, delegate
			{
				Stream.ReadWriteTask readWriteTask2 = Task.InternalCurrent as Stream.ReadWriteTask;
				int num = readWriteTask2._stream.Read(readWriteTask2._buffer, readWriteTask2._offset, readWriteTask2._count);
				readWriteTask2.ClearBeginState();
				return num;
			}, state, this, buffer, offset, count, callback);
			if (task != null)
			{
				this.RunReadWriteTaskWhenReady(task, readWriteTask);
			}
			else
			{
				this.RunReadWriteTask(readWriteTask);
			}
			return readWriteTask;
		}

		// Token: 0x06002B60 RID: 11104 RVA: 0x0009AE04 File Offset: 0x00099004
		public virtual int EndRead(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			if (CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
			{
				return Stream.BlockingEndRead(asyncResult);
			}
			Stream.ReadWriteTask activeReadWriteTask = this._activeReadWriteTask;
			if (activeReadWriteTask == null)
			{
				throw new ArgumentException(Environment.GetResourceString("Either the IAsyncResult object did not come from the corresponding async method on this type, or EndRead was called multiple times with the same IAsyncResult."));
			}
			if (activeReadWriteTask != asyncResult)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Either the IAsyncResult object did not come from the corresponding async method on this type, or EndRead was called multiple times with the same IAsyncResult."));
			}
			if (!activeReadWriteTask._isRead)
			{
				throw new ArgumentException(Environment.GetResourceString("Either the IAsyncResult object did not come from the corresponding async method on this type, or EndRead was called multiple times with the same IAsyncResult."));
			}
			int result;
			try
			{
				result = activeReadWriteTask.GetAwaiter().GetResult();
			}
			finally
			{
				this._activeReadWriteTask = null;
				this._asyncActiveSemaphore.Release();
			}
			return result;
		}

		// Token: 0x06002B61 RID: 11105 RVA: 0x0009AEAC File Offset: 0x000990AC
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task<int> ReadAsync(byte[] buffer, int offset, int count)
		{
			return this.ReadAsync(buffer, offset, count, CancellationToken.None);
		}

		// Token: 0x06002B62 RID: 11106 RVA: 0x0009AEBC File Offset: 0x000990BC
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				return this.BeginEndReadAsync(buffer, offset, count);
			}
			return Task.FromCancellation<int>(cancellationToken);
		}

		// Token: 0x06002B63 RID: 11107 RVA: 0x0009AED8 File Offset: 0x000990D8
		private Task<int> BeginEndReadAsync(byte[] buffer, int offset, int count)
		{
			return TaskFactory<int>.FromAsyncTrim<Stream, Stream.ReadWriteParameters>(this, new Stream.ReadWriteParameters
			{
				Buffer = buffer,
				Offset = offset,
				Count = count
			}, (Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, object state) => stream.BeginRead(args.Buffer, args.Offset, args.Count, callback, state), (Stream stream, IAsyncResult asyncResult) => stream.EndRead(asyncResult));
		}

		// Token: 0x06002B64 RID: 11108 RVA: 0x0009AF4A File Offset: 0x0009914A
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.BeginWriteInternal(buffer, offset, count, callback, state, false);
		}

		// Token: 0x06002B65 RID: 11109 RVA: 0x0009AF5C File Offset: 0x0009915C
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		internal IAsyncResult BeginWriteInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously)
		{
			if (!this.CanWrite)
			{
				__Error.WriteNotSupported();
			}
			if (CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
			{
				return this.BlockingBeginWrite(buffer, offset, count, callback, state);
			}
			SemaphoreSlim semaphoreSlim = this.EnsureAsyncActiveSemaphoreInitialized();
			Task task = null;
			if (serializeAsynchronously)
			{
				task = semaphoreSlim.WaitAsync();
			}
			else
			{
				semaphoreSlim.Wait();
			}
			Stream.ReadWriteTask readWriteTask = new Stream.ReadWriteTask(false, delegate
			{
				Stream.ReadWriteTask readWriteTask2 = Task.InternalCurrent as Stream.ReadWriteTask;
				readWriteTask2._stream.Write(readWriteTask2._buffer, readWriteTask2._offset, readWriteTask2._count);
				readWriteTask2.ClearBeginState();
				return 0;
			}, state, this, buffer, offset, count, callback);
			if (task != null)
			{
				this.RunReadWriteTaskWhenReady(task, readWriteTask);
			}
			else
			{
				this.RunReadWriteTask(readWriteTask);
			}
			return readWriteTask;
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x0009AFEC File Offset: 0x000991EC
		private void RunReadWriteTaskWhenReady(Task asyncWaiter, Stream.ReadWriteTask readWriteTask)
		{
			if (asyncWaiter.IsCompleted)
			{
				this.RunReadWriteTask(readWriteTask);
				return;
			}
			asyncWaiter.ContinueWith(delegate(Task t, object state)
			{
				Tuple<Stream, Stream.ReadWriteTask> tuple = (Tuple<Stream, Stream.ReadWriteTask>)state;
				tuple.Item1.RunReadWriteTask(tuple.Item2);
			}, Tuple.Create<Stream, Stream.ReadWriteTask>(this, readWriteTask), default(CancellationToken), TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x0009B049 File Offset: 0x00099249
		private void RunReadWriteTask(Stream.ReadWriteTask readWriteTask)
		{
			this._activeReadWriteTask = readWriteTask;
			readWriteTask.m_taskScheduler = TaskScheduler.Default;
			readWriteTask.ScheduleAndStart(false);
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x0009B064 File Offset: 0x00099264
		public virtual void EndWrite(IAsyncResult asyncResult)
		{
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			if (CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
			{
				Stream.BlockingEndWrite(asyncResult);
				return;
			}
			Stream.ReadWriteTask activeReadWriteTask = this._activeReadWriteTask;
			if (activeReadWriteTask == null)
			{
				throw new ArgumentException(Environment.GetResourceString("Either the IAsyncResult object did not come from the corresponding async method on this type, or EndWrite was called multiple times with the same IAsyncResult."));
			}
			if (activeReadWriteTask != asyncResult)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Either the IAsyncResult object did not come from the corresponding async method on this type, or EndWrite was called multiple times with the same IAsyncResult."));
			}
			if (activeReadWriteTask._isRead)
			{
				throw new ArgumentException(Environment.GetResourceString("Either the IAsyncResult object did not come from the corresponding async method on this type, or EndWrite was called multiple times with the same IAsyncResult."));
			}
			try
			{
				activeReadWriteTask.GetAwaiter().GetResult();
			}
			finally
			{
				this._activeReadWriteTask = null;
				this._asyncActiveSemaphore.Release();
			}
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x0009B10C File Offset: 0x0009930C
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public Task WriteAsync(byte[] buffer, int offset, int count)
		{
			return this.WriteAsync(buffer, offset, count, CancellationToken.None);
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x0009B11C File Offset: 0x0009931C
		[ComVisible(false)]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				return this.BeginEndWriteAsync(buffer, offset, count);
			}
			return Task.FromCancellation(cancellationToken);
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x0009B138 File Offset: 0x00099338
		private Task BeginEndWriteAsync(byte[] buffer, int offset, int count)
		{
			return TaskFactory<VoidTaskResult>.FromAsyncTrim<Stream, Stream.ReadWriteParameters>(this, new Stream.ReadWriteParameters
			{
				Buffer = buffer,
				Offset = offset,
				Count = count
			}, (Stream stream, Stream.ReadWriteParameters args, AsyncCallback callback, object state) => stream.BeginWrite(args.Buffer, args.Offset, args.Count, callback, state), delegate(Stream stream, IAsyncResult asyncResult)
			{
				stream.EndWrite(asyncResult);
				return default(VoidTaskResult);
			});
		}

		// Token: 0x06002B6C RID: 11116
		public abstract long Seek(long offset, SeekOrigin origin);

		// Token: 0x06002B6D RID: 11117
		public abstract void SetLength(long value);

		// Token: 0x06002B6E RID: 11118
		public abstract int Read([In] [Out] byte[] buffer, int offset, int count);

		// Token: 0x06002B6F RID: 11119 RVA: 0x0009B1AC File Offset: 0x000993AC
		public virtual int ReadByte()
		{
			byte[] array = new byte[1];
			if (this.Read(array, 0, 1) == 0)
			{
				return -1;
			}
			return (int)array[0];
		}

		// Token: 0x06002B70 RID: 11120
		public abstract void Write(byte[] buffer, int offset, int count);

		// Token: 0x06002B71 RID: 11121 RVA: 0x0009B1D0 File Offset: 0x000993D0
		public virtual void WriteByte(byte value)
		{
			this.Write(new byte[] { value }, 0, 1);
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x0009B1F1 File Offset: 0x000993F1
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public static Stream Synchronized(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (stream is Stream.SyncStream)
			{
				return stream;
			}
			return new Stream.SyncStream(stream);
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x00002194 File Offset: 0x00000394
		[Obsolete("Do not call or override this method.")]
		protected virtual void ObjectInvariant()
		{
		}

		// Token: 0x06002B74 RID: 11124 RVA: 0x0009B214 File Offset: 0x00099414
		internal IAsyncResult BlockingBeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			Stream.SynchronousAsyncResult synchronousAsyncResult;
			try
			{
				synchronousAsyncResult = new Stream.SynchronousAsyncResult(this.Read(buffer, offset, count), state);
			}
			catch (IOException ex)
			{
				synchronousAsyncResult = new Stream.SynchronousAsyncResult(ex, state, false);
			}
			if (callback != null)
			{
				callback(synchronousAsyncResult);
			}
			return synchronousAsyncResult;
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x0009B25C File Offset: 0x0009945C
		internal static int BlockingEndRead(IAsyncResult asyncResult)
		{
			return Stream.SynchronousAsyncResult.EndRead(asyncResult);
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x0009B264 File Offset: 0x00099464
		internal IAsyncResult BlockingBeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			Stream.SynchronousAsyncResult synchronousAsyncResult;
			try
			{
				this.Write(buffer, offset, count);
				synchronousAsyncResult = new Stream.SynchronousAsyncResult(state);
			}
			catch (IOException ex)
			{
				synchronousAsyncResult = new Stream.SynchronousAsyncResult(ex, state, true);
			}
			if (callback != null)
			{
				callback(synchronousAsyncResult);
			}
			return synchronousAsyncResult;
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x0009B2AC File Offset: 0x000994AC
		internal static void BlockingEndWrite(IAsyncResult asyncResult)
		{
			Stream.SynchronousAsyncResult.EndWrite(asyncResult);
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual int Read(Span<byte> destination)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual void Write(ReadOnlySpan<byte> source)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual ValueTask<int> ReadAsync(Memory<byte> destination, CancellationToken cancellationToken = default(CancellationToken))
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual Task WriteAsync(ReadOnlyMemory<byte> source, CancellationToken cancellationToken = default(CancellationToken))
		{
			throw new NotImplementedException();
		}

		// Token: 0x040016B6 RID: 5814
		public static readonly Stream Null = new Stream.NullStream();

		// Token: 0x040016B7 RID: 5815
		private const int _DefaultCopyBufferSize = 81920;

		// Token: 0x040016B8 RID: 5816
		[NonSerialized]
		private Stream.ReadWriteTask _activeReadWriteTask;

		// Token: 0x040016B9 RID: 5817
		[NonSerialized]
		private SemaphoreSlim _asyncActiveSemaphore;

		// Token: 0x020003A5 RID: 933
		private struct ReadWriteParameters
		{
			// Token: 0x040016BA RID: 5818
			internal byte[] Buffer;

			// Token: 0x040016BB RID: 5819
			internal int Offset;

			// Token: 0x040016BC RID: 5820
			internal int Count;
		}

		// Token: 0x020003A6 RID: 934
		private sealed class ReadWriteTask : Task<int>, ITaskCompletionAction
		{
			// Token: 0x06002B7E RID: 11134 RVA: 0x0009B2C0 File Offset: 0x000994C0
			internal void ClearBeginState()
			{
				this._stream = null;
				this._buffer = null;
			}

			// Token: 0x06002B7F RID: 11135 RVA: 0x0009B2D0 File Offset: 0x000994D0
			[SecuritySafeCritical]
			[MethodImpl(MethodImplOptions.NoInlining)]
			public ReadWriteTask(bool isRead, Func<object, int> function, object state, Stream stream, byte[] buffer, int offset, int count, AsyncCallback callback)
				: base(function, state, CancellationToken.None, TaskCreationOptions.DenyChildAttach)
			{
				StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
				this._isRead = isRead;
				this._stream = stream;
				this._buffer = buffer;
				this._offset = offset;
				this._count = count;
				if (callback != null)
				{
					this._callback = callback;
					this._context = ExecutionContext.Capture(ref stackCrawlMark, ExecutionContext.CaptureOptions.IgnoreSyncCtx | ExecutionContext.CaptureOptions.OptimizeDefaultCase);
					base.AddCompletionAction(this);
				}
			}

			// Token: 0x06002B80 RID: 11136 RVA: 0x0009B338 File Offset: 0x00099538
			[SecurityCritical]
			private static void InvokeAsyncCallback(object completedTask)
			{
				Stream.ReadWriteTask readWriteTask = (Stream.ReadWriteTask)completedTask;
				AsyncCallback callback = readWriteTask._callback;
				readWriteTask._callback = null;
				callback(readWriteTask);
			}

			// Token: 0x06002B81 RID: 11137 RVA: 0x0009B360 File Offset: 0x00099560
			[SecuritySafeCritical]
			void ITaskCompletionAction.Invoke(Task completingTask)
			{
				ExecutionContext context = this._context;
				if (context == null)
				{
					AsyncCallback callback = this._callback;
					this._callback = null;
					callback(completingTask);
					return;
				}
				this._context = null;
				ContextCallback contextCallback = Stream.ReadWriteTask.s_invokeAsyncCallback;
				if (contextCallback == null)
				{
					contextCallback = (Stream.ReadWriteTask.s_invokeAsyncCallback = new ContextCallback(Stream.ReadWriteTask.InvokeAsyncCallback));
				}
				using (context)
				{
					ExecutionContext.Run(context, contextCallback, this, true);
				}
			}

			// Token: 0x040016BD RID: 5821
			internal readonly bool _isRead;

			// Token: 0x040016BE RID: 5822
			internal Stream _stream;

			// Token: 0x040016BF RID: 5823
			internal byte[] _buffer;

			// Token: 0x040016C0 RID: 5824
			internal int _offset;

			// Token: 0x040016C1 RID: 5825
			internal int _count;

			// Token: 0x040016C2 RID: 5826
			private AsyncCallback _callback;

			// Token: 0x040016C3 RID: 5827
			private ExecutionContext _context;

			// Token: 0x040016C4 RID: 5828
			[SecurityCritical]
			private static ContextCallback s_invokeAsyncCallback;
		}

		// Token: 0x020003A7 RID: 935
		[Serializable]
		private sealed class NullStream : Stream
		{
			// Token: 0x06002B82 RID: 11138 RVA: 0x00095793 File Offset: 0x00093993
			internal NullStream()
			{
			}

			// Token: 0x170006E4 RID: 1764
			// (get) Token: 0x06002B83 RID: 11139 RVA: 0x00003B29 File Offset: 0x00001D29
			public override bool CanRead
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170006E5 RID: 1765
			// (get) Token: 0x06002B84 RID: 11140 RVA: 0x00003B29 File Offset: 0x00001D29
			public override bool CanWrite
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170006E6 RID: 1766
			// (get) Token: 0x06002B85 RID: 11141 RVA: 0x00003B29 File Offset: 0x00001D29
			public override bool CanSeek
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170006E7 RID: 1767
			// (get) Token: 0x06002B86 RID: 11142 RVA: 0x0005BE76 File Offset: 0x0005A076
			public override long Length
			{
				get
				{
					return 0L;
				}
			}

			// Token: 0x170006E8 RID: 1768
			// (get) Token: 0x06002B87 RID: 11143 RVA: 0x0005BE76 File Offset: 0x0005A076
			// (set) Token: 0x06002B88 RID: 11144 RVA: 0x00002194 File Offset: 0x00000394
			public override long Position
			{
				get
				{
					return 0L;
				}
				set
				{
				}
			}

			// Token: 0x06002B89 RID: 11145 RVA: 0x00002194 File Offset: 0x00000394
			protected override void Dispose(bool disposing)
			{
			}

			// Token: 0x06002B8A RID: 11146 RVA: 0x00002194 File Offset: 0x00000394
			public override void Flush()
			{
			}

			// Token: 0x06002B8B RID: 11147 RVA: 0x0009B3D8 File Offset: 0x000995D8
			[ComVisible(false)]
			public override Task FlushAsync(CancellationToken cancellationToken)
			{
				if (!cancellationToken.IsCancellationRequested)
				{
					return Task.CompletedTask;
				}
				return Task.FromCancellation(cancellationToken);
			}

			// Token: 0x06002B8C RID: 11148 RVA: 0x0009B3EF File Offset: 0x000995EF
			[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				if (!this.CanRead)
				{
					__Error.ReadNotSupported();
				}
				return base.BlockingBeginRead(buffer, offset, count, callback, state);
			}

			// Token: 0x06002B8D RID: 11149 RVA: 0x0009B40B File Offset: 0x0009960B
			public override int EndRead(IAsyncResult asyncResult)
			{
				if (asyncResult == null)
				{
					throw new ArgumentNullException("asyncResult");
				}
				return Stream.BlockingEndRead(asyncResult);
			}

			// Token: 0x06002B8E RID: 11150 RVA: 0x0009B421 File Offset: 0x00099621
			[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				if (!this.CanWrite)
				{
					__Error.WriteNotSupported();
				}
				return base.BlockingBeginWrite(buffer, offset, count, callback, state);
			}

			// Token: 0x06002B8F RID: 11151 RVA: 0x0009B43D File Offset: 0x0009963D
			public override void EndWrite(IAsyncResult asyncResult)
			{
				if (asyncResult == null)
				{
					throw new ArgumentNullException("asyncResult");
				}
				Stream.BlockingEndWrite(asyncResult);
			}

			// Token: 0x06002B90 RID: 11152 RVA: 0x00015ED5 File Offset: 0x000140D5
			public override int Read([In] [Out] byte[] buffer, int offset, int count)
			{
				return 0;
			}

			// Token: 0x06002B91 RID: 11153 RVA: 0x0009B454 File Offset: 0x00099654
			[ComVisible(false)]
			public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
			{
				Task<int> task = Stream.NullStream.s_nullReadTask;
				if (task == null)
				{
					task = (Stream.NullStream.s_nullReadTask = new Task<int>(false, 0, (TaskCreationOptions)16384, CancellationToken.None));
				}
				return task;
			}

			// Token: 0x06002B92 RID: 11154 RVA: 0x0009B483 File Offset: 0x00099683
			public override int ReadByte()
			{
				return -1;
			}

			// Token: 0x06002B93 RID: 11155 RVA: 0x00002194 File Offset: 0x00000394
			public override void Write(byte[] buffer, int offset, int count)
			{
			}

			// Token: 0x06002B94 RID: 11156 RVA: 0x0009B486 File Offset: 0x00099686
			[ComVisible(false)]
			public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
			{
				if (!cancellationToken.IsCancellationRequested)
				{
					return Task.CompletedTask;
				}
				return Task.FromCancellation(cancellationToken);
			}

			// Token: 0x06002B95 RID: 11157 RVA: 0x00002194 File Offset: 0x00000394
			public override void WriteByte(byte value)
			{
			}

			// Token: 0x06002B96 RID: 11158 RVA: 0x0005BE76 File Offset: 0x0005A076
			public override long Seek(long offset, SeekOrigin origin)
			{
				return 0L;
			}

			// Token: 0x06002B97 RID: 11159 RVA: 0x00002194 File Offset: 0x00000394
			public override void SetLength(long length)
			{
			}

			// Token: 0x040016C5 RID: 5829
			private static Task<int> s_nullReadTask;
		}

		// Token: 0x020003A8 RID: 936
		internal sealed class SynchronousAsyncResult : IAsyncResult
		{
			// Token: 0x06002B98 RID: 11160 RVA: 0x0009B49E File Offset: 0x0009969E
			internal SynchronousAsyncResult(int bytesRead, object asyncStateObject)
			{
				this._bytesRead = bytesRead;
				this._stateObject = asyncStateObject;
			}

			// Token: 0x06002B99 RID: 11161 RVA: 0x0009B4B4 File Offset: 0x000996B4
			internal SynchronousAsyncResult(object asyncStateObject)
			{
				this._stateObject = asyncStateObject;
				this._isWrite = true;
			}

			// Token: 0x06002B9A RID: 11162 RVA: 0x0009B4CA File Offset: 0x000996CA
			internal SynchronousAsyncResult(Exception ex, object asyncStateObject, bool isWrite)
			{
				this._exceptionInfo = ExceptionDispatchInfo.Capture(ex);
				this._stateObject = asyncStateObject;
				this._isWrite = isWrite;
			}

			// Token: 0x170006E9 RID: 1769
			// (get) Token: 0x06002B9B RID: 11163 RVA: 0x00003B29 File Offset: 0x00001D29
			public bool IsCompleted
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170006EA RID: 1770
			// (get) Token: 0x06002B9C RID: 11164 RVA: 0x0009B4EC File Offset: 0x000996EC
			public WaitHandle AsyncWaitHandle
			{
				get
				{
					return LazyInitializer.EnsureInitialized<ManualResetEvent>(ref this._waitHandle, () => new ManualResetEvent(true));
				}
			}

			// Token: 0x170006EB RID: 1771
			// (get) Token: 0x06002B9D RID: 11165 RVA: 0x0009B518 File Offset: 0x00099718
			public object AsyncState
			{
				get
				{
					return this._stateObject;
				}
			}

			// Token: 0x170006EC RID: 1772
			// (get) Token: 0x06002B9E RID: 11166 RVA: 0x00003B29 File Offset: 0x00001D29
			public bool CompletedSynchronously
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06002B9F RID: 11167 RVA: 0x0009B520 File Offset: 0x00099720
			internal void ThrowIfError()
			{
				if (this._exceptionInfo != null)
				{
					this._exceptionInfo.Throw();
				}
			}

			// Token: 0x06002BA0 RID: 11168 RVA: 0x0009B538 File Offset: 0x00099738
			internal static int EndRead(IAsyncResult asyncResult)
			{
				Stream.SynchronousAsyncResult synchronousAsyncResult = asyncResult as Stream.SynchronousAsyncResult;
				if (synchronousAsyncResult == null || synchronousAsyncResult._isWrite)
				{
					__Error.WrongAsyncResult();
				}
				if (synchronousAsyncResult._endXxxCalled)
				{
					__Error.EndReadCalledTwice();
				}
				synchronousAsyncResult._endXxxCalled = true;
				synchronousAsyncResult.ThrowIfError();
				return synchronousAsyncResult._bytesRead;
			}

			// Token: 0x06002BA1 RID: 11169 RVA: 0x0009B57C File Offset: 0x0009977C
			internal static void EndWrite(IAsyncResult asyncResult)
			{
				Stream.SynchronousAsyncResult synchronousAsyncResult = asyncResult as Stream.SynchronousAsyncResult;
				if (synchronousAsyncResult == null || !synchronousAsyncResult._isWrite)
				{
					__Error.WrongAsyncResult();
				}
				if (synchronousAsyncResult._endXxxCalled)
				{
					__Error.EndWriteCalledTwice();
				}
				synchronousAsyncResult._endXxxCalled = true;
				synchronousAsyncResult.ThrowIfError();
			}

			// Token: 0x040016C6 RID: 5830
			private readonly object _stateObject;

			// Token: 0x040016C7 RID: 5831
			private readonly bool _isWrite;

			// Token: 0x040016C8 RID: 5832
			private ManualResetEvent _waitHandle;

			// Token: 0x040016C9 RID: 5833
			private ExceptionDispatchInfo _exceptionInfo;

			// Token: 0x040016CA RID: 5834
			private bool _endXxxCalled;

			// Token: 0x040016CB RID: 5835
			private int _bytesRead;
		}

		// Token: 0x020003AA RID: 938
		[Serializable]
		internal sealed class SyncStream : Stream, IDisposable
		{
			// Token: 0x06002BA5 RID: 11173 RVA: 0x0009B5CE File Offset: 0x000997CE
			internal SyncStream(Stream stream)
			{
				if (stream == null)
				{
					throw new ArgumentNullException("stream");
				}
				this._stream = stream;
			}

			// Token: 0x170006ED RID: 1773
			// (get) Token: 0x06002BA6 RID: 11174 RVA: 0x0009B5EB File Offset: 0x000997EB
			public override bool CanRead
			{
				get
				{
					return this._stream.CanRead;
				}
			}

			// Token: 0x170006EE RID: 1774
			// (get) Token: 0x06002BA7 RID: 11175 RVA: 0x0009B5F8 File Offset: 0x000997F8
			public override bool CanWrite
			{
				get
				{
					return this._stream.CanWrite;
				}
			}

			// Token: 0x170006EF RID: 1775
			// (get) Token: 0x06002BA8 RID: 11176 RVA: 0x0009B605 File Offset: 0x00099805
			public override bool CanSeek
			{
				get
				{
					return this._stream.CanSeek;
				}
			}

			// Token: 0x170006F0 RID: 1776
			// (get) Token: 0x06002BA9 RID: 11177 RVA: 0x0009B612 File Offset: 0x00099812
			[ComVisible(false)]
			public override bool CanTimeout
			{
				get
				{
					return this._stream.CanTimeout;
				}
			}

			// Token: 0x170006F1 RID: 1777
			// (get) Token: 0x06002BAA RID: 11178 RVA: 0x0009B620 File Offset: 0x00099820
			public override long Length
			{
				get
				{
					Stream stream = this._stream;
					long length;
					lock (stream)
					{
						length = this._stream.Length;
					}
					return length;
				}
			}

			// Token: 0x170006F2 RID: 1778
			// (get) Token: 0x06002BAB RID: 11179 RVA: 0x0009B668 File Offset: 0x00099868
			// (set) Token: 0x06002BAC RID: 11180 RVA: 0x0009B6B0 File Offset: 0x000998B0
			public override long Position
			{
				get
				{
					Stream stream = this._stream;
					long position;
					lock (stream)
					{
						position = this._stream.Position;
					}
					return position;
				}
				set
				{
					Stream stream = this._stream;
					lock (stream)
					{
						this._stream.Position = value;
					}
				}
			}

			// Token: 0x170006F3 RID: 1779
			// (get) Token: 0x06002BAD RID: 11181 RVA: 0x0009B6F8 File Offset: 0x000998F8
			// (set) Token: 0x06002BAE RID: 11182 RVA: 0x0009B705 File Offset: 0x00099905
			[ComVisible(false)]
			public override int ReadTimeout
			{
				get
				{
					return this._stream.ReadTimeout;
				}
				set
				{
					this._stream.ReadTimeout = value;
				}
			}

			// Token: 0x170006F4 RID: 1780
			// (get) Token: 0x06002BAF RID: 11183 RVA: 0x0009B713 File Offset: 0x00099913
			// (set) Token: 0x06002BB0 RID: 11184 RVA: 0x0009B720 File Offset: 0x00099920
			[ComVisible(false)]
			public override int WriteTimeout
			{
				get
				{
					return this._stream.WriteTimeout;
				}
				set
				{
					this._stream.WriteTimeout = value;
				}
			}

			// Token: 0x06002BB1 RID: 11185 RVA: 0x0009B730 File Offset: 0x00099930
			public override void Close()
			{
				Stream stream = this._stream;
				lock (stream)
				{
					try
					{
						this._stream.Close();
					}
					finally
					{
						base.Dispose(true);
					}
				}
			}

			// Token: 0x06002BB2 RID: 11186 RVA: 0x0009B78C File Offset: 0x0009998C
			protected override void Dispose(bool disposing)
			{
				Stream stream = this._stream;
				lock (stream)
				{
					try
					{
						if (disposing)
						{
							((IDisposable)this._stream).Dispose();
						}
					}
					finally
					{
						base.Dispose(disposing);
					}
				}
			}

			// Token: 0x06002BB3 RID: 11187 RVA: 0x0009B7E8 File Offset: 0x000999E8
			public override void Flush()
			{
				Stream stream = this._stream;
				lock (stream)
				{
					this._stream.Flush();
				}
			}

			// Token: 0x06002BB4 RID: 11188 RVA: 0x0009B830 File Offset: 0x00099A30
			public override int Read([In] [Out] byte[] bytes, int offset, int count)
			{
				Stream stream = this._stream;
				int num;
				lock (stream)
				{
					num = this._stream.Read(bytes, offset, count);
				}
				return num;
			}

			// Token: 0x06002BB5 RID: 11189 RVA: 0x0009B87C File Offset: 0x00099A7C
			public override int ReadByte()
			{
				Stream stream = this._stream;
				int num;
				lock (stream)
				{
					num = this._stream.ReadByte();
				}
				return num;
			}

			// Token: 0x06002BB6 RID: 11190 RVA: 0x0009B8C4 File Offset: 0x00099AC4
			private static bool OverridesBeginMethod(Stream stream, string methodName)
			{
				foreach (MethodInfo methodInfo in stream.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public))
				{
					if (methodInfo.DeclaringType == typeof(Stream) && methodInfo.Name == methodName)
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x06002BB7 RID: 11191 RVA: 0x0009B91C File Offset: 0x00099B1C
			[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				if (this._overridesBeginRead == null)
				{
					this._overridesBeginRead = new bool?(Stream.SyncStream.OverridesBeginMethod(this._stream, "BeginRead"));
				}
				Stream stream = this._stream;
				IAsyncResult asyncResult;
				lock (stream)
				{
					asyncResult = (this._overridesBeginRead.Value ? this._stream.BeginRead(buffer, offset, count, callback, state) : this._stream.BeginReadInternal(buffer, offset, count, callback, state, true));
				}
				return asyncResult;
			}

			// Token: 0x06002BB8 RID: 11192 RVA: 0x0009B9B4 File Offset: 0x00099BB4
			public override int EndRead(IAsyncResult asyncResult)
			{
				if (asyncResult == null)
				{
					throw new ArgumentNullException("asyncResult");
				}
				Stream stream = this._stream;
				int num;
				lock (stream)
				{
					num = this._stream.EndRead(asyncResult);
				}
				return num;
			}

			// Token: 0x06002BB9 RID: 11193 RVA: 0x0009BA0C File Offset: 0x00099C0C
			public override long Seek(long offset, SeekOrigin origin)
			{
				Stream stream = this._stream;
				long num;
				lock (stream)
				{
					num = this._stream.Seek(offset, origin);
				}
				return num;
			}

			// Token: 0x06002BBA RID: 11194 RVA: 0x0009BA58 File Offset: 0x00099C58
			public override void SetLength(long length)
			{
				Stream stream = this._stream;
				lock (stream)
				{
					this._stream.SetLength(length);
				}
			}

			// Token: 0x06002BBB RID: 11195 RVA: 0x0009BAA0 File Offset: 0x00099CA0
			public override void Write(byte[] bytes, int offset, int count)
			{
				Stream stream = this._stream;
				lock (stream)
				{
					this._stream.Write(bytes, offset, count);
				}
			}

			// Token: 0x06002BBC RID: 11196 RVA: 0x0009BAE8 File Offset: 0x00099CE8
			public override void WriteByte(byte b)
			{
				Stream stream = this._stream;
				lock (stream)
				{
					this._stream.WriteByte(b);
				}
			}

			// Token: 0x06002BBD RID: 11197 RVA: 0x0009BB30 File Offset: 0x00099D30
			[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				if (this._overridesBeginWrite == null)
				{
					this._overridesBeginWrite = new bool?(Stream.SyncStream.OverridesBeginMethod(this._stream, "BeginWrite"));
				}
				Stream stream = this._stream;
				IAsyncResult asyncResult;
				lock (stream)
				{
					asyncResult = (this._overridesBeginWrite.Value ? this._stream.BeginWrite(buffer, offset, count, callback, state) : this._stream.BeginWriteInternal(buffer, offset, count, callback, state, true));
				}
				return asyncResult;
			}

			// Token: 0x06002BBE RID: 11198 RVA: 0x0009BBC8 File Offset: 0x00099DC8
			public override void EndWrite(IAsyncResult asyncResult)
			{
				if (asyncResult == null)
				{
					throw new ArgumentNullException("asyncResult");
				}
				Stream stream = this._stream;
				lock (stream)
				{
					this._stream.EndWrite(asyncResult);
				}
			}

			// Token: 0x040016CE RID: 5838
			private Stream _stream;

			// Token: 0x040016CF RID: 5839
			[NonSerialized]
			private bool? _overridesBeginRead;

			// Token: 0x040016D0 RID: 5840
			[NonSerialized]
			private bool? _overridesBeginWrite;
		}
	}
}
