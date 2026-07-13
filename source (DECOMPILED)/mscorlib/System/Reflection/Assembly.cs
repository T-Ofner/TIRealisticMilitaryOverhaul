using System;
using System.Collections.Generic;
using System.Configuration.Assemblies;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using System.Threading;
using Mono;

namespace System.Reflection
{
	// Token: 0x0200030A RID: 778
	[ComDefaultInterface(typeof(_Assembly))]
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public abstract class Assembly : ICustomAttributeProvider, _Assembly, IEvidenceFactory, ISerializable
	{
		// Token: 0x0600218B RID: 8587 RVA: 0x0007FBD5 File Offset: 0x0007DDD5
		protected Assembly()
		{
			this.resolve_event_holder = new Assembly.ResolveEventHolder();
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x0600218C RID: 8588 RVA: 0x0007FBE8 File Offset: 0x0007DDE8
		// (remove) Token: 0x0600218D RID: 8589 RVA: 0x0007FBF6 File Offset: 0x0007DDF6
		public virtual event ModuleResolveEventHandler ModuleResolve
		{
			[SecurityPermission(SecurityAction.LinkDemand, ControlAppDomain = true)]
			add
			{
				this.resolve_event_holder.ModuleResolve += value;
			}
			[SecurityPermission(SecurityAction.LinkDemand, ControlAppDomain = true)]
			remove
			{
				this.resolve_event_holder.ModuleResolve -= value;
			}
		}

		// Token: 0x0600218E RID: 8590
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern string get_code_base(bool escaped);

		// Token: 0x0600218F RID: 8591
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern string get_fullname();

		// Token: 0x06002190 RID: 8592
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern string get_location();

		// Token: 0x06002191 RID: 8593
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern string InternalImageRuntimeVersion();

		// Token: 0x06002192 RID: 8594
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string GetAotId();

		// Token: 0x06002193 RID: 8595 RVA: 0x0007FC04 File Offset: 0x0007DE04
		private string GetCodeBase(bool escaped)
		{
			string text = this.get_code_base(escaped);
			if (SecurityManager.SecurityEnabled && string.Compare("FILE://", 0, text, 0, 7, true, CultureInfo.InvariantCulture) == 0)
			{
				string text2 = text.Substring(7);
				new FileIOPermission(FileIOPermissionAccess.PathDiscovery, text2).Demand();
			}
			return text;
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06002194 RID: 8596 RVA: 0x0007FC4B File Offset: 0x0007DE4B
		public virtual string CodeBase
		{
			get
			{
				return this.GetCodeBase(false);
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x0007FC54 File Offset: 0x0007DE54
		public virtual string EscapedCodeBase
		{
			[SecuritySafeCritical]
			get
			{
				return this.GetCodeBase(true);
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06002196 RID: 8598 RVA: 0x0003D958 File Offset: 0x0003BB58
		public virtual string FullName
		{
			get
			{
				return this.ToString();
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06002197 RID: 8599
		public virtual extern MethodInfo EntryPoint
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06002198 RID: 8600 RVA: 0x0007FC5D File Offset: 0x0007DE5D
		public virtual Evidence Evidence
		{
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true)]
			get
			{
				return this.UnprotectedGetEvidence();
			}
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x0007FC68 File Offset: 0x0007DE68
		internal Evidence UnprotectedGetEvidence()
		{
			if (this._evidence == null)
			{
				lock (this)
				{
					this._evidence = Evidence.GetDefaultHostEvidence(this);
				}
			}
			return this._evidence;
		}

		// Token: 0x0600219A RID: 8602
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern bool get_global_assembly_cache();

		// Token: 0x170004E7 RID: 1255
		// (set) Token: 0x0600219B RID: 8603 RVA: 0x0007FCB8 File Offset: 0x0007DEB8
		internal bool FromByteArray
		{
			set
			{
				this.fromByteArray = value;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x0600219C RID: 8604 RVA: 0x0007FCC4 File Offset: 0x0007DEC4
		public virtual string Location
		{
			get
			{
				if (this.fromByteArray)
				{
					return string.Empty;
				}
				string location = this.get_location();
				if (location != string.Empty && SecurityManager.SecurityEnabled)
				{
					new FileIOPermission(FileIOPermissionAccess.PathDiscovery, location).Demand();
				}
				return location;
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x0600219D RID: 8605 RVA: 0x0007FD07 File Offset: 0x0007DF07
		[ComVisible(false)]
		public virtual string ImageRuntimeVersion
		{
			get
			{
				return this.InternalImageRuntimeVersion();
			}
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecurityCritical]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x000330F9 File Offset: 0x000312F9
		public virtual bool IsDefined(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.IsDefined(this, attributeType, inherit);
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x0007FAF9 File Offset: 0x0007DCF9
		public virtual object[] GetCustomAttributes(bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, inherit);
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x0007FB02 File Offset: 0x0007DD02
		public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
		}

		// Token: 0x060021A2 RID: 8610
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern object GetFilesInternal(string name, bool getResourceModules);

		// Token: 0x060021A3 RID: 8611 RVA: 0x0007FD0F File Offset: 0x0007DF0F
		public virtual FileStream[] GetFiles()
		{
			return this.GetFiles(false);
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x0007FD18 File Offset: 0x0007DF18
		public virtual FileStream[] GetFiles(bool getResourceModules)
		{
			string[] array = (string[])this.GetFilesInternal(null, getResourceModules);
			if (array == null)
			{
				return EmptyArray<FileStream>.Value;
			}
			string location = this.Location;
			FileStream[] array2;
			if (location != string.Empty)
			{
				array2 = new FileStream[array.Length + 1];
				array2[0] = new FileStream(location, FileMode.Open, FileAccess.Read);
				for (int i = 0; i < array.Length; i++)
				{
					array2[i + 1] = new FileStream(array[i], FileMode.Open, FileAccess.Read);
				}
			}
			else
			{
				array2 = new FileStream[array.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array2[j] = new FileStream(array[j], FileMode.Open, FileAccess.Read);
				}
			}
			return array2;
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x0007FDB0 File Offset: 0x0007DFB0
		public virtual FileStream GetFile(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException(null, "Name cannot be null.");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException("Empty name is not valid");
			}
			string text = (string)this.GetFilesInternal(name, true);
			if (text != null)
			{
				return new FileStream(text, FileMode.Open, FileAccess.Read);
			}
			return null;
		}

		// Token: 0x060021A6 RID: 8614
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern IntPtr GetManifestResourceInternal(string name, out int size, out Module module);

		// Token: 0x060021A7 RID: 8615 RVA: 0x0007FDFC File Offset: 0x0007DFFC
		public unsafe virtual Stream GetManifestResourceStream(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException("String cannot have zero length.", "name");
			}
			ManifestResourceInfo manifestResourceInfo = this.GetManifestResourceInfo(name);
			if (manifestResourceInfo == null)
			{
				Assembly assembly = AppDomain.CurrentDomain.DoResourceResolve(name, this);
				if (assembly != null && assembly != this)
				{
					return assembly.GetManifestResourceStream(name);
				}
				return null;
			}
			else
			{
				if (manifestResourceInfo.ReferencedAssembly != null)
				{
					return manifestResourceInfo.ReferencedAssembly.GetManifestResourceStream(name);
				}
				if (manifestResourceInfo.FileName != null && manifestResourceInfo.ResourceLocation == (ResourceLocation)0)
				{
					if (this.fromByteArray)
					{
						throw new FileNotFoundException(manifestResourceInfo.FileName);
					}
					return new FileStream(Path.Combine(Path.GetDirectoryName(this.Location), manifestResourceInfo.FileName), FileMode.Open, FileAccess.Read);
				}
				else
				{
					int num;
					Module module;
					IntPtr manifestResourceInternal = this.GetManifestResourceInternal(name, out num, out module);
					if (manifestResourceInternal == (IntPtr)0)
					{
						return null;
					}
					return new Assembly.UnmanagedMemoryStreamForModule((byte*)(void*)manifestResourceInternal, (long)num, module);
				}
			}
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x0007FEF0 File Offset: 0x0007E0F0
		public virtual Stream GetManifestResourceStream(Type type, string name)
		{
			StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
			return this.GetManifestResourceStream(type, name, false, ref stackCrawlMark);
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x0007FF0C File Offset: 0x0007E10C
		internal Stream GetManifestResourceStream(Type type, string name, bool skipSecurityCheck, ref StackCrawlMark stackMark)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (type == null)
			{
				if (name == null)
				{
					throw new ArgumentNullException("type");
				}
			}
			else
			{
				string @namespace = type.Namespace;
				if (@namespace != null)
				{
					stringBuilder.Append(@namespace);
					if (name != null)
					{
						stringBuilder.Append(Type.Delimiter);
					}
				}
			}
			if (name != null)
			{
				stringBuilder.Append(name);
			}
			return this.GetManifestResourceStream(stringBuilder.ToString());
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x0007FF6E File Offset: 0x0007E16E
		internal Stream GetManifestResourceStream(string name, ref StackCrawlMark stackMark, bool skipSecurityCheck)
		{
			return this.GetManifestResourceStream(null, name, skipSecurityCheck, ref stackMark);
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x0007FF7A File Offset: 0x0007E17A
		internal string GetSimpleName()
		{
			return this.GetName(true).Name;
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x0007FF88 File Offset: 0x0007E188
		internal byte[] GetPublicKey()
		{
			return this.GetName(true).GetPublicKey();
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x0007FF96 File Offset: 0x0007E196
		internal Version GetVersion()
		{
			return this.GetName(true).Version;
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x0007FFA4 File Offset: 0x0007E1A4
		private AssemblyNameFlags GetFlags()
		{
			return this.GetName(true).Flags;
		}

		// Token: 0x060021AF RID: 8623
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal virtual extern Type[] GetTypes(bool exportedOnly);

		// Token: 0x060021B0 RID: 8624 RVA: 0x0007FFB2 File Offset: 0x0007E1B2
		public virtual Type[] GetTypes()
		{
			return this.GetTypes(false);
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x0007FFBB File Offset: 0x0007E1BB
		public virtual Type[] GetExportedTypes()
		{
			return this.GetTypes(true);
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x0007FFC4 File Offset: 0x0007E1C4
		public virtual Type GetType(string name, bool throwOnError)
		{
			return this.GetType(name, throwOnError, false);
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x0007FFCF File Offset: 0x0007E1CF
		public virtual Type GetType(string name)
		{
			return this.GetType(name, false, false);
		}

		// Token: 0x060021B4 RID: 8628
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern Type InternalGetType(Module module, string name, bool throwOnError, bool ignoreCase);

		// Token: 0x060021B5 RID: 8629
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void InternalGetAssemblyName(string assemblyFile, out MonoAssemblyName aname, out string codebase);

		// Token: 0x060021B6 RID: 8630 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual AssemblyName GetName(bool copiedName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x0007FFDA File Offset: 0x0007E1DA
		public virtual AssemblyName GetName()
		{
			return this.GetName(false);
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x0007FFE3 File Offset: 0x0007E1E3
		public override string ToString()
		{
			if (this.assemblyName != null)
			{
				return this.assemblyName;
			}
			this.assemblyName = this.get_fullname();
			return this.assemblyName;
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x00080006 File Offset: 0x0007E206
		public static string CreateQualifiedName(string assemblyName, string typeName)
		{
			return typeName + ", " + assemblyName;
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x00080014 File Offset: 0x0007E214
		public static Assembly GetAssembly(Type type)
		{
			if (type != null)
			{
				return type.Assembly;
			}
			throw new ArgumentNullException("type");
		}

		// Token: 0x060021BB RID: 8635
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern Assembly GetEntryAssembly();

		// Token: 0x060021BC RID: 8636 RVA: 0x00080030 File Offset: 0x0007E230
		internal Assembly GetSatelliteAssembly(CultureInfo culture, Version version, bool throwOnError)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
			string text = this.GetSimpleName() + ".resources";
			return this.InternalGetSatelliteAssembly(text, culture, version, true, ref stackCrawlMark);
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x0008006C File Offset: 0x0007E26C
		internal RuntimeAssembly InternalGetSatelliteAssembly(string name, CultureInfo culture, Version version, bool throwOnFileNotFound, ref StackCrawlMark stackMark)
		{
			AssemblyName assemblyName = new AssemblyName();
			assemblyName.SetPublicKey(this.GetPublicKey());
			assemblyName.Flags = this.GetFlags() | AssemblyNameFlags.PublicKey;
			if (version == null)
			{
				assemblyName.Version = this.GetVersion();
			}
			else
			{
				assemblyName.Version = version;
			}
			assemblyName.CultureInfo = culture;
			assemblyName.Name = name;
			try
			{
				Assembly assembly = AppDomain.CurrentDomain.LoadSatellite(assemblyName, false);
				if (assembly != null)
				{
					return (RuntimeAssembly)assembly;
				}
			}
			catch (FileNotFoundException)
			{
			}
			if (string.IsNullOrEmpty(this.Location))
			{
				return null;
			}
			string text = Path.Combine(Path.GetDirectoryName(this.Location), Path.Combine(culture.Name, assemblyName.Name + ".dll"));
			RuntimeAssembly runtimeAssembly;
			try
			{
				runtimeAssembly = (RuntimeAssembly)Assembly.LoadFrom(text);
			}
			catch
			{
				if (throwOnFileNotFound || File.Exists(text))
				{
					throw;
				}
				runtimeAssembly = null;
			}
			return runtimeAssembly;
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x00033A19 File Offset: 0x00031C19
		Type _Assembly.GetType()
		{
			return base.GetType();
		}

		// Token: 0x060021BF RID: 8639
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Assembly LoadFrom(string assemblyFile, bool refonly);

		// Token: 0x060021C0 RID: 8640 RVA: 0x00080164 File Offset: 0x0007E364
		public static Assembly LoadFrom(string assemblyFile)
		{
			return Assembly.LoadFrom(assemblyFile, false);
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x00080170 File Offset: 0x0007E370
		[Obsolete]
		public static Assembly LoadFrom(string assemblyFile, Evidence securityEvidence)
		{
			Assembly assembly = Assembly.LoadFrom(assemblyFile, false);
			if (assembly != null && securityEvidence != null)
			{
				assembly.Evidence.Merge(securityEvidence);
			}
			return assembly;
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x0002126B File Offset: 0x0001F46B
		[Obsolete]
		[MonoTODO("This overload is not currently implemented")]
		public static Assembly LoadFrom(string assemblyFile, Evidence securityEvidence, byte[] hashValue, AssemblyHashAlgorithm hashAlgorithm)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public static Assembly LoadFrom(string assemblyFile, byte[] hashValue, AssemblyHashAlgorithm hashAlgorithm)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x0008019E File Offset: 0x0007E39E
		public static Assembly UnsafeLoadFrom(string assemblyFile)
		{
			return Assembly.LoadFrom(assemblyFile);
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x000801A6 File Offset: 0x0007E3A6
		[Obsolete]
		public static Assembly LoadFile(string path, Evidence securityEvidence)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (path == string.Empty)
			{
				throw new ArgumentException("Path can't be empty", "path");
			}
			return Assembly.LoadFrom(path, securityEvidence);
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x000801DA File Offset: 0x0007E3DA
		public static Assembly LoadFile(string path)
		{
			return Assembly.LoadFile(path, null);
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x000801E3 File Offset: 0x0007E3E3
		public static Assembly Load(string assemblyString)
		{
			return AppDomain.CurrentDomain.Load(assemblyString);
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x000801F0 File Offset: 0x0007E3F0
		[Obsolete]
		public static Assembly Load(string assemblyString, Evidence assemblySecurity)
		{
			return AppDomain.CurrentDomain.Load(assemblyString, assemblySecurity);
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x000801FE File Offset: 0x0007E3FE
		public static Assembly Load(AssemblyName assemblyRef)
		{
			return AppDomain.CurrentDomain.Load(assemblyRef);
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x0008020B File Offset: 0x0007E40B
		[Obsolete]
		public static Assembly Load(AssemblyName assemblyRef, Evidence assemblySecurity)
		{
			return AppDomain.CurrentDomain.Load(assemblyRef, assemblySecurity);
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x00080219 File Offset: 0x0007E419
		public static Assembly Load(byte[] rawAssembly)
		{
			return AppDomain.CurrentDomain.Load(rawAssembly);
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x00080226 File Offset: 0x0007E426
		public static Assembly Load(byte[] rawAssembly, byte[] rawSymbolStore)
		{
			return AppDomain.CurrentDomain.Load(rawAssembly, rawSymbolStore);
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x00080234 File Offset: 0x0007E434
		[Obsolete]
		public static Assembly Load(byte[] rawAssembly, byte[] rawSymbolStore, Evidence securityEvidence)
		{
			return AppDomain.CurrentDomain.Load(rawAssembly, rawSymbolStore, securityEvidence);
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x00080226 File Offset: 0x0007E426
		[MonoLimitation("Argument securityContextSource is ignored")]
		public static Assembly Load(byte[] rawAssembly, byte[] rawSymbolStore, SecurityContextSource securityContextSource)
		{
			return AppDomain.CurrentDomain.Load(rawAssembly, rawSymbolStore);
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x00080243 File Offset: 0x0007E443
		public static Assembly ReflectionOnlyLoad(byte[] rawAssembly)
		{
			return AppDomain.CurrentDomain.Load(rawAssembly, null, null, true);
		}

		// Token: 0x060021D0 RID: 8656 RVA: 0x00080253 File Offset: 0x0007E453
		public static Assembly ReflectionOnlyLoad(string assemblyString)
		{
			return AppDomain.CurrentDomain.Load(assemblyString, null, true);
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x00080262 File Offset: 0x0007E462
		public static Assembly ReflectionOnlyLoadFrom(string assemblyFile)
		{
			if (assemblyFile == null)
			{
				throw new ArgumentNullException("assemblyFile");
			}
			return Assembly.LoadFrom(assemblyFile, true);
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x00080279 File Offset: 0x0007E479
		[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public static Assembly LoadWithPartialName(string partialName)
		{
			return Assembly.LoadWithPartialName(partialName, null);
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("Not implemented")]
		public Module LoadModule(string moduleName, byte[] rawModule)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("Not implemented")]
		public virtual Module LoadModule(string moduleName, byte[] rawModule, byte[] rawSymbolStore)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060021D5 RID: 8661
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern Assembly load_with_partial_name(string name, Evidence e);

		// Token: 0x060021D6 RID: 8662 RVA: 0x00080282 File Offset: 0x0007E482
		[Obsolete("This method has been deprecated. Please use Assembly.Load() instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence)
		{
			return Assembly.LoadWithPartialName(partialName, securityEvidence, true);
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x0008028C File Offset: 0x0007E48C
		internal static Assembly LoadWithPartialName(string partialName, Evidence securityEvidence, bool oldBehavior)
		{
			if (!oldBehavior)
			{
				throw new NotImplementedException();
			}
			if (partialName == null)
			{
				throw new NullReferenceException();
			}
			return Assembly.load_with_partial_name(partialName, securityEvidence);
		}

		// Token: 0x060021D8 RID: 8664 RVA: 0x000802A7 File Offset: 0x0007E4A7
		public object CreateInstance(string typeName)
		{
			return this.CreateInstance(typeName, false);
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x000802B4 File Offset: 0x0007E4B4
		public object CreateInstance(string typeName, bool ignoreCase)
		{
			Type type = this.GetType(typeName, false, ignoreCase);
			if (type == null)
			{
				return null;
			}
			object obj;
			try
			{
				obj = Activator.CreateInstance(type);
			}
			catch (InvalidOperationException)
			{
				throw new ArgumentException("It is illegal to invoke a method on a Type loaded via ReflectionOnly methods.");
			}
			return obj;
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x00080300 File Offset: 0x0007E500
		public virtual object CreateInstance(string typeName, bool ignoreCase, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes)
		{
			Type type = this.GetType(typeName, false, ignoreCase);
			if (type == null)
			{
				return null;
			}
			object obj;
			try
			{
				obj = Activator.CreateInstance(type, bindingAttr, binder, args, culture, activationAttributes);
			}
			catch (InvalidOperationException)
			{
				throw new ArgumentException("It is illegal to invoke a method on a Type loaded via ReflectionOnly methods.");
			}
			return obj;
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x00080354 File Offset: 0x0007E554
		public Module[] GetLoadedModules()
		{
			return this.GetLoadedModules(false);
		}

		// Token: 0x060021DC RID: 8668 RVA: 0x0008035D File Offset: 0x0007E55D
		public Module[] GetModules()
		{
			return this.GetModules(false);
		}

		// Token: 0x060021DD RID: 8669
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal virtual extern Module[] GetModulesInternal();

		// Token: 0x060021DE RID: 8670
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern string[] GetManifestResourceNames();

		// Token: 0x060021DF RID: 8671
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern Assembly GetExecutingAssembly();

		// Token: 0x060021E0 RID: 8672
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern Assembly GetCallingAssembly();

		// Token: 0x060021E1 RID: 8673
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern IntPtr InternalGetReferencedAssemblies(Assembly module);

		// Token: 0x060021E2 RID: 8674 RVA: 0x00080368 File Offset: 0x0007E568
		internal unsafe static AssemblyName[] GetReferencedAssemblies(Assembly module)
		{
			AssemblyName[] array2;
			using (SafeGPtrArrayHandle safeGPtrArrayHandle = new SafeGPtrArrayHandle(Assembly.InternalGetReferencedAssemblies(module)))
			{
				int length = safeGPtrArrayHandle.Length;
				try
				{
					AssemblyName[] array = new AssemblyName[length];
					for (int i = 0; i < length; i++)
					{
						AssemblyName assemblyName = new AssemblyName();
						MonoAssemblyName* ptr = (MonoAssemblyName*)(void*)safeGPtrArrayHandle[i];
						assemblyName.FillName(ptr, null, true, false, true, true);
						array[i] = assemblyName;
					}
					array2 = array;
				}
				finally
				{
					for (int j = 0; j < length; j++)
					{
						MonoAssemblyName* ptr2 = (MonoAssemblyName*)(void*)safeGPtrArrayHandle[j];
						RuntimeMarshal.FreeAssemblyName(ref *ptr2, true);
					}
				}
			}
			return array2;
		}

		// Token: 0x060021E3 RID: 8675
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern bool GetManifestResourceInfoInternal(string name, ManifestResourceInfo info);

		// Token: 0x060021E4 RID: 8676 RVA: 0x00080420 File Offset: 0x0007E620
		public virtual ManifestResourceInfo GetManifestResourceInfo(string resourceName)
		{
			if (resourceName == null)
			{
				throw new ArgumentNullException("resourceName");
			}
			if (resourceName.Length == 0)
			{
				throw new ArgumentException("String cannot have zero length.");
			}
			ManifestResourceInfo manifestResourceInfo = new ManifestResourceInfo(null, null, (ResourceLocation)0);
			if (this.GetManifestResourceInfoInternal(resourceName, manifestResourceInfo))
			{
				return manifestResourceInfo;
			}
			return null;
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x060021E5 RID: 8677 RVA: 0x0005BE76 File Offset: 0x0005A076
		[ComVisible(false)]
		[MonoTODO("Currently it always returns zero")]
		public virtual long HostContext
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x00080464 File Offset: 0x0007E664
		internal virtual Module GetManifestModule()
		{
			return this.GetManifestModuleInternal();
		}

		// Token: 0x060021E7 RID: 8679
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern Module GetManifestModuleInternal();

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x060021E8 RID: 8680
		[ComVisible(false)]
		public virtual extern bool ReflectionOnly
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x0007E4E5 File Offset: 0x0007C6E5
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x0008046C File Offset: 0x0007E66C
		public override bool Equals(object o)
		{
			return this == o || (o != null && ((Assembly)o)._mono_assembly == this._mono_assembly);
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x00080490 File Offset: 0x0007E690
		internal void Resolve()
		{
			lock (this)
			{
				this.LoadAssemblyPermissions();
				Evidence evidence = new Evidence(this.UnprotectedGetEvidence());
				evidence.AddHost(new PermissionRequestEvidence(this._minimum, this._optional, this._refuse));
				this._granted = SecurityManager.ResolvePolicy(evidence, this._minimum, this._optional, this._refuse, out this._denied);
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x00080518 File Offset: 0x0007E718
		internal PermissionSet GrantedPermissionSet
		{
			get
			{
				if (this._granted == null)
				{
					if (SecurityManager.ResolvingPolicyLevel != null)
					{
						if (SecurityManager.ResolvingPolicyLevel.IsFullTrustAssembly(this))
						{
							return DefaultPolicies.FullTrust;
						}
						return null;
					}
					else
					{
						this.Resolve();
					}
				}
				return this._granted;
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x060021ED RID: 8685 RVA: 0x0008054A File Offset: 0x0007E74A
		internal PermissionSet DeniedPermissionSet
		{
			get
			{
				if (this._granted == null)
				{
					if (SecurityManager.ResolvingPolicyLevel != null)
					{
						if (SecurityManager.ResolvingPolicyLevel.IsFullTrustAssembly(this))
						{
							return null;
						}
						return DefaultPolicies.FullTrust;
					}
					else
					{
						this.Resolve();
					}
				}
				return this._denied;
			}
		}

		// Token: 0x060021EE RID: 8686
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool LoadPermissions(Assembly a, ref IntPtr minimum, ref int minLength, ref IntPtr optional, ref int optLength, ref IntPtr refused, ref int refLength);

		// Token: 0x060021EF RID: 8687 RVA: 0x0008057C File Offset: 0x0007E77C
		private void LoadAssemblyPermissions()
		{
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			IntPtr zero3 = IntPtr.Zero;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (Assembly.LoadPermissions(this, ref zero, ref num, ref zero2, ref num2, ref zero3, ref num3))
			{
				if (num > 0)
				{
					byte[] array = new byte[num];
					Marshal.Copy(zero, array, 0, num);
					this._minimum = SecurityManager.Decode(array);
				}
				if (num2 > 0)
				{
					byte[] array2 = new byte[num2];
					Marshal.Copy(zero2, array2, 0, num2);
					this._optional = SecurityManager.Decode(array2);
				}
				if (num3 > 0)
				{
					byte[] array3 = new byte[num3];
					Marshal.Copy(zero3, array3, 0, num3);
					this._refuse = SecurityManager.Decode(array3);
				}
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x00080626 File Offset: 0x0007E826
		public virtual PermissionSet PermissionSet
		{
			get
			{
				return this.GrantedPermissionSet;
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x060021F1 RID: 8689 RVA: 0x0008062E File Offset: 0x0007E82E
		public virtual SecurityRuleSet SecurityRuleSet
		{
			get
			{
				throw Assembly.CreateNIE();
			}
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x00080635 File Offset: 0x0007E835
		private static Exception CreateNIE()
		{
			return new NotImplementedException("Derived classes must implement it");
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x00080641 File Offset: 0x0007E841
		public virtual IList<CustomAttributeData> GetCustomAttributesData()
		{
			return CustomAttributeData.GetCustomAttributes(this);
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x060021F4 RID: 8692 RVA: 0x00003B29 File Offset: 0x00001D29
		[MonoTODO]
		public bool IsFullyTrusted
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x0008062E File Offset: 0x0007E82E
		public virtual Type GetType(string name, bool throwOnError, bool ignoreCase)
		{
			throw Assembly.CreateNIE();
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x0008062E File Offset: 0x0007E82E
		public virtual Module GetModule(string name)
		{
			throw Assembly.CreateNIE();
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x0008062E File Offset: 0x0007E82E
		public virtual AssemblyName[] GetReferencedAssemblies()
		{
			throw Assembly.CreateNIE();
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x0008062E File Offset: 0x0007E82E
		public virtual Module[] GetModules(bool getResourceModules)
		{
			throw Assembly.CreateNIE();
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x0008062E File Offset: 0x0007E82E
		[MonoTODO("Always returns the same as GetModules")]
		public virtual Module[] GetLoadedModules(bool getResourceModules)
		{
			throw Assembly.CreateNIE();
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x0008062E File Offset: 0x0007E82E
		public virtual Assembly GetSatelliteAssembly(CultureInfo culture)
		{
			throw Assembly.CreateNIE();
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x0008062E File Offset: 0x0007E82E
		public virtual Assembly GetSatelliteAssembly(CultureInfo culture, Version version)
		{
			throw Assembly.CreateNIE();
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x060021FC RID: 8700 RVA: 0x0008062E File Offset: 0x0007E82E
		public virtual Module ManifestModule
		{
			get
			{
				throw Assembly.CreateNIE();
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x060021FD RID: 8701 RVA: 0x0008062E File Offset: 0x0007E82E
		public virtual bool GlobalAssemblyCache
		{
			get
			{
				throw Assembly.CreateNIE();
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsDynamic
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x00080649 File Offset: 0x0007E849
		public static bool operator ==(Assembly left, Assembly right)
		{
			return left == right || (!((left == null) ^ (right == null)) && left.Equals(right));
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x00080665 File Offset: 0x0007E865
		public static bool operator !=(Assembly left, Assembly right)
		{
			return left != right && (((left == null) ^ (right == null)) || !left.Equals(right));
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06002201 RID: 8705 RVA: 0x00080684 File Offset: 0x0007E884
		public virtual IEnumerable<TypeInfo> DefinedTypes
		{
			get
			{
				foreach (Type type in this.GetTypes())
				{
					yield return type.GetTypeInfo();
				}
				Type[] array = null;
				yield break;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06002202 RID: 8706 RVA: 0x00080694 File Offset: 0x0007E894
		public virtual IEnumerable<Type> ExportedTypes
		{
			get
			{
				return this.GetExportedTypes();
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06002203 RID: 8707 RVA: 0x0008069C File Offset: 0x0007E89C
		public virtual IEnumerable<Module> Modules
		{
			get
			{
				return this.GetModules();
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06002204 RID: 8708 RVA: 0x000806A4 File Offset: 0x0007E8A4
		public virtual IEnumerable<CustomAttributeData> CustomAttributes
		{
			get
			{
				return this.GetCustomAttributesData();
			}
		}

		// Token: 0x040012E8 RID: 4840
		internal IntPtr _mono_assembly;

		// Token: 0x040012E9 RID: 4841
		private Assembly.ResolveEventHolder resolve_event_holder;

		// Token: 0x040012EA RID: 4842
		private Evidence _evidence;

		// Token: 0x040012EB RID: 4843
		internal PermissionSet _minimum;

		// Token: 0x040012EC RID: 4844
		internal PermissionSet _optional;

		// Token: 0x040012ED RID: 4845
		internal PermissionSet _refuse;

		// Token: 0x040012EE RID: 4846
		private PermissionSet _granted;

		// Token: 0x040012EF RID: 4847
		private PermissionSet _denied;

		// Token: 0x040012F0 RID: 4848
		private bool fromByteArray;

		// Token: 0x040012F1 RID: 4849
		private string assemblyName;

		// Token: 0x0200030B RID: 779
		internal class ResolveEventHolder
		{
			// Token: 0x14000017 RID: 23
			// (add) Token: 0x06002205 RID: 8709 RVA: 0x000806AC File Offset: 0x0007E8AC
			// (remove) Token: 0x06002206 RID: 8710 RVA: 0x000806E4 File Offset: 0x0007E8E4
			public event ModuleResolveEventHandler ModuleResolve;
		}

		// Token: 0x0200030C RID: 780
		internal class UnmanagedMemoryStreamForModule : UnmanagedMemoryStream
		{
			// Token: 0x06002208 RID: 8712 RVA: 0x00080719 File Offset: 0x0007E919
			public unsafe UnmanagedMemoryStreamForModule(byte* pointer, long length, Module module)
				: base(pointer, length)
			{
				this.module = module;
			}

			// Token: 0x06002209 RID: 8713 RVA: 0x0008072A File Offset: 0x0007E92A
			protected override void Dispose(bool disposing)
			{
				if (this._isOpen)
				{
					this.module = null;
				}
				base.Dispose(disposing);
			}

			// Token: 0x040012F3 RID: 4851
			private Module module;
		}
	}
}
