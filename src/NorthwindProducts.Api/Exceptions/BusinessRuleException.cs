namespace NorthwindProducts.Api.Exceptions;

// 違反商業規則時拋出，例如指定的分類不存在
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}