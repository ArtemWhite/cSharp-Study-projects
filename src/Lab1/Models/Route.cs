using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Route
{
    public IList<ISegment> Segments { get; private set; } = new List<ISegment>();

    public double MaxFinalSpeed { get; }

    public Route(double maxFinalSpeed)
    {
        MaxFinalSpeed = maxFinalSpeed;
    }

    public void AddSegment(ISegment segment)
    {
        Segments.Add(segment);
    }

    public RoutePassResult Pass(Train train)
    {
        double totalTime = 0;
        double currentSpeed = train.Speed;

        foreach (ISegment segment in Segments)
        {
            SegmentPassResult segmentResult = segment.Pass(train, currentSpeed);
            totalTime += segmentResult.TimeSpent;
            currentSpeed = segmentResult.ExitSpeed;

            if (!segmentResult.IsSuccess)
            {
                return RoutePassResult.Failure(totalTime);
            }
        }

        if (currentSpeed > MaxFinalSpeed)
        {
            return RoutePassResult.Failure(totalTime);
        }

        return RoutePassResult.Success(totalTime);
    }
}