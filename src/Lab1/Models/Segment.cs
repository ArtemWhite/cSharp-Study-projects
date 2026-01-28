using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public abstract class Segment : ISegment
{
    public double Length { get; }

    protected Segment(double length)
    {
        Length = length;
    }

    public abstract SegmentPassResult Pass(Train train, double currentSpeed);
}