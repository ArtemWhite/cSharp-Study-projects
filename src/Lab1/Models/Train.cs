using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Train
{
    public double Mass { get; }

    public double Speed { get; private set; }

    public double Acceleration { get; private set; }

    public double MaxForce { get; }

    public double Precision { get; }

    public Train(double mass, double maxForce, double precision)
    {
        if (mass <= 0)
            throw new ArgumentException("Mass is should be positive", nameof(mass));

        if (maxForce <= 0)
            throw new ArgumentException("Max force is should be positive", nameof(maxForce));

        if (precision <= 0)
            throw new ArgumentException("Precision is should be positive", nameof(precision));

        Mass = mass;
        Precision = precision;
        MaxForce = maxForce;
        Acceleration = 0;
        Speed = 0;
    }

    public bool TryApplyForce(double force)
    {
        if (Math.Abs(force) > MaxForce)
            return false;

        Acceleration = force / Mass;
        return true;
    }

    public PassageTimeResult CalculatePassageTime(double distance)
    {
        if (distance == 0.0)
            return PassageTimeResult.Successful(0);

        if (distance < 0)
            return PassageTimeResult.Failed(0);

        double totalTime = 0;
        double remainingDistance = distance;
        double currentSpeed = Speed;

        while (remainingDistance > 0)
        {
            if (Acceleration == 0 && currentSpeed == 0)
                return PassageTimeResult.Failed(totalTime);

            double newSpeed = currentSpeed + (Acceleration * Precision);

            if (newSpeed < 0)
                return PassageTimeResult.Failed(totalTime);

            double coveredDistance = newSpeed * Precision;

            if (coveredDistance > remainingDistance)
            {
                double partialTime = remainingDistance / newSpeed;
                totalTime += partialTime;
                currentSpeed = newSpeed;
                break;
            }

            remainingDistance -= coveredDistance;
            totalTime += Precision;
            currentSpeed = newSpeed;
        }

        Speed = currentSpeed;
        return PassageTimeResult.Successful(totalTime);
    }

    public void ResetAcceleration()
    {
        Acceleration = 0;
    }

    public void SetSpeed(double speed)
    {
        Speed = speed;
    }
}