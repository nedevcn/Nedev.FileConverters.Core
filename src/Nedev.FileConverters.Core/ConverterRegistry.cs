using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;
using Nedev.FileConverters.Core;

namespace Nedev.FileConverters
{
    /// <summary>
    /// Simple in‑memory registry for converters keyed by source/target formats.
    /// </summary>
    public static class ConverterRegistry
    {
        private static readonly ConcurrentDictionary<(string source, string target), IFileConverter> _map
            = new();

        // initialization flag used by EnsureInitialized; scanning is deferred until first call
        private static bool _initialized;
        private static readonly object _initLock = new();

        private static void EnsureInitialized()
        {
            if (_initialized) return;
            lock (_initLock)
            {
                if (_initialized) return;
                ScanAndRegister();
                _initialized = true;
            }
        }

        private static void ScanAndRegister()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var asm in assemblies)
            {
                Type[] types;
                try { types = asm.GetTypes(); }
                catch (ReflectionTypeLoadException ex) { types = ex.Types.Where(t => t != null).ToArray()!; }

                foreach (var type in types)
                {
                    if (type is null || !typeof(IFileConverter).IsAssignableFrom(type) || type.IsAbstract) continue;
                    var attrs = type.GetCustomAttributes(typeof(FileConverterAttribute), inherit: false);
                    foreach (FileConverterAttribute attr in attrs)
                    {
                        if (Activator.CreateInstance(type) is IFileConverter impl)
                        {
                            Register(attr.SourceFormat, attr.TargetFormat, impl);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Registers a converter for the given source/target pair. If one already exists, it will be overwritten.
        /// </summary>
        public static void Register(string sourceFormat, string targetFormat, IFileConverter converter)
        {
            EnsureInitialized();
            if (sourceFormat == null) throw new ArgumentNullException(nameof(sourceFormat));
            if (targetFormat == null) throw new ArgumentNullException(nameof(targetFormat));
            if (converter == null) throw new ArgumentNullException(nameof(converter));

            _map[(sourceFormat.ToLowerInvariant(), targetFormat.ToLowerInvariant())] = converter;
        }

        /// <summary>
        /// Attempts to retrieve a previously registered converter. Returns null if none is registered.
        /// </summary>
        public static IFileConverter? Get(string sourceFormat, string targetFormat)
        {
            EnsureInitialized();
            if (sourceFormat == null) throw new ArgumentNullException(nameof(sourceFormat));
            if (targetFormat == null) throw new ArgumentNullException(nameof(targetFormat));

            _map.TryGetValue((sourceFormat.ToLowerInvariant(), targetFormat.ToLowerInvariant()), out var converter);
            return converter;
        }
    }
}