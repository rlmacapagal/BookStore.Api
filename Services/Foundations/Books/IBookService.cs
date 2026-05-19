using System.Linq;
using System.Threading.Tasks;
using BookStore.Api.Models.Foundations.Books;

namespace BookStore.Api.Services.Foundations.Books
{
    public interface IBookService
    {
        ValueTask<Book> AddBookAsync(Book book);
        IQueryable<Book> RetrieveAllBooks();
	}
}
