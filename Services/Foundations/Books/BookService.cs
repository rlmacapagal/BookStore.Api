using System.Linq;
using BookStore.Api.Brokers.Storages;
using BookStore.Api.Models.Foundations.Books;


namespace BookStore.Api.Services.Foundations.Books
{
    public partial class BookService : IBookService
    {
        private readonly IStorageBroker storageBroker;

        public BookService(IStorageBroker storageBroker) => 
            this.storageBroker = storageBroker;

        public ValueTask<Book> AddBookAsync(Book book) =>
            this.storageBroker.InsertBookAsync(book);
	

        public IQueryable<Book> RetrieveAllBooks() =>   
            this.storageBroker.SelectAllBooks();
	}
}
