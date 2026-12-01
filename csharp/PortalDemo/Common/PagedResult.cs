// Module: Common / PagedResult
// Purpose: One shape for paged lists (team grid, report paging later).
// Description: Carries the slice plus enough counts that callers can
//   render "page X of Y" without a second query. TotalPages rounds up,
//   so 11 rows at size 10 still reports 2 pages.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// A single page of items. Overall tasks: hold the slice + paging math.
/// </summary>
/// <typeparam name="T">Row type. Example: TeamGridRow.</typeparam>
public class PagedResult<T>
{
    #region Public Properties

    /// <summary>Rows on this page. Example: 10 TeamGridRows.</summary>
    public List<T> Items { get; set; }

    /// <summary>1-based page number. Possible values: 1..TotalPages. Example: 1.</summary>
    public int Page { get; set; }

    /// <summary>Requested size per page. Example: 10.</summary>
    public int PageSize { get; set; }

    /// <summary>Rows across all pages. Example: 42.</summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Ceiling division so a partial last page still counts.
    /// Example: 11 rows / 10 per page = 2. I keep it computed
    /// so callers cannot store a stale count.
    /// </summary>
    public int TotalPages => (TotalCount + PageSize - 1) / PageSize;

    #endregion

    #region Constructors

    /// <summary>
    /// Tasks: snapshot one page.
    /// Called From: service paging helpers.
    /// </summary>
    /// <param name="items">Data type List-T, the slice. Example: 10 rows.</param>
    /// <param name="page">Data type int, 1-based. Example: 2.</param>
    /// <param name="pageSize">Data type int. Example: 10.</param>
    /// <param name="totalCount">Data type int, grand total. Example: 42.</param>
    public PagedResult(List<T> items, int page, int pageSize, int totalCount)
    {
        Items = items;
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    #endregion
}
