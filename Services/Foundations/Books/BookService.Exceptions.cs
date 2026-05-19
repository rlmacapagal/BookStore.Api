using BookStore.Api.Models.Foundations.Books;
using BookStore.Api.Models.Foundations.Books.Exceptions;

namespace BookStore.Api.Services.Foundations.Books
{
    public partial class BookService
    {
        private delegate ValueTask<Book> ReturningBookFunction();

        private async ValueTask<Book> TryCatch(ReturningBookFunction returningBookFunction)
        {
            try
            {
                return await returningBookFunction();
            }
            catch (NullBookException nullBookException)
            {
                throw CreateAndLogValidationException(nullBookException);
            }
            catch (InvalidBookException invalidBookException)
            {
                throw CreateAndLogValidationException(invalidBookException);
            }
            catch (Exception exception)
            {
                var failedBookServiceException = new FailedBookServiceException(exception);

                throw CreateAndLogServiceException(failedBookServiceException);
            }
        }

        private BookValidationException CreateAndLogValidationException(Exception exception)
        {
            var bookValidationException = new BookValidationException(exception);
			// Log the exception here (e.g., using a logging framework)
			//this.loggingBroker.LogError(bookValidationException);
            Console.WriteLine("Created a validation exception: " + bookValidationException.Message);
			return bookValidationException;
        }
        private BookServiceException CreateAndLogServiceException(Exception exception)
        {
            var bookServiceException = new BookServiceException(exception);
            // Log the exception here (e.g., using a logging framework)
          //this.loggingBroker.LogError(bookServiceException);
          Console.WriteLine("Created a service exception: " + bookServiceException.Message);

			return bookServiceException;
        }
    }
}
