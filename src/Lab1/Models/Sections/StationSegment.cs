using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Sections;

public class StationSegment : Segment
{
    public double MaxAllowedSpeed { get; }

    public double BoardingTime { get; }

    public double ModuleForce { get; }

    public StationSegment(double length, double maxAllowedSpeed, double boardingTime, double moduleForce) : base(length)
    {
        MaxAllowedSpeed = maxAllowedSpeed;
        BoardingTime = boardingTime;
        ModuleForce = moduleForce;
    }

    public override SegmentPassResult Pass(Train train, double currentSpeed)
    {
        if (currentSpeed > MaxAllowedSpeed)
        {
            return SegmentPassResult.Failure(0);
        }

        double brakingTime = CalculateBrakingTime(train, currentSpeed);

        double totalTime = brakingTime + BoardingTime;

        double accelerationTime = CalculateAccelerationTime(train, currentSpeed);
        totalTime += accelerationTime;

        return SegmentPassResult.Success(totalTime, currentSpeed);
    }

    private double CalculateBrakingTime(Train train, double currentSpeed)
    {
        double timeSpentBraking = 0;
        double speed = currentSpeed;

        train.TryApplyForce(-ModuleForce);

        while (speed > 0)
        {
            double newSpeed = speed + (train.Acceleration * train.Precision);

            if (newSpeed <= 0)
            {
                timeSpentBraking += speed / Math.Abs(train.Acceleration);
                break;
            }

            timeSpentBraking += train.Precision;
            speed = newSpeed;
        }

        train.ResetAcceleration();
        return timeSpentBraking;
    }

    private double CalculateAccelerationTime(Train train, double targetSpeed)
    {
        double timeSpentAccelerating = 0;
        double currentSpeed = 0;

        train.TryApplyForce(ModuleForce);

        while (currentSpeed < targetSpeed)
        {
            double newSpeed = currentSpeed + (train.Acceleration * train.Precision);

            if (newSpeed >= targetSpeed)
            {
                timeSpentAccelerating += (targetSpeed - currentSpeed) / train.Acceleration;
                break;
            }

            timeSpentAccelerating += train.Precision;
            currentSpeed = newSpeed;
        }

        train.ResetAcceleration();
        return timeSpentAccelerating;
    }
}