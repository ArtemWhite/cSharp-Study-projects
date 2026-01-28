using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Sections;

public class ForceMagneticSegment : Segment
{
    public double Force { get; }

    public ForceMagneticSegment(double length, double force) : base(length)
    {
        Force = force;
    }

    public override SegmentPassResult Pass(Train train, double currentSpeed)
    {
        if (Length == 0)
        {
            return SegmentPassResult.Success(0, currentSpeed);
        }

        bool forceApplied = train.TryApplyForce(Force);
        if (!forceApplied)
        {
            return SegmentPassResult.Failure(0);
        }

        train.SetSpeed(currentSpeed);

        PassageTimeResult passageResult = train.CalculatePassageTime(Length);
        bool canPass = passageResult.Success;
        double timeSpent = passageResult.Time;

        train.ResetAcceleration();

        if (!canPass)
        {
            return SegmentPassResult.Failure(timeSpent);
        }

        return SegmentPassResult.Success(timeSpent, train.Speed);
    }
}