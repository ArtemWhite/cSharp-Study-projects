namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public class RoutePassResult
{
    public bool IsSuccess { get; }

    public double TotalTime { get; }

    private RoutePassResult(bool isSuccess, double totalTime)
    {
        IsSuccess = isSuccess;
        TotalTime = totalTime;
    }

    /// <summary>
    /// Создает успешный результат прохождения маршрута
    /// </summary>
    /// <param name="totalTime">Общее время прохождения маршрута</param>
    /// <returns>Успешный результат RoutePassResult</returns>
    /// <remarks>
    /// Статический метод используется для улучшения читаемости кода.
    /// ЧТО ДЕЛАЕТ:
    /// - Создает результат успешного прохождения всего маршрута
    /// - Используется в Route. Pass() при успешном завершении
    /// ПОЧЕМУ ЛУЧШЕ, ЧЕМ КОНСТРУКТОР:
    /// - Success(150) читается как "успех за 150 секунд"
    /// - new RoutePassResult(true, 150) менее очевиден
    /// - Единый стиль со всеми результатами в проекте
    /// - Защита от ошибок: нельзя перепутать параметры
    /// Без статики код был бы более многословным и менее понятным.
    /// </remarks>
    public static RoutePassResult Success(double totalTime)
    {
        return new RoutePassResult(true, totalTime);
    }

    /// <summary>
    /// Создает провальный результат прохождения маршрута
    /// </summary>
    /// <param name="totalTime">Общее время прохождения маршрута</param>
    /// <returns>Провальный результат RoutePassResult</returns>
    /// <remarks>
    /// То же самое описание, что у Success
    /// </remarks>
    public static RoutePassResult Failure(double totalTime)
    {
        return new RoutePassResult(false, totalTime);
    }
}