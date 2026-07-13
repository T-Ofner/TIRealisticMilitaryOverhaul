using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace Unity.Baselib.LowLevel
{
	// Token: 0x02000016 RID: 22
	[NativeHeader("External/baselib/builds/CSharp/BindingsUnity/Baselib_Socket.gen.binding.h")]
	[NativeHeader("External/baselib/builds/CSharp/BindingsUnity/Baselib_Timer.gen.binding.h")]
	[NativeHeader("External/baselib/builds/CSharp/BindingsUnity/Baselib_ThreadLocalStorage.gen.binding.h")]
	[NativeHeader("External/baselib/builds/CSharp/BindingsUnity/Baselib_Memory.gen.binding.h")]
	[NativeHeader("External/baselib/builds/CSharp/BindingsUnity/Baselib_SourceLocation.gen.binding.h")]
	[NativeHeader("External/baselib/builds/CSharp/BindingsUnity/Baselib_ErrorCode.gen.binding.h")]
	[NativeHeader("External/baselib/builds/CSharp/BindingsUnity/Baselib_ErrorState.gen.binding.h")]
	[NativeHeader("External/baselib/builds/CSharp/BindingsUnity/Baselib_Thread.gen.binding.h")]
	[NativeHeader("External/baselib/builds/CSharp/BindingsUnity/Baselib_DynamicLibrary.gen.binding.h")]
	[NativeHeader("External/baselib/builds/CSharp/BindingsUnity/Baselib_RegisteredNetwork.gen.binding.h")]
	[NativeHeader("External/baselib/builds/CSharp/BindingsUnity/Baselib_NetworkAddress.gen.binding.h")]
	internal static class Binding
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002238 File Offset: 0x00000438
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static Binding.Baselib_DynamicLibrary_Handle Baselib_DynamicLibrary_Open(byte* pathname, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_DynamicLibrary_Handle baselib_DynamicLibrary_Handle;
			Binding.Baselib_DynamicLibrary_Open_Injected(pathname, errorState, out baselib_DynamicLibrary_Handle);
			return baselib_DynamicLibrary_Handle;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000224F File Offset: 0x0000044F
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static IntPtr Baselib_DynamicLibrary_GetFunction(Binding.Baselib_DynamicLibrary_Handle handle, byte* functionName, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_DynamicLibrary_GetFunction_Injected(ref handle, functionName, errorState);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000225A File Offset: 0x0000045A
		[FreeFunction(IsThreadSafe = true)]
		public static void Baselib_DynamicLibrary_Close(Binding.Baselib_DynamicLibrary_Handle handle)
		{
			Binding.Baselib_DynamicLibrary_Close_Injected(ref handle);
		}

		// Token: 0x0600002B RID: 43
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern uint Baselib_ErrorState_Explain(Binding.Baselib_ErrorState* errorState, byte* buffer, uint bufferLen, Binding.Baselib_ErrorState_ExplainVerbosity verbosity);

		// Token: 0x0600002C RID: 44
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern void Baselib_Memory_GetPageSizeInfo(Binding.Baselib_Memory_PageSizeInfo* outPagesSizeInfo);

		// Token: 0x0600002D RID: 45
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr Baselib_Memory_Allocate(UIntPtr size);

		// Token: 0x0600002E RID: 46
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr Baselib_Memory_Reallocate(IntPtr ptr, UIntPtr newSize);

		// Token: 0x0600002F RID: 47
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Baselib_Memory_Free(IntPtr ptr);

		// Token: 0x06000030 RID: 48
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr Baselib_Memory_AlignedAllocate(UIntPtr size, UIntPtr alignment);

		// Token: 0x06000031 RID: 49
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr Baselib_Memory_AlignedReallocate(IntPtr ptr, UIntPtr newSize, UIntPtr alignment);

		// Token: 0x06000032 RID: 50
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Baselib_Memory_AlignedFree(IntPtr ptr);

		// Token: 0x06000033 RID: 51 RVA: 0x00002264 File Offset: 0x00000464
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static Binding.Baselib_Memory_PageAllocation Baselib_Memory_AllocatePages(ulong pageSize, ulong pageCount, ulong alignmentInMultipleOfPageSize, Binding.Baselib_Memory_PageState pageState, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_Memory_PageAllocation baselib_Memory_PageAllocation;
			Binding.Baselib_Memory_AllocatePages_Injected(pageSize, pageCount, alignmentInMultipleOfPageSize, pageState, errorState, out baselib_Memory_PageAllocation);
			return baselib_Memory_PageAllocation;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000227F File Offset: 0x0000047F
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static void Baselib_Memory_ReleasePages(Binding.Baselib_Memory_PageAllocation pageAllocation, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_Memory_ReleasePages_Injected(ref pageAllocation, errorState);
		}

		// Token: 0x06000035 RID: 53
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern void Baselib_Memory_SetPageState(IntPtr addressOfFirstPage, ulong pageSize, ulong pageCount, Binding.Baselib_Memory_PageState pageState, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000036 RID: 54
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern void Baselib_NetworkAddress_Encode(Binding.Baselib_NetworkAddress* dstAddress, Binding.Baselib_NetworkAddress_Family family, byte* ip, ushort port, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000037 RID: 55
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern void Baselib_NetworkAddress_Decode(Binding.Baselib_NetworkAddress* srcAddress, Binding.Baselib_NetworkAddress_Family* family, byte* ipAddressBuffer, uint ipAddressBufferLen, ushort* port, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000038 RID: 56 RVA: 0x0000228C File Offset: 0x0000048C
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static Binding.Baselib_RegisteredNetwork_Buffer Baselib_RegisteredNetwork_Buffer_Register(Binding.Baselib_Memory_PageAllocation pageAllocation, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_RegisteredNetwork_Buffer baselib_RegisteredNetwork_Buffer;
			Binding.Baselib_RegisteredNetwork_Buffer_Register_Injected(ref pageAllocation, errorState, out baselib_RegisteredNetwork_Buffer);
			return baselib_RegisteredNetwork_Buffer;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000022A4 File Offset: 0x000004A4
		[FreeFunction(IsThreadSafe = true)]
		public static void Baselib_RegisteredNetwork_Buffer_Deregister(Binding.Baselib_RegisteredNetwork_Buffer buffer)
		{
			Binding.Baselib_RegisteredNetwork_Buffer_Deregister_Injected(ref buffer);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000022B0 File Offset: 0x000004B0
		[FreeFunction(IsThreadSafe = true)]
		public static Binding.Baselib_RegisteredNetwork_BufferSlice Baselib_RegisteredNetwork_BufferSlice_Create(Binding.Baselib_RegisteredNetwork_Buffer buffer, uint offset, uint size)
		{
			Binding.Baselib_RegisteredNetwork_BufferSlice baselib_RegisteredNetwork_BufferSlice;
			Binding.Baselib_RegisteredNetwork_BufferSlice_Create_Injected(ref buffer, offset, size, out baselib_RegisteredNetwork_BufferSlice);
			return baselib_RegisteredNetwork_BufferSlice;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000022CC File Offset: 0x000004CC
		[FreeFunction(IsThreadSafe = true)]
		public static Binding.Baselib_RegisteredNetwork_BufferSlice Baselib_RegisteredNetwork_BufferSlice_Empty()
		{
			Binding.Baselib_RegisteredNetwork_BufferSlice baselib_RegisteredNetwork_BufferSlice;
			Binding.Baselib_RegisteredNetwork_BufferSlice_Empty_Injected(out baselib_RegisteredNetwork_BufferSlice);
			return baselib_RegisteredNetwork_BufferSlice;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000022E4 File Offset: 0x000004E4
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static Binding.Baselib_RegisteredNetwork_Endpoint Baselib_RegisteredNetwork_Endpoint_Create(Binding.Baselib_NetworkAddress* srcAddress, Binding.Baselib_RegisteredNetwork_BufferSlice dstSlice, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_RegisteredNetwork_Endpoint baselib_RegisteredNetwork_Endpoint;
			Binding.Baselib_RegisteredNetwork_Endpoint_Create_Injected(srcAddress, ref dstSlice, errorState, out baselib_RegisteredNetwork_Endpoint);
			return baselib_RegisteredNetwork_Endpoint;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002300 File Offset: 0x00000500
		[FreeFunction(IsThreadSafe = true)]
		public static Binding.Baselib_RegisteredNetwork_Endpoint Baselib_RegisteredNetwork_Endpoint_Empty()
		{
			Binding.Baselib_RegisteredNetwork_Endpoint baselib_RegisteredNetwork_Endpoint;
			Binding.Baselib_RegisteredNetwork_Endpoint_Empty_Injected(out baselib_RegisteredNetwork_Endpoint);
			return baselib_RegisteredNetwork_Endpoint;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002315 File Offset: 0x00000515
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static void Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress(Binding.Baselib_RegisteredNetwork_Endpoint endpoint, Binding.Baselib_NetworkAddress* dstAddress, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress_Injected(ref endpoint, dstAddress, errorState);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002320 File Offset: 0x00000520
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static Binding.Baselib_RegisteredNetwork_Socket_UDP Baselib_RegisteredNetwork_Socket_UDP_Create(Binding.Baselib_NetworkAddress* bindAddress, Binding.Baselib_NetworkAddress_AddressReuse endpointReuse, uint sendQueueSize, uint recvQueueSize, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_RegisteredNetwork_Socket_UDP baselib_RegisteredNetwork_Socket_UDP;
			Binding.Baselib_RegisteredNetwork_Socket_UDP_Create_Injected(bindAddress, endpointReuse, sendQueueSize, recvQueueSize, errorState, out baselib_RegisteredNetwork_Socket_UDP);
			return baselib_RegisteredNetwork_Socket_UDP;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000233B File Offset: 0x0000053B
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static uint Baselib_RegisteredNetwork_Socket_UDP_ScheduleRecv(Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_RegisteredNetwork_Request* requests, uint requestsCount, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_RegisteredNetwork_Socket_UDP_ScheduleRecv_Injected(ref socket, requests, requestsCount, errorState);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002347 File Offset: 0x00000547
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static uint Baselib_RegisteredNetwork_Socket_UDP_ScheduleSend(Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_RegisteredNetwork_Request* requests, uint requestsCount, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_RegisteredNetwork_Socket_UDP_ScheduleSend_Injected(ref socket, requests, requestsCount, errorState);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002353 File Offset: 0x00000553
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static Binding.Baselib_RegisteredNetwork_ProcessStatus Baselib_RegisteredNetwork_Socket_UDP_ProcessRecv(Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_RegisteredNetwork_Socket_UDP_ProcessRecv_Injected(ref socket, errorState);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000235D File Offset: 0x0000055D
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static Binding.Baselib_RegisteredNetwork_ProcessStatus Baselib_RegisteredNetwork_Socket_UDP_ProcessSend(Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_RegisteredNetwork_Socket_UDP_ProcessSend_Injected(ref socket, errorState);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002367 File Offset: 0x00000567
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static Binding.Baselib_RegisteredNetwork_CompletionQueueStatus Baselib_RegisteredNetwork_Socket_UDP_WaitForCompletedRecv(Binding.Baselib_RegisteredNetwork_Socket_UDP socket, uint timeoutInMilliseconds, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_RegisteredNetwork_Socket_UDP_WaitForCompletedRecv_Injected(ref socket, timeoutInMilliseconds, errorState);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002372 File Offset: 0x00000572
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static Binding.Baselib_RegisteredNetwork_CompletionQueueStatus Baselib_RegisteredNetwork_Socket_UDP_WaitForCompletedSend(Binding.Baselib_RegisteredNetwork_Socket_UDP socket, uint timeoutInMilliseconds, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_RegisteredNetwork_Socket_UDP_WaitForCompletedSend_Injected(ref socket, timeoutInMilliseconds, errorState);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000237D File Offset: 0x0000057D
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static uint Baselib_RegisteredNetwork_Socket_UDP_DequeueRecv(Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_RegisteredNetwork_CompletionResult* results, uint resultsCount, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_RegisteredNetwork_Socket_UDP_DequeueRecv_Injected(ref socket, results, resultsCount, errorState);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002389 File Offset: 0x00000589
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static uint Baselib_RegisteredNetwork_Socket_UDP_DequeueSend(Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_RegisteredNetwork_CompletionResult* results, uint resultsCount, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_RegisteredNetwork_Socket_UDP_DequeueSend_Injected(ref socket, results, resultsCount, errorState);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002395 File Offset: 0x00000595
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static void Baselib_RegisteredNetwork_Socket_UDP_GetNetworkAddress(Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_NetworkAddress* dstAddress, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_RegisteredNetwork_Socket_UDP_GetNetworkAddress_Injected(ref socket, dstAddress, errorState);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000023A0 File Offset: 0x000005A0
		[FreeFunction(IsThreadSafe = true)]
		public static void Baselib_RegisteredNetwork_Socket_UDP_Close(Binding.Baselib_RegisteredNetwork_Socket_UDP socket)
		{
			Binding.Baselib_RegisteredNetwork_Socket_UDP_Close_Injected(ref socket);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000023AC File Offset: 0x000005AC
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static Binding.Baselib_Socket_Handle Baselib_Socket_Create(Binding.Baselib_NetworkAddress_Family family, Binding.Baselib_Socket_Protocol protocol, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_Socket_Handle baselib_Socket_Handle;
			Binding.Baselib_Socket_Create_Injected(family, protocol, errorState, out baselib_Socket_Handle);
			return baselib_Socket_Handle;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000023C4 File Offset: 0x000005C4
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static void Baselib_Socket_Bind(Binding.Baselib_Socket_Handle socket, Binding.Baselib_NetworkAddress* address, Binding.Baselib_NetworkAddress_AddressReuse addressReuse, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_Socket_Bind_Injected(ref socket, address, addressReuse, errorState);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000023D0 File Offset: 0x000005D0
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static void Baselib_Socket_TCP_Connect(Binding.Baselib_Socket_Handle socket, Binding.Baselib_NetworkAddress* address, Binding.Baselib_NetworkAddress_AddressReuse addressReuse, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_Socket_TCP_Connect_Injected(ref socket, address, addressReuse, errorState);
		}

		// Token: 0x0600004D RID: 77
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern void Baselib_Socket_Poll(Binding.Baselib_Socket_PollFd* sockets, uint socketsCount, uint timeoutInMilliseconds, Binding.Baselib_ErrorState* errorState);

		// Token: 0x0600004E RID: 78 RVA: 0x000023DC File Offset: 0x000005DC
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static void Baselib_Socket_GetAddress(Binding.Baselib_Socket_Handle socket, Binding.Baselib_NetworkAddress* address, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_Socket_GetAddress_Injected(ref socket, address, errorState);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000023E7 File Offset: 0x000005E7
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static void Baselib_Socket_TCP_Listen(Binding.Baselib_Socket_Handle socket, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_Socket_TCP_Listen_Injected(ref socket, errorState);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000023F4 File Offset: 0x000005F4
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static Binding.Baselib_Socket_Handle Baselib_Socket_TCP_Accept(Binding.Baselib_Socket_Handle socket, Binding.Baselib_ErrorState* errorState)
		{
			Binding.Baselib_Socket_Handle baselib_Socket_Handle;
			Binding.Baselib_Socket_TCP_Accept_Injected(ref socket, errorState, out baselib_Socket_Handle);
			return baselib_Socket_Handle;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000240C File Offset: 0x0000060C
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static uint Baselib_Socket_UDP_Send(Binding.Baselib_Socket_Handle socket, Binding.Baselib_Socket_Message* messages, uint messagesCount, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_Socket_UDP_Send_Injected(ref socket, messages, messagesCount, errorState);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002418 File Offset: 0x00000618
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static uint Baselib_Socket_TCP_Send(Binding.Baselib_Socket_Handle socket, IntPtr data, uint dataLen, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_Socket_TCP_Send_Injected(ref socket, data, dataLen, errorState);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002424 File Offset: 0x00000624
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static uint Baselib_Socket_UDP_Recv(Binding.Baselib_Socket_Handle socket, Binding.Baselib_Socket_Message* messages, uint messagesCount, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_Socket_UDP_Recv_Injected(ref socket, messages, messagesCount, errorState);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002430 File Offset: 0x00000630
		[FreeFunction(IsThreadSafe = true)]
		public unsafe static uint Baselib_Socket_TCP_Recv(Binding.Baselib_Socket_Handle socket, IntPtr data, uint dataLen, Binding.Baselib_ErrorState* errorState)
		{
			return Binding.Baselib_Socket_TCP_Recv_Injected(ref socket, data, dataLen, errorState);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000243C File Offset: 0x0000063C
		[FreeFunction(IsThreadSafe = true)]
		public static void Baselib_Socket_Close(Binding.Baselib_Socket_Handle socket)
		{
			Binding.Baselib_Socket_Close_Injected(ref socket);
		}

		// Token: 0x06000056 RID: 86
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Baselib_Thread_YieldExecution();

		// Token: 0x06000057 RID: 87
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr Baselib_Thread_GetCurrentThreadId();

		// Token: 0x06000058 RID: 88
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern UIntPtr Baselib_TLS_Alloc();

		// Token: 0x06000059 RID: 89
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Baselib_TLS_Free(UIntPtr handle);

		// Token: 0x0600005A RID: 90
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Baselib_TLS_Set(UIntPtr handle, UIntPtr value);

		// Token: 0x0600005B RID: 91
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern UIntPtr Baselib_TLS_Get(UIntPtr handle);

		// Token: 0x0600005C RID: 92 RVA: 0x00002448 File Offset: 0x00000648
		[FreeFunction(IsThreadSafe = true)]
		public static Binding.Baselib_Timer_TickToNanosecondConversionRatio Baselib_Timer_GetTicksToNanosecondsConversionRatio()
		{
			Binding.Baselib_Timer_TickToNanosecondConversionRatio baselib_Timer_TickToNanosecondConversionRatio;
			Binding.Baselib_Timer_GetTicksToNanosecondsConversionRatio_Injected(out baselib_Timer_TickToNanosecondConversionRatio);
			return baselib_Timer_TickToNanosecondConversionRatio;
		}

		// Token: 0x0600005D RID: 93
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern ulong Baselib_Timer_GetHighPrecisionTimerTicks();

		// Token: 0x0600005E RID: 94
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Baselib_Timer_WaitForAtLeast(uint timeInMilliseconds);

		// Token: 0x0600005F RID: 95
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern double Baselib_Timer_GetTimeSinceStartupInSeconds();

		// Token: 0x06000061 RID: 97
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_DynamicLibrary_Open_Injected(byte* pathname, Binding.Baselib_ErrorState* errorState, out Binding.Baselib_DynamicLibrary_Handle ret);

		// Token: 0x06000062 RID: 98
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern IntPtr Baselib_DynamicLibrary_GetFunction_Injected(ref Binding.Baselib_DynamicLibrary_Handle handle, byte* functionName, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000063 RID: 99
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Baselib_DynamicLibrary_Close_Injected(ref Binding.Baselib_DynamicLibrary_Handle handle);

		// Token: 0x06000064 RID: 100
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_Memory_AllocatePages_Injected(ulong pageSize, ulong pageCount, ulong alignmentInMultipleOfPageSize, Binding.Baselib_Memory_PageState pageState, Binding.Baselib_ErrorState* errorState, out Binding.Baselib_Memory_PageAllocation ret);

		// Token: 0x06000065 RID: 101
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_Memory_ReleasePages_Injected(ref Binding.Baselib_Memory_PageAllocation pageAllocation, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000066 RID: 102
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_RegisteredNetwork_Buffer_Register_Injected(ref Binding.Baselib_Memory_PageAllocation pageAllocation, Binding.Baselib_ErrorState* errorState, out Binding.Baselib_RegisteredNetwork_Buffer ret);

		// Token: 0x06000067 RID: 103
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Baselib_RegisteredNetwork_Buffer_Deregister_Injected(ref Binding.Baselib_RegisteredNetwork_Buffer buffer);

		// Token: 0x06000068 RID: 104
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Baselib_RegisteredNetwork_BufferSlice_Create_Injected(ref Binding.Baselib_RegisteredNetwork_Buffer buffer, uint offset, uint size, out Binding.Baselib_RegisteredNetwork_BufferSlice ret);

		// Token: 0x06000069 RID: 105
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Baselib_RegisteredNetwork_BufferSlice_Empty_Injected(out Binding.Baselib_RegisteredNetwork_BufferSlice ret);

		// Token: 0x0600006A RID: 106
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_RegisteredNetwork_Endpoint_Create_Injected(Binding.Baselib_NetworkAddress* srcAddress, ref Binding.Baselib_RegisteredNetwork_BufferSlice dstSlice, Binding.Baselib_ErrorState* errorState, out Binding.Baselib_RegisteredNetwork_Endpoint ret);

		// Token: 0x0600006B RID: 107
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Baselib_RegisteredNetwork_Endpoint_Empty_Injected(out Binding.Baselib_RegisteredNetwork_Endpoint ret);

		// Token: 0x0600006C RID: 108
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_RegisteredNetwork_Endpoint_GetNetworkAddress_Injected(ref Binding.Baselib_RegisteredNetwork_Endpoint endpoint, Binding.Baselib_NetworkAddress* dstAddress, Binding.Baselib_ErrorState* errorState);

		// Token: 0x0600006D RID: 109
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_RegisteredNetwork_Socket_UDP_Create_Injected(Binding.Baselib_NetworkAddress* bindAddress, Binding.Baselib_NetworkAddress_AddressReuse endpointReuse, uint sendQueueSize, uint recvQueueSize, Binding.Baselib_ErrorState* errorState, out Binding.Baselib_RegisteredNetwork_Socket_UDP ret);

		// Token: 0x0600006E RID: 110
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern uint Baselib_RegisteredNetwork_Socket_UDP_ScheduleRecv_Injected(ref Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_RegisteredNetwork_Request* requests, uint requestsCount, Binding.Baselib_ErrorState* errorState);

		// Token: 0x0600006F RID: 111
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern uint Baselib_RegisteredNetwork_Socket_UDP_ScheduleSend_Injected(ref Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_RegisteredNetwork_Request* requests, uint requestsCount, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000070 RID: 112
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern Binding.Baselib_RegisteredNetwork_ProcessStatus Baselib_RegisteredNetwork_Socket_UDP_ProcessRecv_Injected(ref Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000071 RID: 113
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern Binding.Baselib_RegisteredNetwork_ProcessStatus Baselib_RegisteredNetwork_Socket_UDP_ProcessSend_Injected(ref Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000072 RID: 114
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern Binding.Baselib_RegisteredNetwork_CompletionQueueStatus Baselib_RegisteredNetwork_Socket_UDP_WaitForCompletedRecv_Injected(ref Binding.Baselib_RegisteredNetwork_Socket_UDP socket, uint timeoutInMilliseconds, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000073 RID: 115
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern Binding.Baselib_RegisteredNetwork_CompletionQueueStatus Baselib_RegisteredNetwork_Socket_UDP_WaitForCompletedSend_Injected(ref Binding.Baselib_RegisteredNetwork_Socket_UDP socket, uint timeoutInMilliseconds, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000074 RID: 116
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern uint Baselib_RegisteredNetwork_Socket_UDP_DequeueRecv_Injected(ref Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_RegisteredNetwork_CompletionResult* results, uint resultsCount, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000075 RID: 117
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern uint Baselib_RegisteredNetwork_Socket_UDP_DequeueSend_Injected(ref Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_RegisteredNetwork_CompletionResult* results, uint resultsCount, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000076 RID: 118
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_RegisteredNetwork_Socket_UDP_GetNetworkAddress_Injected(ref Binding.Baselib_RegisteredNetwork_Socket_UDP socket, Binding.Baselib_NetworkAddress* dstAddress, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000077 RID: 119
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Baselib_RegisteredNetwork_Socket_UDP_Close_Injected(ref Binding.Baselib_RegisteredNetwork_Socket_UDP socket);

		// Token: 0x06000078 RID: 120
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_Socket_Create_Injected(Binding.Baselib_NetworkAddress_Family family, Binding.Baselib_Socket_Protocol protocol, Binding.Baselib_ErrorState* errorState, out Binding.Baselib_Socket_Handle ret);

		// Token: 0x06000079 RID: 121
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_Socket_Bind_Injected(ref Binding.Baselib_Socket_Handle socket, Binding.Baselib_NetworkAddress* address, Binding.Baselib_NetworkAddress_AddressReuse addressReuse, Binding.Baselib_ErrorState* errorState);

		// Token: 0x0600007A RID: 122
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_Socket_TCP_Connect_Injected(ref Binding.Baselib_Socket_Handle socket, Binding.Baselib_NetworkAddress* address, Binding.Baselib_NetworkAddress_AddressReuse addressReuse, Binding.Baselib_ErrorState* errorState);

		// Token: 0x0600007B RID: 123
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_Socket_GetAddress_Injected(ref Binding.Baselib_Socket_Handle socket, Binding.Baselib_NetworkAddress* address, Binding.Baselib_ErrorState* errorState);

		// Token: 0x0600007C RID: 124
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_Socket_TCP_Listen_Injected(ref Binding.Baselib_Socket_Handle socket, Binding.Baselib_ErrorState* errorState);

		// Token: 0x0600007D RID: 125
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern void Baselib_Socket_TCP_Accept_Injected(ref Binding.Baselib_Socket_Handle socket, Binding.Baselib_ErrorState* errorState, out Binding.Baselib_Socket_Handle ret);

		// Token: 0x0600007E RID: 126
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern uint Baselib_Socket_UDP_Send_Injected(ref Binding.Baselib_Socket_Handle socket, Binding.Baselib_Socket_Message* messages, uint messagesCount, Binding.Baselib_ErrorState* errorState);

		// Token: 0x0600007F RID: 127
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern uint Baselib_Socket_TCP_Send_Injected(ref Binding.Baselib_Socket_Handle socket, IntPtr data, uint dataLen, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000080 RID: 128
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern uint Baselib_Socket_UDP_Recv_Injected(ref Binding.Baselib_Socket_Handle socket, Binding.Baselib_Socket_Message* messages, uint messagesCount, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000081 RID: 129
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern uint Baselib_Socket_TCP_Recv_Injected(ref Binding.Baselib_Socket_Handle socket, IntPtr data, uint dataLen, Binding.Baselib_ErrorState* errorState);

		// Token: 0x06000082 RID: 130
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Baselib_Socket_Close_Injected(ref Binding.Baselib_Socket_Handle socket);

		// Token: 0x06000083 RID: 131
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Baselib_Timer_GetTicksToNanosecondsConversionRatio_Injected(out Binding.Baselib_Timer_TickToNanosecondConversionRatio ret);

		// Token: 0x04000027 RID: 39
		public static readonly UIntPtr Baselib_Memory_MaxAlignment = new UIntPtr(65536U);

		// Token: 0x04000028 RID: 40
		public static readonly UIntPtr Baselib_Memory_MinGuaranteedAlignment = new UIntPtr(8U);

		// Token: 0x04000029 RID: 41
		public const uint Baselib_NetworkAddress_IpMaxStringLength = 46U;

		// Token: 0x0400002A RID: 42
		public static readonly IntPtr Baselib_RegisteredNetwork_Buffer_Id_Invalid = IntPtr.Zero;

		// Token: 0x0400002B RID: 43
		public const uint Baselib_RegisteredNetwork_Endpoint_MaxSize = 28U;

		// Token: 0x0400002C RID: 44
		public static readonly IntPtr Baselib_Thread_InvalidId = IntPtr.Zero;

		// Token: 0x0400002D RID: 45
		public const uint Baselib_TLS_MinimumGuaranteedSlots = 100U;

		// Token: 0x0400002E RID: 46
		public const ulong Baselib_SecondsPerMinute = 60UL;

		// Token: 0x0400002F RID: 47
		public const ulong Baselib_MillisecondsPerSecond = 1000UL;

		// Token: 0x04000030 RID: 48
		public const ulong Baselib_MillisecondsPerMinute = 60000UL;

		// Token: 0x04000031 RID: 49
		public const ulong Baselib_MicrosecondsPerMillisecond = 1000UL;

		// Token: 0x04000032 RID: 50
		public const ulong Baselib_MicrosecondsPerSecond = 1000000UL;

		// Token: 0x04000033 RID: 51
		public const ulong Baselib_MicrosecondsPerMinute = 60000000UL;

		// Token: 0x04000034 RID: 52
		public const ulong Baselib_NanosecondsPerMicrosecond = 1000UL;

		// Token: 0x04000035 RID: 53
		public const ulong Baselib_NanosecondsPerMillisecond = 1000000UL;

		// Token: 0x04000036 RID: 54
		public const ulong Baselib_NanosecondsPerSecond = 1000000000UL;

		// Token: 0x04000037 RID: 55
		public const ulong Baselib_NanosecondsPerMinute = 60000000000UL;

		// Token: 0x04000038 RID: 56
		public const ulong Baselib_Timer_MaxNumberOfNanosecondsPerTick = 1000UL;

		// Token: 0x04000039 RID: 57
		public const double Baselib_Timer_MinNumberOfNanosecondsPerTick = 0.01;

		// Token: 0x0400003A RID: 58
		public static readonly Binding.Baselib_Memory_PageAllocation Baselib_Memory_PageAllocation_Invalid = default(Binding.Baselib_Memory_PageAllocation);

		// Token: 0x0400003B RID: 59
		public static readonly Binding.Baselib_RegisteredNetwork_Socket_UDP Baselib_RegisteredNetwork_Socket_UDP_Invalid = default(Binding.Baselib_RegisteredNetwork_Socket_UDP);

		// Token: 0x0400003C RID: 60
		public static readonly Binding.Baselib_Socket_Handle Baselib_Socket_Handle_Invalid = new Binding.Baselib_Socket_Handle
		{
			handle = (IntPtr)(-1)
		};

		// Token: 0x0400003D RID: 61
		public static readonly Binding.Baselib_DynamicLibrary_Handle Baselib_DynamicLibrary_Handle_Invalid = new Binding.Baselib_DynamicLibrary_Handle
		{
			handle = (IntPtr)(-1)
		};

		// Token: 0x02000017 RID: 23
		public struct Baselib_DynamicLibrary_Handle
		{
			// Token: 0x0400003E RID: 62
			public IntPtr handle;
		}

		// Token: 0x02000018 RID: 24
		public enum Baselib_ErrorCode
		{
			// Token: 0x04000040 RID: 64
			Success,
			// Token: 0x04000041 RID: 65
			OutOfMemory = 16777216,
			// Token: 0x04000042 RID: 66
			OutOfSystemResources,
			// Token: 0x04000043 RID: 67
			InvalidAddressRange,
			// Token: 0x04000044 RID: 68
			InvalidArgument,
			// Token: 0x04000045 RID: 69
			InvalidBufferSize,
			// Token: 0x04000046 RID: 70
			InvalidState,
			// Token: 0x04000047 RID: 71
			NotSupported,
			// Token: 0x04000048 RID: 72
			Timeout,
			// Token: 0x04000049 RID: 73
			UnsupportedAlignment = 33554432,
			// Token: 0x0400004A RID: 74
			InvalidPageSize,
			// Token: 0x0400004B RID: 75
			InvalidPageCount,
			// Token: 0x0400004C RID: 76
			UnsupportedPageState,
			// Token: 0x0400004D RID: 77
			ThreadCannotJoinSelf = 50331648,
			// Token: 0x0400004E RID: 78
			NetworkInitializationError = 67108864,
			// Token: 0x0400004F RID: 79
			AddressInUse,
			// Token: 0x04000050 RID: 80
			AddressUnreachable,
			// Token: 0x04000051 RID: 81
			AddressFamilyNotSupported,
			// Token: 0x04000052 RID: 82
			Disconnected,
			// Token: 0x04000053 RID: 83
			InvalidPathname = 83886080,
			// Token: 0x04000054 RID: 84
			RequestedAccessIsNotAllowed,
			// Token: 0x04000055 RID: 85
			IOError,
			// Token: 0x04000056 RID: 86
			FailedToOpenDynamicLibrary = 100663296,
			// Token: 0x04000057 RID: 87
			FunctionNotFound,
			// Token: 0x04000058 RID: 88
			UnexpectedError = -1
		}

		// Token: 0x02000019 RID: 25
		public enum Baselib_ErrorState_NativeErrorCodeType : byte
		{
			// Token: 0x0400005A RID: 90
			None,
			// Token: 0x0400005B RID: 91
			PlatformDefined
		}

		// Token: 0x0200001A RID: 26
		public enum Baselib_ErrorState_ExtraInformationType : byte
		{
			// Token: 0x0400005D RID: 93
			None,
			// Token: 0x0400005E RID: 94
			StaticString,
			// Token: 0x0400005F RID: 95
			GenerationCounter
		}

		// Token: 0x0200001B RID: 27
		public struct Baselib_ErrorState
		{
			// Token: 0x04000060 RID: 96
			public Binding.Baselib_SourceLocation sourceLocation;

			// Token: 0x04000061 RID: 97
			public ulong nativeErrorCode;

			// Token: 0x04000062 RID: 98
			public ulong extraInformation;

			// Token: 0x04000063 RID: 99
			public Binding.Baselib_ErrorCode code;

			// Token: 0x04000064 RID: 100
			public Binding.Baselib_ErrorState_NativeErrorCodeType nativeErrorCodeType;

			// Token: 0x04000065 RID: 101
			public Binding.Baselib_ErrorState_ExtraInformationType extraInformationType;
		}

		// Token: 0x0200001C RID: 28
		public enum Baselib_ErrorState_ExplainVerbosity
		{
			// Token: 0x04000067 RID: 103
			ErrorType,
			// Token: 0x04000068 RID: 104
			ErrorType_SourceLocation_Explanation
		}

		// Token: 0x0200001D RID: 29
		public struct Baselib_Memory_PageSizeInfo
		{
			// Token: 0x04000069 RID: 105
			public ulong defaultPageSize;

			// Token: 0x0400006A RID: 106
			public ulong pageSizes0;

			// Token: 0x0400006B RID: 107
			public ulong pageSizes1;

			// Token: 0x0400006C RID: 108
			public ulong pageSizes2;

			// Token: 0x0400006D RID: 109
			public ulong pageSizes3;

			// Token: 0x0400006E RID: 110
			public ulong pageSizes4;

			// Token: 0x0400006F RID: 111
			public ulong pageSizes5;

			// Token: 0x04000070 RID: 112
			public ulong pageSizesLen;
		}

		// Token: 0x0200001E RID: 30
		public struct Baselib_Memory_PageAllocation
		{
			// Token: 0x04000071 RID: 113
			public IntPtr ptr;

			// Token: 0x04000072 RID: 114
			public ulong pageSize;

			// Token: 0x04000073 RID: 115
			public ulong pageCount;
		}

		// Token: 0x0200001F RID: 31
		public enum Baselib_Memory_PageState
		{
			// Token: 0x04000075 RID: 117
			Reserved,
			// Token: 0x04000076 RID: 118
			NoAccess,
			// Token: 0x04000077 RID: 119
			ReadOnly,
			// Token: 0x04000078 RID: 120
			ReadWrite = 4,
			// Token: 0x04000079 RID: 121
			ReadOnly_Executable = 18,
			// Token: 0x0400007A RID: 122
			ReadWrite_Executable = 20
		}

		// Token: 0x02000020 RID: 32
		public enum Baselib_NetworkAddress_Family
		{
			// Token: 0x0400007C RID: 124
			Invalid,
			// Token: 0x0400007D RID: 125
			IPv4,
			// Token: 0x0400007E RID: 126
			IPv6
		}

		// Token: 0x02000021 RID: 33
		[StructLayout(LayoutKind.Explicit)]
		public struct Baselib_NetworkAddress
		{
			// Token: 0x0400007F RID: 127
			[FieldOffset(0)]
			public byte data0;

			// Token: 0x04000080 RID: 128
			[FieldOffset(1)]
			public byte data1;

			// Token: 0x04000081 RID: 129
			[FieldOffset(2)]
			public byte data2;

			// Token: 0x04000082 RID: 130
			[FieldOffset(3)]
			public byte data3;

			// Token: 0x04000083 RID: 131
			[FieldOffset(4)]
			public byte data4;

			// Token: 0x04000084 RID: 132
			[FieldOffset(5)]
			public byte data5;

			// Token: 0x04000085 RID: 133
			[FieldOffset(6)]
			public byte data6;

			// Token: 0x04000086 RID: 134
			[FieldOffset(7)]
			public byte data7;

			// Token: 0x04000087 RID: 135
			[FieldOffset(8)]
			public byte data8;

			// Token: 0x04000088 RID: 136
			[FieldOffset(9)]
			public byte data9;

			// Token: 0x04000089 RID: 137
			[FieldOffset(10)]
			public byte data10;

			// Token: 0x0400008A RID: 138
			[FieldOffset(11)]
			public byte data11;

			// Token: 0x0400008B RID: 139
			[FieldOffset(12)]
			public byte data12;

			// Token: 0x0400008C RID: 140
			[FieldOffset(13)]
			public byte data13;

			// Token: 0x0400008D RID: 141
			[FieldOffset(14)]
			public byte data14;

			// Token: 0x0400008E RID: 142
			[FieldOffset(15)]
			public byte data15;

			// Token: 0x0400008F RID: 143
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(0)]
			public byte ipv6_0;

			// Token: 0x04000090 RID: 144
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(1)]
			public byte ipv6_1;

			// Token: 0x04000091 RID: 145
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(2)]
			public byte ipv6_2;

			// Token: 0x04000092 RID: 146
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(3)]
			public byte ipv6_3;

			// Token: 0x04000093 RID: 147
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(4)]
			public byte ipv6_4;

			// Token: 0x04000094 RID: 148
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(5)]
			public byte ipv6_5;

			// Token: 0x04000095 RID: 149
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(6)]
			public byte ipv6_6;

			// Token: 0x04000096 RID: 150
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(7)]
			public byte ipv6_7;

			// Token: 0x04000097 RID: 151
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(8)]
			public byte ipv6_8;

			// Token: 0x04000098 RID: 152
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(9)]
			public byte ipv6_9;

			// Token: 0x04000099 RID: 153
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(10)]
			public byte ipv6_10;

			// Token: 0x0400009A RID: 154
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(11)]
			public byte ipv6_11;

			// Token: 0x0400009B RID: 155
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(12)]
			public byte ipv6_12;

			// Token: 0x0400009C RID: 156
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(13)]
			public byte ipv6_13;

			// Token: 0x0400009D RID: 157
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(14)]
			public byte ipv6_14;

			// Token: 0x0400009E RID: 158
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(15)]
			public byte ipv6_15;

			// Token: 0x0400009F RID: 159
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(0)]
			public byte ipv4_0;

			// Token: 0x040000A0 RID: 160
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(1)]
			public byte ipv4_1;

			// Token: 0x040000A1 RID: 161
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(2)]
			public byte ipv4_2;

			// Token: 0x040000A2 RID: 162
			[Ignore(DoesNotContributeToSize = true)]
			[FieldOffset(3)]
			public byte ipv4_3;

			// Token: 0x040000A3 RID: 163
			[FieldOffset(16)]
			public byte port0;

			// Token: 0x040000A4 RID: 164
			[FieldOffset(17)]
			public byte port1;

			// Token: 0x040000A5 RID: 165
			[FieldOffset(18)]
			public byte family;

			// Token: 0x040000A6 RID: 166
			[FieldOffset(19)]
			public byte _padding;
		}

		// Token: 0x02000022 RID: 34
		public enum Baselib_NetworkAddress_AddressReuse
		{
			// Token: 0x040000A8 RID: 168
			DoNotAllow,
			// Token: 0x040000A9 RID: 169
			Allow
		}

		// Token: 0x02000023 RID: 35
		public struct Baselib_RegisteredNetwork_Buffer
		{
			// Token: 0x040000AA RID: 170
			public IntPtr id;

			// Token: 0x040000AB RID: 171
			public Binding.Baselib_Memory_PageAllocation allocation;
		}

		// Token: 0x02000024 RID: 36
		public struct Baselib_RegisteredNetwork_BufferSlice
		{
			// Token: 0x040000AC RID: 172
			public IntPtr id;

			// Token: 0x040000AD RID: 173
			public IntPtr data;

			// Token: 0x040000AE RID: 174
			public uint size;

			// Token: 0x040000AF RID: 175
			public uint offset;
		}

		// Token: 0x02000025 RID: 37
		public struct Baselib_RegisteredNetwork_Endpoint
		{
			// Token: 0x040000B0 RID: 176
			public Binding.Baselib_RegisteredNetwork_BufferSlice slice;
		}

		// Token: 0x02000026 RID: 38
		public struct Baselib_RegisteredNetwork_Request
		{
			// Token: 0x040000B1 RID: 177
			public Binding.Baselib_RegisteredNetwork_BufferSlice payload;

			// Token: 0x040000B2 RID: 178
			public Binding.Baselib_RegisteredNetwork_Endpoint remoteEndpoint;

			// Token: 0x040000B3 RID: 179
			public IntPtr requestUserdata;
		}

		// Token: 0x02000027 RID: 39
		public enum Baselib_RegisteredNetwork_CompletionStatus
		{
			// Token: 0x040000B5 RID: 181
			Failed,
			// Token: 0x040000B6 RID: 182
			Success
		}

		// Token: 0x02000028 RID: 40
		public struct Baselib_RegisteredNetwork_CompletionResult
		{
			// Token: 0x040000B7 RID: 183
			public Binding.Baselib_RegisteredNetwork_CompletionStatus status;

			// Token: 0x040000B8 RID: 184
			public uint bytesTransferred;

			// Token: 0x040000B9 RID: 185
			public IntPtr requestUserdata;
		}

		// Token: 0x02000029 RID: 41
		public struct Baselib_RegisteredNetwork_Socket_UDP
		{
			// Token: 0x040000BA RID: 186
			public IntPtr handle;
		}

		// Token: 0x0200002A RID: 42
		public enum Baselib_RegisteredNetwork_ProcessStatus
		{
			// Token: 0x040000BC RID: 188
			NonePendingImmediately,
			// Token: 0x040000BD RID: 189
			Done = 0,
			// Token: 0x040000BE RID: 190
			Pending
		}

		// Token: 0x0200002B RID: 43
		public enum Baselib_RegisteredNetwork_CompletionQueueStatus
		{
			// Token: 0x040000C0 RID: 192
			NoResultsAvailable,
			// Token: 0x040000C1 RID: 193
			ResultsAvailable
		}

		// Token: 0x0200002C RID: 44
		public struct Baselib_Socket_Handle
		{
			// Token: 0x040000C2 RID: 194
			public IntPtr handle;
		}

		// Token: 0x0200002D RID: 45
		public enum Baselib_Socket_Protocol
		{
			// Token: 0x040000C4 RID: 196
			UDP = 1,
			// Token: 0x040000C5 RID: 197
			TCP
		}

		// Token: 0x0200002E RID: 46
		public struct Baselib_Socket_Message
		{
			// Token: 0x040000C6 RID: 198
			public unsafe Binding.Baselib_NetworkAddress* address;

			// Token: 0x040000C7 RID: 199
			public IntPtr data;

			// Token: 0x040000C8 RID: 200
			public uint dataLen;
		}

		// Token: 0x0200002F RID: 47
		public enum Baselib_Socket_PollEvents
		{
			// Token: 0x040000CA RID: 202
			Readable = 1,
			// Token: 0x040000CB RID: 203
			Writable,
			// Token: 0x040000CC RID: 204
			Connected = 4
		}

		// Token: 0x02000030 RID: 48
		public struct Baselib_Socket_PollFd
		{
			// Token: 0x040000CD RID: 205
			public Binding.Baselib_Socket_Handle handle;

			// Token: 0x040000CE RID: 206
			public Binding.Baselib_Socket_PollEvents requestedEvents;

			// Token: 0x040000CF RID: 207
			public Binding.Baselib_Socket_PollEvents resultEvents;

			// Token: 0x040000D0 RID: 208
			public unsafe Binding.Baselib_ErrorState* errorState;
		}

		// Token: 0x02000031 RID: 49
		public struct Baselib_SourceLocation
		{
			// Token: 0x040000D1 RID: 209
			public unsafe byte* file;

			// Token: 0x040000D2 RID: 210
			public unsafe byte* function;

			// Token: 0x040000D3 RID: 211
			public uint lineNumber;
		}

		// Token: 0x02000032 RID: 50
		public struct Baselib_Timer_TickToNanosecondConversionRatio
		{
			// Token: 0x040000D4 RID: 212
			public ulong ticksToNanosecondsNumerator;

			// Token: 0x040000D5 RID: 213
			public ulong ticksToNanosecondsDenominator;
		}
	}
}
