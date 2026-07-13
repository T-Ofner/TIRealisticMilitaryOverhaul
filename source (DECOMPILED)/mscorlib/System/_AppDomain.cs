using System;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;
using System.Security.Policy;
using System.Security.Principal;

namespace System
{
	// Token: 0x02000180 RID: 384
	[CLSCompliant(false)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComVisible(true)]
	[Guid("05F696DC-2B29-3663-AD8B-C4389CF2A713")]
	public interface _AppDomain
	{
		// Token: 0x06001034 RID: 4148
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06001035 RID: 4149
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06001036 RID: 4150
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06001037 RID: 4151
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

		// Token: 0x06001038 RID: 4152
		string ToString();

		// Token: 0x06001039 RID: 4153
		bool Equals(object other);

		// Token: 0x0600103A RID: 4154
		int GetHashCode();

		// Token: 0x0600103B RID: 4155
		Type GetType();

		// Token: 0x0600103C RID: 4156
		[SecurityCritical]
		object InitializeLifetimeService();

		// Token: 0x0600103D RID: 4157
		[SecurityCritical]
		object GetLifetimeService();

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600103E RID: 4158
		// (remove) Token: 0x0600103F RID: 4159
		event EventHandler DomainUnload;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06001040 RID: 4160
		// (remove) Token: 0x06001041 RID: 4161
		event AssemblyLoadEventHandler AssemblyLoad;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06001042 RID: 4162
		// (remove) Token: 0x06001043 RID: 4163
		event EventHandler ProcessExit;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06001044 RID: 4164
		// (remove) Token: 0x06001045 RID: 4165
		event ResolveEventHandler TypeResolve;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06001046 RID: 4166
		// (remove) Token: 0x06001047 RID: 4167
		event ResolveEventHandler ResourceResolve;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06001048 RID: 4168
		// (remove) Token: 0x06001049 RID: 4169
		event ResolveEventHandler AssemblyResolve;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600104A RID: 4170
		// (remove) Token: 0x0600104B RID: 4171
		event UnhandledExceptionEventHandler UnhandledException;

		// Token: 0x0600104C RID: 4172
		AssemblyBuilder DefineDynamicAssembly(AssemblyName name, AssemblyBuilderAccess access);

		// Token: 0x0600104D RID: 4173
		AssemblyBuilder DefineDynamicAssembly(AssemblyName name, AssemblyBuilderAccess access, string dir);

		// Token: 0x0600104E RID: 4174
		AssemblyBuilder DefineDynamicAssembly(AssemblyName name, AssemblyBuilderAccess access, Evidence evidence);

		// Token: 0x0600104F RID: 4175
		AssemblyBuilder DefineDynamicAssembly(AssemblyName name, AssemblyBuilderAccess access, PermissionSet requiredPermissions, PermissionSet optionalPermissions, PermissionSet refusedPermissions);

		// Token: 0x06001050 RID: 4176
		AssemblyBuilder DefineDynamicAssembly(AssemblyName name, AssemblyBuilderAccess access, string dir, Evidence evidence);

		// Token: 0x06001051 RID: 4177
		AssemblyBuilder DefineDynamicAssembly(AssemblyName name, AssemblyBuilderAccess access, string dir, PermissionSet requiredPermissions, PermissionSet optionalPermissions, PermissionSet refusedPermissions);

		// Token: 0x06001052 RID: 4178
		AssemblyBuilder DefineDynamicAssembly(AssemblyName name, AssemblyBuilderAccess access, Evidence evidence, PermissionSet requiredPermissions, PermissionSet optionalPermissions, PermissionSet refusedPermissions);

		// Token: 0x06001053 RID: 4179
		AssemblyBuilder DefineDynamicAssembly(AssemblyName name, AssemblyBuilderAccess access, string dir, Evidence evidence, PermissionSet requiredPermissions, PermissionSet optionalPermissions, PermissionSet refusedPermissions);

