using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200072E RID: 1838
	[ComVisible(true)]
	public sealed class BinaryFormatter : IRemotingFormatter, IFormatter
	{
		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06004BF2 RID: 19442 RVA: 0x0010F8FF File Offset: 0x0010DAFF
		// (set) Token: 0x06004BF3 RID: 19443 RVA: 0x0010F907 File Offset: 0x0010DB07
		public FormatterTypeStyle TypeFormat
		{
			get
			{
				return this.m_typeFormat;
			}
			set
			{
				this.m_typeFormat = value;
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06004BF4 RID: 19444 RVA: 0x0010F910 File Offset: 0x0010DB10
		// (set) Token: 0x06004BF5 RID: 19445 RVA: 0x0010F918 File Offset: 0x0010DB18
		public FormatterAssemblyStyle AssemblyFormat
		{
			get
			{
				return this.m_assemblyFormat;
			}
			set
			{
				this.m_assemblyFormat = value;
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06004BF6 RID: 19446 RVA: 0x0010F921 File Offset: 0x0010DB21
		// (set) Token: 0x06004BF7 RID: 19447 RVA: 0x0010F929 File Offset: 0x0010DB29
		public TypeFilterLevel FilterLevel
		{
			get
			{
				return this.m_securityLevel;
			}
			set
			{
				this.m_securityLevel = value;
			}
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06004BF8 RID: 19448 RVA: 0x0010F932 File Offset: 0x0010DB32
		// (set) Token: 0x06004BF9 RID: 19449 RVA: 0x0010F93A File Offset: 0x0010DB3A
		public ISurrogateSelector SurrogateSelector
		{
			get
			{
				return this.m_surrogates;
			}
			set
			{
				this.m_surrogates = value;
			}
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06004BFA RID: 19450 RVA: 0x0010F943 File Offset: 0x0010DB43
		// (set) Token: 0x06004BFB RID: 19451 RVA: 0x0010F94B File Offset: 0x0010DB4B
		public SerializationBinder Binder
		{
			get
			{
				return this.m_binder;
			}
			set
			{
				this.m_binder = value;
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06004BFC RID: 19452 RVA: 0x0010F954 File Offset: 0x0010DB54
		// (set) Token: 0x06004BFD RID: 19453 RVA: 0x0010F95C File Offset: 0x0010DB5C
		public StreamingContext Context
		{
			get
			{
				return this.m_context;
			}
			set
			{
				this.m_context = value;
			}
		}

		// Token: 0x06004BFE RID: 19454 RVA: 0x0010F965 File Offset: 0x0010DB65
		public BinaryFormatter()
		{
			this.m_surrogates = null;
			this.m_context = new StreamingContext(StreamingContextStates.All);
		}

		// Token: 0x06004BFF RID: 19455 RVA: 0x0010F992 File Offset: 0x0010DB92
		public BinaryFormatter(ISurrogateSelector selector, StreamingContext context)
		{
			this.m_surrogates = selector;
			this.m_context = context;
		}

		// Token: 0x06004C00 RID: 19456 RVA: 0x0010F9B6 File Offset: 0x0010DBB6
		public object Deserialize(Stream serializationStream)
		{
			return this.Deserialize(serializationStream, null);
		}

		// Token: 0x06004C01 RID: 19457 RVA: 0x0010F9C0 File Offset: 0x0010DBC0
		[SecurityCritical]
		internal object Deserialize(Stream serializationStream, HeaderHandler handler, bool fCheck)
		{
			return this.Deserialize(serializationStream, handler, fCheck, null);
		}

		// Token: 0x06004C02 RID: 19458 RVA: 0x0010F9CC File Offset: 0x0010DBCC
		[SecuritySafeCritical]
		public object Deserialize(Stream serializationStream, HeaderHandler handler)
		{
			return this.Deserialize(serializationStream, handler, true);
		}

		// Token: 0x06004C03 RID: 19459 RVA: 0x0010F9D7 File Offset: 0x0010DBD7
		[SecuritySafeCritical]
		public object DeserializeMethodResponse(Stream serializationStream, HeaderHandler handler, IMethodCallMessage methodCallMessage)
		{
			return this.Deserialize(serializationStream, handler, true, methodCallMessage);
		}

		// Token: 0x06004C04 RID: 19460 RVA: 0x0010F9E3 File Offset: 0x0010DBE3
		[ComVisible(false)]
		[SecurityCritical]
		public object UnsafeDeserialize(Stream serializationStream, HeaderHandler handler)
		{
			return this.Deserialize(serializationStream, handler, false);
		}

		// Token: 0x06004C05 RID: 19461 RVA: 0x0010F9EE File Offset: 0x0010DBEE
		[SecurityCritical]
		[ComVisible(false)]
		public object UnsafeDeserializeMethodResponse(Stream serializationStream, HeaderHandler handler, IMethodCallMessage methodCallMessage)
		{
			return this.Deserialize(serializationStream, handler, false, methodCallMessage);
		}

		// Token: 0x06004C06 RID: 19462 RVA: 0x0010F9FA File Offset: 0x0010DBFA
		[SecurityCritical]
		internal object Deserialize(Stream serializationStream, HeaderHandler handler, bool fCheck, IMethodCallMessage methodCallMessage)
		{
			return this.Deserialize(serializationStream, handler, fCheck, false, methodCallMessage);
		}

		// Token: 0x06004C07 RID: 19463 RVA: 0x0010FA08 File Offset: 0x0010DC08
		[SecurityCritical]
		internal object Deserialize(Stream serializationStream, HeaderHandler handler, bool fCheck, bool isCrossAppDomain, IMethodCallMessage methodCallMessage)
		{
			if (serializationStream == null)
			{
				throw new ArgumentNullException("serializationStream", Environment.GetResourceString("Parameter '{0}' cannot be null.", new object[] { serializationStream }));
			}
			if (serializationStream.CanSeek && serializationStream.Length == 0L)
			{
				throw new SerializationException(Environment.GetResourceString("Attempting to deserialize an empty stream."));
			}
			InternalFE internalFE = new InternalFE();
			internalFE.FEtypeFormat = this.m_typeFormat;
			internalFE.FEserializerTypeEnum = InternalSerializerTypeE.Binary;
			internalFE.FEassemblyFormat = this.m_assemblyFormat;
			internalFE.FEsecurityLevel = this.m_securityLevel;
			ObjectReader objectReader = new ObjectReader(serializationStream, this.m_surrogates, this.m_context, internalFE, this.m_binder);
			objectReader.crossAppDomainArray = this.m_crossAppDomainArray;
			return objectReader.Deserialize(handler, new __BinaryParser(serializationStream, objectReader), fCheck, isCrossAppDomain, methodCallMessage);
		}

		// Token: 0x06004C08 RID: 19464 RVA: 0x0010FAC1 File Offset: 0x0010DCC1
		public void Serialize(Stream serializationStream, object graph)
		{
			this.Serialize(serializationStream, graph, null);
		}

		// Token: 0x06004C09 RID: 19465 RVA: 0x0010FACC File Offset: 0x0010DCCC
		[SecuritySafeCritical]
		public void Serialize(Stream serializationStream, object graph, Header[] headers)
		{
			this.Serialize(serializationStream, graph, headers, true);
		}

		// Token: 0x06004C0A RID: 19466 RVA: 0x0010FAD8 File Offset: 0x0010DCD8
		[SecurityCritical]
		internal void Serialize(Stream serializationStream, object graph, Header[] headers, bool fCheck)
		{
			if (serializationStream == null)
			{
				throw new ArgumentNullException("serializationStream", Environment.GetResourceString("Parameter '{0}' cannot be null.", new object[] { serializationStream }));
			}
			InternalFE internalFE = new InternalFE();
			internalFE.FEtypeFormat = this.m_typeFormat;
			internalFE.FEserializerTypeEnum = InternalSerializerTypeE.Binary;
			internalFE.FEassemblyFormat = this.m_assemblyFormat;
			ObjectWriter objectWriter = new ObjectWriter(this.m_surrogates, this.m_context, internalFE, this.m_binder);
			__BinaryWriter _BinaryWriter = new __BinaryWriter(serializationStream, objectWriter, this.m_typeFormat);
			objectWriter.Serialize(graph, headers, _BinaryWriter, fCheck);
			this.m_crossAppDomainArray = objectWriter.crossAppDomainArray;
		}

		// Token: 0x06004C0B RID: 19467 RVA: 0x0010FB6C File Offset: 0x0010DD6C
		internal static TypeInformation GetTypeInformation(Type type)
		{
			Dictionary<Type, TypeInformation> dictionary = BinaryFormatter.typeNameCache;
			TypeInformation typeInformation2;
			lock (dictionary)
			{
				TypeInformation typeInformation = null;
				if (!BinaryFormatter.typeNameCache.TryGetValue(type, out typeInformation))
				{
					bool flag2;
					string clrAssemblyName = FormatterServices.GetClrAssemblyName(type, out flag2);
					typeInformation = new TypeInformation(FormatterServices.GetClrTypeFullName(type), clrAssemblyName, flag2);
					BinaryFormatter.typeNameCache.Add(type, typeInformation);
				}
				typeInformation2 = typeInformation;
			}
			return typeInformation2;
		}

		// Token: 0x04002881 RID: 10369
		internal ISurrogateSelector m_surrogates;

		// Token: 0x04002882 RID: 10370
		internal StreamingContext m_context;

		// Token: 0x04002883 RID: 10371
		internal SerializationBinder m_binder;

		// Token: 0x04002884 RID: 10372
		internal FormatterTypeStyle m_typeFormat = FormatterTypeStyle.TypesAlways;

		// Token: 0x04002885 RID: 10373
		internal FormatterAssemblyStyle m_assemblyFormat;

		// Token: 0x04002886 RID: 10374
		internal TypeFilterLevel m_securityLevel = TypeFilterLevel.Full;

		// Token: 0x04002887 RID: 10375
		internal object[] m_crossAppDomainArray;

		// Token: 0x04002888 RID: 10376
		private static Dictionary<Type, TypeInformation> typeNameCache = new Dictionary<Type, TypeInformation>();
	}
}
