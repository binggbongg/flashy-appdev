using FlashyWorkbench.Core.DTOs.Common;
using Xunit;

namespace FlashyWorkbench.Tests.Unit;

public sealed class PagedResultTests
{
    [Theory]
    [InlineData(0, 25, 1)]
    [InlineData(1, 25, 1)]
    [InlineData(25, 25, 1)]
    [InlineData(26, 25, 2)]
    [InlineData(100, 25, 4)]
    [InlineData(123, 25, 5)]
    public void TotalPages_ReturnsExpectedValue(
        int totalCount,
        int pageSize,
        int expectedPages)
    {
        var result = new PagedResult<int>
        {
            TotalCount = totalCount,
            PageSize = pageSize
        };

        Assert.Equal(
            expectedPages,
            result.TotalPages);
    }

    [Fact]
    public void FirstPage_HasNoPreviousPage()
    {
        var result = new PagedResult<int>
        {
            TotalCount = 50,
            PageNumber = 1,
            PageSize = 25
        };

        Assert.False(result.HasPreviousPage);
        Assert.True(result.HasNextPage);
    }

    [Fact]
    public void LastPage_HasNoNextPage()
    {
        var result = new PagedResult<int>
        {
            TotalCount = 50,
            PageNumber = 2,
            PageSize = 25
        };

        Assert.True(result.HasPreviousPage);
        Assert.False(result.HasNextPage);
    }

    [Fact]
    public void ItemNumbers_ReturnCorrectRange()
    {
        var result = new PagedResult<int>
        {
            Items = new[] { 26, 27, 28 },

            TotalCount = 28,
            PageNumber = 2,
            PageSize = 25
        };

        Assert.Equal(26, result.FirstItemNumber);
        Assert.Equal(28, result.LastItemNumber);
    }

    [Fact]
    public void EmptyResult_ReturnsZeroItemNumbers()
    {
        var result = new PagedResult<int>();

        Assert.Equal(0, result.FirstItemNumber);
        Assert.Equal(0, result.LastItemNumber);

        Assert.False(result.HasNextPage);
        Assert.False(result.HasPreviousPage);
    }
}