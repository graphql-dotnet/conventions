using System.Collections.Generic;

namespace GraphQL.Conventions.Tests.Server.Data.Repositories
{
    public interface IBookRepository
    {
        public int AddBook(BookDto book);

        public BookDto GetBookById(int id);

        public IEnumerable<BookDto> GetBooksByIds(List<int> ids);

        public IEnumerable<BookDto> SearchForBooksByTitle(string searchString);
    }
}
