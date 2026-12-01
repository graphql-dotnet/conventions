using System.Collections.Generic;

namespace GraphQL.Conventions.Tests.Server.Data.Repositories
{
    public interface IAuthorRepository
    {
        public int AddAuthor(AuthorDto author);

        public AuthorDto GetAuthorById(int id);

        public IEnumerable<AuthorDto> GetAuthorsByIds(List<int> ids);

        public IEnumerable<AuthorDto> SearchForAuthorsByLastName(string searchString);
    }
}