		// Token: 0x06001054 RID: 4180
		AssemblyBuilder DefineDynamicAssembly(AssemblyName name, AssemblyBuilderAccess access, string dir, Evidence evidence, PermissionSet requiredPermissions, PermissionSet optionalPermissions, PermissionSet refusedPermissions, bool isSynchronized);

		// Token: 0x06001055 RID: 4181
		ObjectHandle CreateInstance(string assemblyName, string typeName);

		// Token: 0x06001056 RID: 4182
		ObjectHandle CreateInstanceFrom(string assemblyFile, string typeName);

		// Token: 0x06001057 RID: 4183
		ObjectHandle CreateInstance(string assemblyName, string typeName, object[] activationAttributes);

		// Token: 0x06001058 RID: 4184
		ObjectHandle CreateInstanceFrom(string assemblyFile, string typeName, object[] activationAttributes);

		// Token: 0x06001059 RID: 4185
		ObjectHandle CreateInstance(string assemblyName, string typeName, bool ignoreCase, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes, Evidence securityAttributes);

		// Token: 0x0600105A RID: 4186
		ObjectHandle CreateInstanceFrom(string assemblyFile, string typeName, bool ignoreCase, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes, Evidence securityAttributes);

		// Token: 0x0600105B RID: 4187
		Assembly Load(AssemblyName assemblyRef);

		// Token: 0x0600105C RID: 4188
		Assembly Load(string assemblyString);

		// Token: 0x0600105D RID: 4189
		Assembly Load(byte[] rawAssembly);

		// Token: 0x0600105E RID: 4190
		Assembly Load(byte[] rawAssembly, byte[] rawSymbolStore);

		// Token: 0x0600105F RID: 4191
		Assembly Load(byte[] rawAssembly, byte[] rawSymbolStore, Evidence securityEvidence);

		// Token: 0x06001060 RID: 4192
		Assembly Load(AssemblyName assemblyRef, Evidence assemblySecurity);

		// Token: 0x06001061 RID: 4193
		Assembly Load(string assemblyString, Evidence assemblySecurity);

		// Token: 0x06001062 RID: 4194
		int ExecuteAssembly(string assemblyFile, Evidence assemblySecurity);

		// Token: 0x06001063 RID: 4195
		int ExecuteAssembly(string assemblyFile);

		// Token: 0x06001064 RID: 4196
		int ExecuteAssembly(string assemblyFile, Evidence assemblySecurity, string[] args);

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06001065 RID: 4197
		string FriendlyName { get; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06001066 RID: 4198
		string BaseDirectory { get; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06001067 RID: 4199
		string RelativeSearchPath { get; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06001068 RID: 4200
		bool ShadowCopyFiles { get; }

		// Token: 0x06001069 RID: 4201
		Assembly[] GetAssemblies();

		// Token: 0x0600106A RID: 4202
		[SecurityCritical]
		void AppendPrivatePath(string path);

		// Token: 0x0600106B RID: 4203
		[SecurityCritical]
		void ClearPrivatePath();

		// Token: 0x0600106C RID: 4204
		[SecurityCritical]
		void SetShadowCopyPath(string s);

		// Token: 0x0600106D RID: 4205
		[SecurityCritical]
		void ClearShadowCopyPath();

		// Token: 0x0600106E RID: 4206
		[SecurityCritical]
		void SetCachePath(string s);

		// Token: 0x0600106F RID: 4207
		[SecurityCritical]
		void SetData(string name, object data);

		// Token: 0x06001070 RID: 4208
		object GetData(string name);

		// Token: 0x06001071 RID: 4209
		void DoCallBack(CrossAppDomainDelegate theDelegate);

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06001072 RID: 4210
		string DynamicDirectory { get; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06001073 RID: 4211
		Evidence Evidence { get; }

		// Token: 0x06001074 RID: 4212
		[SecurityCritical]
		void SetAppDomainPolicy(PolicyLevel domainPolicy);

		// Token: 0x06001075 RID: 4213
		void SetPrincipalPolicy(PrincipalPolicy policy);

		// Token: 0x06001076 RID: 4214
		void SetThreadPrincipal(IPrincipal principal);
	}
}
