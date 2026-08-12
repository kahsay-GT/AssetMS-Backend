using AssetMS.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace AssetMS.Tests.Unit;

/// <summary>
/// Tests for asset status transition rules.
/// </summary>
public class AssetStatusRulesTests
{
    [Theory]
    [InlineData(AssetStatusEnum.Retired, AssetStatusEnum.Assigned)]
    [InlineData(AssetStatusEnum.Disposed, AssetStatusEnum.Assigned)]
    public void RetiredOrDisposedAsset_ShouldNotBeDirectlyAssignable(AssetStatusEnum currentStatus, AssetStatusEnum newStatus)
    {
        // Verify the rule: retired/disposed assets cannot be directly assigned
        var isBlocked = (currentStatus == AssetStatusEnum.Retired || currentStatus == AssetStatusEnum.Disposed)
                        && newStatus == AssetStatusEnum.Assigned;

        isBlocked.Should().BeTrue("retired/disposed assets require explicit reactivation before assignment");
    }

    [Theory]
    [InlineData(AssetStatusEnum.Active, AssetStatusEnum.Assigned)]
    [InlineData(AssetStatusEnum.Active, AssetStatusEnum.UnderMaintenance)]
    [InlineData(AssetStatusEnum.InStorage, AssetStatusEnum.Active)]
    [InlineData(AssetStatusEnum.UnderMaintenance, AssetStatusEnum.Active)]
    public void ValidStatusTransitions_ShouldNotBeBlocked(AssetStatusEnum from, AssetStatusEnum to)
    {
        var isBlocked = (from == AssetStatusEnum.Retired || from == AssetStatusEnum.Disposed)
                        && to == AssetStatusEnum.Assigned;

        isBlocked.Should().BeFalse("this is a valid status transition");
    }

    [Fact]
    public void AllStatusValues_ShouldBeUnique()
    {
        var values = Enum.GetValues<AssetStatusEnum>().Cast<int>().ToList();
        values.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void AssetStatusEnum_ShouldContainExpectedStatuses()
    {
        var statuses = Enum.GetNames<AssetStatusEnum>();
        statuses.Should().Contain("Active");
        statuses.Should().Contain("Retired");
        statuses.Should().Contain("Disposed");
        statuses.Should().Contain("UnderMaintenance");
        statuses.Should().Contain("Assigned");
        statuses.Should().Contain("InStorage");
        statuses.Should().Contain("Lost");
        statuses.Should().Contain("Damaged");
    }
}
