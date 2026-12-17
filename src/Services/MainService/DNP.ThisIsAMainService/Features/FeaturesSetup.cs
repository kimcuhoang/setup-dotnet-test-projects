using System.Reflection;
using DNP.ThisIsAMainService.Common.SliceEndpoints;
using DNP.ThisIsAMainService.Features.People;

namespace DNP.ThisIsAMainService.Features;

public static class FeaturesSetup
{
    extension(WebApplicationBuilder builder)
    {
        /// <summary>
        /// Registers every public, concrete <see cref="ISliceEndpoint"/> and <see cref="ISliceEndpointGroup"/> class
        /// in <paramref name="assembly"/> as a singleton, under its own type and its interfaces.
        /// </summary>
        public WebApplicationBuilder AddSliceEndpoints(Assembly assembly)
        {
            builder.Services.Scan(scan => scan
                .FromAssemblies(assembly)
                .AddClasses(classes => classes.Where(type =>
                    !type.IsAbstract
                    && (typeof(ISliceEndpoint).IsAssignableFrom(type)
                        || typeof(ISliceEndpointGroup).IsAssignableFrom(type))),
                    publicOnly: true)
                .AsSelfWithInterfaces()
                .WithSingletonLifetime());

            return builder;
        }

        /// <summary>
        /// Registers every public class whose name ends in <c>Handler</c> and that sits in <paramref name="assembly"/>'s
        /// <c>Features</c> namespace or below, as itself, scoped. A handler needs no line of its own.
        /// </summary>
        public WebApplicationBuilder AddSliceHandlers(Assembly assembly)
        {
            var features = assembly.GetName().Name + ".Features";
            builder.Services.Scan(scan => scan
                .FromAssemblies(assembly)
                .AddClasses(classes => classes.Where(type =>
                    type.Name.EndsWith("Handler", StringComparison.Ordinal)
                    && type.Namespace is { } ns
                    && (ns == features || ns.StartsWith(features + ".", StringComparison.Ordinal))),
                    publicOnly: true)
                .AsSelf()
                .WithScopedLifetime());

            return builder;
        }

        public WebApplicationBuilder AddFeatures()
        {
            builder.AddPeopleFeature();
            builder.AddSliceEndpoints(Assembly.GetExecutingAssembly());
            return builder;
        }
    }

    extension(WebApplication app)
    {
        public WebApplication UseFeatures()
        {
            app.MapControllers();
            app.MapPeopleEndpoints();

            var groups = new Dictionary<Type, RouteGroupBuilder>();

            RouteGroupBuilder MapGroup(ISliceEndpointGroup group)
            {
                if (groups.TryGetValue(group.GetType(), out var mapped))
                {
                    return mapped;
                }

                IEndpointRouteBuilder parent = group.Parent is { } parentGroup
                    ? MapGroup(parentGroup)
                    : app;
                var builder = parent.MapGroup(group.Prefix);
                group.Configure(builder);
                groups[group.GetType()] = builder;
                return builder;
            }

            foreach (var endpoint in app.Services.GetServices<ISliceEndpoint>())
            {
                var group = (ISliceEndpointGroup)app.Services.GetRequiredService(endpoint.GroupType);
                endpoint.Map(MapGroup(group))
                    .WithMetadata(new SliceEndpointMarker(endpoint.GetType()));
            }

            return app;
        }
    }
}