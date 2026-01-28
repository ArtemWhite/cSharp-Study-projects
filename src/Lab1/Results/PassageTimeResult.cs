namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public class PassageTimeResult
{
    public bool Success { get; }

    public double Time { get; }

    public PassageTimeResult(bool success, double time)
    {
        Success = success;
        Time = time;
    }

    /// <summary>
    /// Создает успешный результат расчета времени прохождения
    /// </summary>
    /// <param name="time">Затраченное время</param>
    /// <returns>Успешный результат PassageTimeResult</returns>
    /// <remarks>
    /// Статический метод используется для упрощения создания объектов.
    /// ЧТО ДЕЛАЕТ:
    /// - Создает результат с флагом успешного прохождения
    /// - Используется в Train.CalculatePassageTime()
    /// ПОЧЕМУ ЛУЧШЕ ЧЕМ КОНСТРУКТОР:
    /// - Successful(5) читается понятнее чем new PassageTimeResult(true, 5)
    /// - Код становится короче и выразительнее
    /// - Защита от ошибок: не перепутаешь порядок параметров
    /// - Единый стиль с другими результатами (SegmentPassResult, RoutePassResult)
    /// Без статики код был бы менее читаемым и более многословным.
    /// </remarks>
    public static PassageTimeResult Successful(double time)
    {
        return new PassageTimeResult(true, time);
    }

    /// <summary>
    /// Создает провальный результат расчета времени прохождения
    /// </summary>
    /// <param name="time">Затраченное время</param>
    /// <returns>Провильный результат PassageTimeResult</returns>
    /// <remarks>
    /// Тоже самое описание, что у Seccess
    /// </remarks>
    public static PassageTimeResult Failed(double time)
    {
        return new PassageTimeResult(false, time);
    }
}