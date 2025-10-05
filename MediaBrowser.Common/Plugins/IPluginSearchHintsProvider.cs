using System.Collections.Generic;
using System.Threading;
using MediaBrowser.Model.Search;

namespace MediaBrowser.Common.Plugins;

/// <summary>
/// Decorates a plugin as providing search hints.
/// </summary>
public interface IPluginSearchHintsProvider
{
    /// <summary>
    /// Returns extra search hints for the query; must be fast and safe to call frequently.
    /// </summary>
    /// <param name="query">The user search query.</param>
    /// <param name="cancellationToken">Token for cancelling the request.</param>
    /// <returns>A enumerable collection of extra search results.</returns>
    IEnumerable<SearchHint> GetSearchHints(SearchQuery query, CancellationToken cancellationToken = default);
}
