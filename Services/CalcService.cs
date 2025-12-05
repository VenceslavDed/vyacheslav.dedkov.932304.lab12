namespace lab12.Services;
public class CalcService
{
    public string calc(int firstValue, string operation, int secondValue, bool onlyResult)
    {
        var result = calc(firstValue, operation, secondValue);
        if (onlyResult)
        {
            var parts = result.Split('=');
            return parts.Length > 1 ? parts[1].Trim() : result;
        }
        return result;
    }

    public string calc(int firstValue, string operation, int secondValue)
    {
        switch (operation)
        {
            case "+": return $"{firstValue} + {secondValue} = " + (firstValue + secondValue);
            case "-": return $"{firstValue} - {secondValue} = " + (firstValue - secondValue);
            case "*": return $"{firstValue} * {secondValue} = " + (firstValue * secondValue);
            case "/": return _checkDivisionByZero(firstValue, secondValue);
        }
        return "";
    }
	
    private string _checkDivisionByZero(int firstValue, int secondValue)
    {
        if (secondValue == 0) return "Can not divide by zero";
        return $"{firstValue} / {secondValue} = " + (firstValue / secondValue);
    }
}
