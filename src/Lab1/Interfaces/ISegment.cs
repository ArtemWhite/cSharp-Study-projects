using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Interfaces;

public interface ISegment
{
    SegmentPassResult Pass(Train train, double currentSpeed);
}