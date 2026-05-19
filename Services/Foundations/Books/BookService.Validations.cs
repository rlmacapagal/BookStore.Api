using System.Data;
using BookStore.Api.Models.Foundations.Books;
using BookStore.Api.Models.Foundations.Books.Exceptions;

namespace BookStore.Api.Services.Foundations.Books
{
    public partial class BookService
    {
        private void ValidateBookOnAdd(Book book)
        {
            ValidateBookIsNotNull(book);
            Validate(
                (Rule: IsInvalid(book.Id), Parameter: nameof(Book.Id)),
                (Rule: IsInvalid(book.Title), Parameter: nameof(Book.Title)),
                (Rule: IsInvalid(book.Author), Parameter: nameof(Book.Author)),
                (Rule: IsInvalidPrice(book.Price), Parameter: nameof(Book.Price))
            );
        }

        private static void ValidateBookIsNotNull(Book book)
        {
            if (book == null)
            {
                throw new NullBookException();
            }
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required."
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required."
        };

        private static dynamic IsInvalidPrice(decimal price) => new
        {
            Condition = price <= 0,
            Message = "Price must be greater than zero."
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidBookException = new InvalidBookException();
            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidBookException.UpsertDataList(
                        key: parameter,
                        ValueTask: rule.Message
						);
                }
            }
          invalidBookException.ThrowIfContainsErrors();
		}

	}
}
