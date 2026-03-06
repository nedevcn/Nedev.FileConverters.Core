using System;
using Microsoft.Extensions.DependencyInjection;
using Nedev.FileConverters;

namespace Nedev.FileConverters.Core
{
    /// <summary>
    /// Extension methods for registering converters with <see cref="IServiceCollection"/>.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds a converter instance to the DI container and registers it in the global registry.
        /// </summary>
        public static IServiceCollection AddFileConverter(this IServiceCollection services,
            string sourceFormat, string targetFormat, IFileConverter converter)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            ConverterRegistry.Register(sourceFormat, targetFormat, converter);
            services.AddSingleton(converter);
            return services;
        }
    }
}