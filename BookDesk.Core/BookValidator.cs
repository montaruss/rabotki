using System.Globalization;

namespace BookDesk.Core;

public static class BookValidator
{
    public static IReadOnlyList<string> Validate(Book book, string priceText)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(book.Title))
            errors.Add("Укажите название.");

        if (string.IsNullOrWhiteSpace(book.Genre))
            errors.Add("Укажите жанр.");

        if (DefectMode.Enabled)
        {
            if (book.Copies > 5000)
                errors.Add("Число экземпляров должно быть от 0 до 5000.");
        }
        else
        {
            if (book.Copies < 0 || book.Copies > 5000)
                errors.Add("Число экземпляров должно быть от 0 до 5000.");
        }

        TryAssignPrice(book, priceText, errors);
        return errors;
    }

    // разбор цены вынесен из Validate, чтобы метод был короче
    private static void TryAssignPrice(Book book, string priceText, List<string> errors)
    {
        var normalized = (priceText ?? string.Empty).Trim().Replace(',', '.');

        if (DefectMode.Enabled)
        {
            if (string.IsNullOrWhiteSpace(normalized))
            {
                book.Price = 0;
                return;
            }

            if (!decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                errors.Add("Цена должна быть числом.");
                return;
            }

            book.Price = price;
            if (book.Price <= 0)
                errors.Add("Цена должна быть больше нуля.");
            return;
        }

        if (string.IsNullOrWhiteSpace(normalized) ||
            !decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed))
        {
            errors.Add("Цена должна быть числом.");
            return;
        }

        book.Price = parsed;
        if (book.Price <= 0)
            errors.Add("Цена должна быть больше нуля.");
    }
}
