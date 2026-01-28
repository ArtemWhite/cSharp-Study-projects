namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public class SegmentPassResult
{
    public bool IsSuccess { get; }

    public double TimeSpent { get; }

    public double ExitSpeed { get; }

    private SegmentPassResult(bool isSuccess, double timeSpent, double exitSpeed)
    {
        IsSuccess = isSuccess;
        TimeSpent = timeSpent;
        ExitSpeed = exitSpeed;
    }

    /// <summary>
    /// Создает успешный результат прохождения сегмента
    /// </summary>
    /// <param name="timeSpent">Затраченное время</param>
    /// <param name="exitSpeed">Скорость на выходе</param>
    /// <returns>Успешный результат</returns>
    /// <remarks>
    /// Статический метод используется для улучшения читаемости кода.
    /// ЧТО ДЕЛАЕТ:
    /// - Создает объект SegmentPassResult с флагом успеха
    /// - Упрощает создание результатов в коде
    /// ПОЧЕМУ ЛУЧШЕ ЧЕМ КОНСТРУКТОР:
    /// - Код становится понятнее: Success(10, 5) читается как "успех за 10 секунд со скоростью 5"
    /// - Конструктор new SegmentPassResult(true, 10, 5) менее очевиден
    /// - Защита от ошибок: не перепутаешь порядок параметров
    /// - Единообразие имен: Success/Failure вместо true/false
    /// Без статики пришлось бы писать менее понятный код.
    /// </remarks>
    public static SegmentPassResult Success(double timeSpent, double exitSpeed)
    {
        return new SegmentPassResult(true, timeSpent, exitSpeed);
    }

    /// <summary>
    /// Создает провальный результат прохождения сегмента
    /// </summary>
    /// <param name="timeSpent">Затраченное время</param>
    /// <returns>Провальный результат</returns>
    /// <remarks>
    /// - Тоже самое описание, что у Success
    /// </remarks>
    public static SegmentPassResult Failure(double timeSpent)
    {
        return new SegmentPassResult(false, timeSpent, 0);
    }
}