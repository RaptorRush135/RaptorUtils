namespace RaptorUtils.Aspire.Hosting.PostgreSQL;

#pragma warning disable ASPIRERESOURCETRAITS001

using global::Aspire.Hosting;
using global::Aspire.Hosting.ApplicationModel;

/// <summary>
/// Provides extension methods for building <see cref="PostgresServerResource"/> resources.
/// </summary>
public static class PostgresBuilderExtensions
{
    /// <inheritdoc cref="WithPostgresAdminTool{T, TContainer}" />
    public static IResourceBuilder<PostgresServerResource> WithPostgresAdminTool<TContainer>(
        this IResourceBuilder<PostgresServerResource> builder,
        Func<Action<IResourceBuilder<TContainer>>?, string?, IResourceBuilder<PostgresServerResource>> addContainer,
        Action<IResourceBuilder<TContainer>>? configureContainer = null,
        string? containerName = null,
        bool withManualStart = true,
        int? displayOrder = null)
        where TContainer : ContainerResource
    {
        return builder.WithPostgresAdminTool<PostgresServerResource, TContainer>(
            addContainer, configureContainer, containerName, withManualStart, displayOrder);
    }

    /// <summary>
    /// Adds an administration tool container to a PostgreSQL server resource.
    /// </summary>
    /// <typeparam name="T">The PostgreSQL server resource type.</typeparam>
    /// <typeparam name="TContainer">The container resource type used for the administration tool.</typeparam>
    /// <param name="builder">The PostgreSQL server resource builder.</param>
    /// <param name="addContainer">The delegate that adds the administration tool container.</param>
    /// <param name="configureContainer">The delegate that configures the administration tool container.</param>
    /// <param name="containerName">The name of the administration tool container.</param>
    /// <param name="withManualStart">Whether the administration tool requires manual startup.</param>
    /// <param name="displayOrder">The optional display order of the administration tool.</param>
    /// <returns>A resource builder for the PostgreSQL server.</returns>
    public static IResourceBuilder<T> WithPostgresAdminTool<T, TContainer>(
        this IResourceBuilder<T> builder,
        Func<Action<IResourceBuilder<TContainer>>?, string?, IResourceBuilder<T>> addContainer,
        Action<IResourceBuilder<TContainer>>? configureContainer = null,
        string? containerName = null,
        bool withManualStart = true,
        int? displayOrder = null)
        where T : PostgresServerResource
        where TContainer : ContainerResource
    {
        return addContainer.Invoke(
            containerBuilder =>
            {
                containerBuilder.WithParentRelationship(builder);
                if (withManualStart)
                {
                    containerBuilder.WithExplicitStart().WithoutHidden();
                }

                if (displayOrder is { } displayOrderValue)
                {
                    containerBuilder.WithDisplayOrder(displayOrderValue);
                }

                configureContainer?.Invoke(containerBuilder);
            },
            containerName);
    }
}
