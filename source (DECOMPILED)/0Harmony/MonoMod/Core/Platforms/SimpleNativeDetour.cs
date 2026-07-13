using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004F5 RID: 1269
	internal sealed class SimpleNativeDetour : IDisposable
	{
		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001C01 RID: 7169 RVA: 0x0005A1CA File Offset: 0x000583CA
		public global::System.ReadOnlyMemory<byte> DetourBackup
		{
			get
			{
				return this.backup;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001C02 RID: 7170 RVA: 0x0005A1D7 File Offset: 0x000583D7
		public IntPtr Source
		{
			get
			{
				return this.detourInfo.From;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001C03 RID: 7171 RVA: 0x0005A1E4 File Offset: 0x000583E4
		public IntPtr Destination
		{
			get
			{
				return this.detourInfo.To;
			}
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x0005A1F1 File Offset: 0x000583F1
		internal SimpleNativeDetour([Nullable(1)] PlatformTriple triple, NativeDetourInfo detourInfo, global::System.Memory<byte> backup, [Nullable(2)] IDisposable allocHandle)
		{
			this.triple = triple;
			this.detourInfo = detourInfo;
			this.backup = backup;
			this.AllocHandle = allocHandle;
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x0005A218 File Offset: 0x00058418
		public unsafe void ChangeTarget(IntPtr newTarget)
		{
			this.CheckDisposed();
			bool flag;
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(47, 3, out flag);
			if (flag)
			{
				debugLogTraceStringHandler.AppendLiteral("Retargeting simple detour 0x");
				debugLogTraceStringHandler.AppendFormatted<IntPtr>(this.Source, "x16");
				debugLogTraceStringHandler.AppendLiteral(" => 0x");
				debugLogTraceStringHandler.AppendFormatted<IntPtr>(this.Destination, "x16");
				debugLogTraceStringHandler.AppendLiteral(" to target 0x");
				debugLogTraceStringHandler.AppendFormatted<IntPtr>(newTarget, "x16");
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
			NativeDetourInfo nativeDetourInfo = this.triple.Architecture.ComputeRetargetInfo(this.detourInfo, newTarget, this.detourInfo.Size);
			int size = nativeDetourInfo.Size;
			global::System.Span<byte> span = new global::System.Span<byte>(stackalloc byte[(UIntPtr)size], size);
			IDisposable disposable;
			bool flag2;
			bool flag3;
			this.triple.Architecture.GetRetargetBytes(this.detourInfo, nativeDetourInfo, span, out disposable, out flag2, out flag3);
			if (flag2)
			{
				byte[] array = null;
				if (nativeDetourInfo.Size > this.backup.Length)
				{
					array = new byte[nativeDetourInfo.Size];
				}
				this.triple.System.PatchData(PatchTargetKind.Executable, this.Source, span, array);
				if (array != null)
				{
					this.backup.Span.CopyTo(array);
					this.backup = array;
				}
			}
			this.detourInfo = nativeDetourInfo;
			IDisposable allocHandle = this.AllocHandle;
			IDisposable disposable2 = disposable;
			disposable = allocHandle;
			this.AllocHandle = disposable2;
			if (flag3 && disposable != null)
			{
				disposable.Dispose();
			}
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x0005A38D File Offset: 0x0005858D
		public void Undo()
		{
			this.CheckDisposed();
			this.UndoCore(true);
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x0005A39C File Offset: 0x0005859C
		private void CheckDisposed()
		{
			if (this.disposedValue)
			{
				throw new ObjectDisposedException("SimpleNativeDetour");
			}
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x0005A3B4 File Offset: 0x000585B4
		private void UndoCore(bool disposing)
		{
			bool flag;
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler debugLogTraceStringHandler = new <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.DebugLogTraceStringHandler(30, 2, out flag);
			if (flag)
			{
				debugLogTraceStringHandler.AppendLiteral("Undoing simple detour 0x");
				debugLogTraceStringHandler.AppendFormatted<IntPtr>(this.Source, "x16");
				debugLogTraceStringHandler.AppendLiteral(" => 0x");
				debugLogTraceStringHandler.AppendFormatted<IntPtr>(this.Destination, "x16");
			}
			<1e2275ac-d19d-4a28-b6b9-9eaed3966103>MMDbgLog.Trace(ref debugLogTraceStringHandler);
			this.triple.System.PatchData(PatchTargetKind.Executable, this.Source, this.DetourBackup.Span, default(global::System.Span<byte>));
			if (disposing)
			{
				this.Cleanup();
			}
			this.disposedValue = true;
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x0005A450 File Offset: 0x00058650
		private void Cleanup()
		{
			IDisposable allocHandle = this.AllocHandle;
			if (allocHandle == null)
			{
				return;
			}
			allocHandle.Dispose();
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x0005A462 File Offset: 0x00058662
		private void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				this.UndoCore(disposing);
				this.disposedValue = true;
			}
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x0005A47C File Offset: 0x0005867C
		~SimpleNativeDetour()
		{
			this.Dispose(false);
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x0005A4AC File Offset: 0x000586AC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04001165 RID: 4453
		private bool disposedValue;

		// Token: 0x04001166 RID: 4454
		[Nullable(1)]
		private readonly PlatformTriple triple;

		// Token: 0x04001167 RID: 4455
		private NativeDetourInfo detourInfo;

		// Token: 0x04001168 RID: 4456
		private global::System.Memory<byte> backup;

		// Token: 0x04001169 RID: 4457
		[Nullable(2)]
		private IDisposable AllocHandle;
	}
}
