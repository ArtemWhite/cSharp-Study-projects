using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Models.Sections;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class Lab1UnitTests
{
    [Fact]
    public void TestRouteWithAccelerationAndRegularPath_ShouldReturnSuccess()
    {
        var train = new Train(mass: 1000, maxForce: 1000, precision: 9e-1);
        var route = new Route(maxFinalSpeed: 50);

        route.AddSegment(new ForceMagneticSegment(length: 100, force: 500));
        route.AddSegment(new RegularMagneticSegment(length: 200));

        RoutePassResult result = route.Pass(train);

        Assert.True(result.IsSuccess);
        Assert.True(result.TotalTime > 0);
    }

    [Fact]
    public void TestRouteWithAccelerationAndRegularPath_ShouldReturnFailure()
    {
        var train = new Train(mass: 1000, maxForce: 1000, precision: 9e-1);
        var route = new Route(maxFinalSpeed: 5);

        route.AddSegment(new ForceMagneticSegment(length: 100, force: 500));
        route.AddSegment(new RegularMagneticSegment(length: 200));

        RoutePassResult result = route.Pass(train);

        Assert.False(result.IsSuccess);
        Assert.True(result.TotalTime > 0);
    }

    [Fact]
    public void TestRouteWithAccelerationStationAndRegularPath_ShouldReturnSuccess()
    {
        var train = new Train(mass: 1000, maxForce: 1000, precision: 9e-1);
        var route = new Route(maxFinalSpeed: 30);

        route.AddSegment(new ForceMagneticSegment(length: 100, force: 300));

        route.AddSegment(new RegularMagneticSegment(length: 150));

        route.AddSegment(new StationSegment(
            length: 50,
            maxAllowedSpeed: 8,
            boardingTime: 5,
            moduleForce: 200));

        route.AddSegment(new RegularMagneticSegment(length: 100));

        RoutePassResult result = route.Pass(train);

        Assert.True(result.IsSuccess);
        Assert.True(result.TotalTime > 0);
    }

    [Fact]
    public void TestRouteWithAccelerationStationAndRegularPath_ShouldReturnFailure()
    {
        var train = new Train(mass: 1000, maxForce: 1000, precision: 9e-1);
        var route = new Route(maxFinalSpeed: 20);

        route.AddSegment(new ForceMagneticSegment(length: 100, force: 1000));
        route.AddSegment(new StationSegment(
            length: 100,
            maxAllowedSpeed: 14,
            boardingTime: 20,
            moduleForce: 200));

        route.AddSegment(new RegularMagneticSegment(length: 300));

        RoutePassResult result = route.Pass(train);

        Assert.False(result.IsSuccess);
        Assert.True(result.TotalTime > 0);
    }

    [Fact]
    public void TestRouteWithAccelerationStationAndRegularPathAndForcePath_ShouldReturnFailure()
    {
        var train = new Train(mass: 1000, maxForce: 1000, precision: 9e-1);
        var route = new Route(maxFinalSpeed: 14);

        route.AddSegment(new ForceMagneticSegment(length: 100, force: 1000));
        route.AddSegment(new RegularMagneticSegment(length: 150));
        route.AddSegment(new StationSegment(
            length: 100,
            maxAllowedSpeed: 15,
            boardingTime: 20,
            moduleForce: 200));

        route.AddSegment(new RegularMagneticSegment(length: 300));

        RoutePassResult result = route.Pass(train);

        Assert.False(result.IsSuccess);
        Assert.True(result.TotalTime > 0);
    }

    [Fact]
    public void TestRouteWithAccelerationStationAndRegularPathAndPluseMinuceForcePath_ShouldReturnSuccess()
    {
        var train = new Train(mass: 1000, maxForce: 1000, precision: 9e-1);
        var route = new Route(maxFinalSpeed: 15);

        route.AddSegment(new ForceMagneticSegment(length: 100, force: 1000));
        route.AddSegment(new RegularMagneticSegment(length: 150));
        route.AddSegment(new ForceMagneticSegment(length: 100, force: -500));
        route.AddSegment(new StationSegment(
            length: 100,
            maxAllowedSpeed: 14,
            boardingTime: 20,
            moduleForce: 200));

        route.AddSegment(new RegularMagneticSegment(length: 1000));
        route.AddSegment(new ForceMagneticSegment(length: 100, force: 1000));
        route.AddSegment(new RegularMagneticSegment(length: 150));
        route.AddSegment(new ForceMagneticSegment(length: 100, force: -400));

        RoutePassResult result = route.Pass(train);

        Assert.True(result.IsSuccess);
        Assert.True(result.TotalTime > 0);
    }

    [Fact]
    public void TestRouteWithAccelerationRegularPath_ShouldReturnFailure()
    {
        var train = new Train(mass: 50, maxForce: 100, precision: 9e-1);
        var route = new Route(maxFinalSpeed: 10);

        route.AddSegment(new RegularMagneticSegment(length: 100));

        RoutePassResult result = route.Pass(train);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void TestRouteWithAccelerationForcePathPlusMinus_ShouldReturnFailure()
    {
        var train = new Train(mass: 50, maxForce: 100, precision: 9e-1);
        var route = new Route(maxFinalSpeed: 10);

        route.AddSegment(new ForceMagneticSegment(length: 100, force: 500));
        route.AddSegment(new ForceMagneticSegment(length: 100, force: -1000));

        RoutePassResult result = route.Pass(train);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void TryApplyForce_WithinLimit_ShouldReturnTrue()
    {
        var train = new Train(1000, 500, 9e-1);
        bool result = train.TryApplyForce(300);
        Assert.True(result);
        Assert.Equal(0.3, train.Acceleration);
    }

    [Fact]
    public void TryApplyForce_ExceedsLimit_ShouldReturnFalse()
    {
        var train = new Train(1000, 500, 0.1);
        bool result = train.TryApplyForce(600);
        Assert.False(result);
        Assert.Equal(0, train.Acceleration);
    }

    [Fact]
    public void CalculatePassageTime_ZeroDistance_ShouldReturnSuccess()
    {
        var train = new Train(1000, 500, 9e-1);
        train.SetSpeed(10);
        PassageTimeResult result = train.CalculatePassageTime(0);
        Assert.True(result.Success);
        Assert.Equal(0, result.Time);
    }

    [Fact]
    public void CalculatePassageTime_ZeroSpeedZeroAcceleration_ShouldReturnFailure()
    {
        var train = new Train(1000, 500, 9e-1);
        PassageTimeResult result = train.CalculatePassageTime(100);
        Assert.False(result.Success);
    }

    [Fact]
    public void CalculatePassageTime_NegativeAcceleration_ShouldBrake()
    {
        var train = new Train(1000, 500, 9e-1);
        train.SetSpeed(20);
        train.TryApplyForce(-200);
        PassageTimeResult result = train.CalculatePassageTime(50);
        Assert.True(result.Success);
    }

    [Fact]
    public void RegularSegment_WithInitialSpeed_ShouldPass()
    {
        var train = new Train(1000, 500, 9e-1);
        train.SetSpeed(10);
        var segment = new RegularMagneticSegment(length: 100);

        SegmentPassResult result = segment.Pass(train, 10);
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void RegularSegment_ZeroSpeed_ShouldFail()
    {
        var train = new Train(1000, 500, 9e-1);
        var segment = new RegularMagneticSegment(length: 100);

        SegmentPassResult result = segment.Pass(train, 0);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void ForceSegment_ValidForce_ShouldPass()
    {
        var train = new Train(1000, 500, 9e-1);
        var segment = new ForceMagneticSegment(100, 300);

        SegmentPassResult result = segment.Pass(train, 0);
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void ForceSegment_ForceExceedsLimit_ShouldFail()
    {
        var train = new Train(1000, 500, 9e-1);
        var segment = new ForceMagneticSegment(100, 600);

        SegmentPassResult result = segment.Pass(train, 0);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void StationSegment_SpeedWithinLimit_ShouldPass()
    {
        var train = new Train(1000, 500, 9e-1);
        var segment = new StationSegment(50, 15, 10, 200);

        SegmentPassResult result = segment.Pass(train, 10);
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void StationSegment_SpeedExceedsLimit_ShouldFail()
    {
        var train = new Train(1000, 500, 9e-1);
        var segment = new StationSegment(50, 5, 10, 200);

        SegmentPassResult result = segment.Pass(train, 10);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public void VerySmallPrecision_ShouldWork()
    {
        var train = new Train(1000, 500, 1e-3);
        var segment = new ForceMagneticSegment(10, 100);
        SegmentPassResult result = segment.Pass(train, 0);
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void VeryLongDistance_ShouldWork()
    {
        var train = new Train(1000, 500, 9e-1);
        train.SetSpeed(10);
        var segment = new RegularMagneticSegment(10000);
        SegmentPassResult result = segment.Pass(train, 10);
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Acceleration_ShouldAffectSpeedCorrectly()
    {
        var train = new Train(1000, 500, 9e-1);
        train.TryApplyForce(500);

        var segment = new ForceMagneticSegment(100, 300);
        SegmentPassResult result = segment.Pass(train, 0);

        Assert.True(result.ExitSpeed > 0);
    }
}