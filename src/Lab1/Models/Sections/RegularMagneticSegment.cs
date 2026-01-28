using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Sections;

public class RegularMagneticSegment : Segment
{
    public RegularMagneticSegment(double length) : base(length) { }

    public override SegmentPassResult Pass(Train train, double currentSpeed)
    {
        if (Length == 0)
            return SegmentPassResult.Success(0, currentSpeed);

        train.SetSpeed(currentSpeed);

        PassageTimeResult passageResult = train.CalculatePassageTime(Length);

        bool canPass = passageResult.Success;
        double timeRequired = passageResult.Time;

        if (!canPass)
        {
            return SegmentPassResult.Failure(timeRequired);
        }

        return SegmentPassResult.Success(timeRequired, train.Speed);
    }
}