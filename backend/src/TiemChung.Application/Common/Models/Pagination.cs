using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace TiemChung.Application.Common.Models;

/// <summary>Tham số phân trang + tìm kiếm chung cho các API danh sách.</summary>
public class BaseQuery
{
    [Range(1, int.MaxValue)]
    public int CurrentPage { get; set; } = 1;

    [Range(1, 100)]
    public int PerPage { get; set; } = 15;

    /// <summary>Từ khóa tìm kiếm.</summary>
    [MaxLength(256)]
    public string? Filter { get; set; }

    public int Skip => (CurrentPage - 1) * PerPage;
}

public class BasePaginationResponse<T>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public List<T> Data { get; set; } = [];

    public static BasePaginationResponse<T> Create(List<T> data, int totalCount, int currentPage, int perPage) => new()
    {
        Data = data,
        TotalCount = totalCount,
        PageNumber = currentPage,
        PageSize = perPage,
        TotalPages = (int)Math.Ceiling(totalCount / (double)Math.Max(1, perPage)),
    };
}

public static class PaginationExtensions
{
    /// <summary>Đếm tổng + lấy 1 trang. Truy vấn phải đã được sắp xếp.</summary>
    public static async Task<BasePaginationResponse<T>> ToPageAsync<T>(
        this IQueryable<T> query, BaseQuery page, CancellationToken ct = default)
    {
        var total = await query.CountAsync(ct);
        var items = await query.Skip(page.Skip).Take(page.PerPage).ToListAsync(ct);
        return BasePaginationResponse<T>.Create(items, total, page.CurrentPage, page.PerPage);
    }
}
