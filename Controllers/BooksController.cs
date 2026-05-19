using System.Linq;
using System.Threading.Tasks;
using BookStore.Api.Models.Foundations.Books;
using BookStore.Api.Models.Foundations.Books.Exceptions;
using BookStore.Api.Services.Foundations.Books;
using Microsoft.AspNetCore.Mvc;
using RESTFulSense.Controllers;

namespace BookStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
	public class BooksController : RESTFulController
    {
        private readonly IBookService bookService;

        public BooksController(IBookService bookService) =>
            this.bookService = bookService;

        [HttpPost]
        public async ValueTask<ActionResult<Book>> PostBookAsync(Book book)
        {
            try
            {
                Book addedBook = await this.bookService.AddBookAsync(book);
                return Created(addedBook);
            }
            catch (BookValidationException bookValidationException)
            {
                return BadRequest(bookValidationException.InnerException);
            }
            catch (BookDependencyValidationException bookDependencyValidationException)
            when (bookDependencyValidationException.InnerException is InvalidBookReferenceException)
            {
                return FailedDependency(bookDependencyValidationException.InnerException);
            }
            catch (BookDependencyValidationException bookDependencyValidationException)
            when(bookDependencyValidationException.InnerException is AlreadyExistsBookException)
            {
                return Conflict(bookDependencyValidationException.InnerException);
				
            }
            catch (BookDependencyException bookDependencyException)
            {
                return InternalServerError(bookDependencyException);
            }
            catch (BookServiceException bookServiceException)
            {
                return InternalServerError(bookServiceException);
			}
		}

        [HttpGet]
        public ActionResult<IQueryable<Book>> GetAllBooks()
        {
            try
            {
                IQueryable<Book> retrievedBooks = this.bookService.RetrieveAllBooks();
                return Ok(retrievedBooks);
            }
            catch (BookDependencyException bookDependencyException)
            {
                return InternalServerError(bookDependencyException);
            }
            catch (BookServiceException bookServiceException)
            {
                return InternalServerError(bookServiceException);
            }
        }
	}
}
