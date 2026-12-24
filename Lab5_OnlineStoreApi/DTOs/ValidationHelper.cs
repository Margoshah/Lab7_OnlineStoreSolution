using System.ComponentModel.DataAnnotations;

namespace Lab5_OnlineStoreApi.DTOs;

public static class ValidationHelper
{
    public static Dictionary<string, string[]> Validate<T>(T model)
    {
        var errors = new Dictionary<string, string[]>();
        if (model is null)
        {
            errors["body"] = new[] { "Тело запроса не может быть пустым." };
            return errors;
        }

        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        if (!Validator.TryValidateObject(model, context, results, validateAllProperties: true))
        {
            foreach (var group in results
                .SelectMany(r => (r.MemberNames.Any() ? r.MemberNames : new[] { "general" })
                    .Select(m => new { Member = m, Message = r.ErrorMessage ?? "Ошибка валидации" }))
                .GroupBy(x => x.Member))
            {
                errors[group.Key] = group.Select(x => x.Message).ToArray();
            }
        }

        return errors;
    }
}
