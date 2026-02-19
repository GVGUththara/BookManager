using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using book_manager_backend.Models;

namespace book_manager_backend.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        // In-memory list
        private static List<Book> books = new List<Book>
        {
            new Book
            {
                Id = 1,
                Title = "Clean Code",
                Author = "Robert C. Martin",
                ISBN = "9780132350884",
                PublicationDate = new DateOnly(2008, 8, 1)
            },
            new Book
            {
                Id = 2,
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt",
                ISBN = "9780201616224",
                PublicationDate = new DateOnly(1999, 10, 30)
            },
            new Book
            {
                Id = 3,
                Title = "Design Patterns",
                Author = "Erich Gamma",
                ISBN = "9780201633610",
                PublicationDate = new DateOnly(1994, 10, 31)
            },
            new Book
            {
                Id = 4,
                Title = "Refactoring",
                Author = "Martin Fowler",
                ISBN = "9780201485677",
                PublicationDate = new DateOnly(1999, 7, 8)
            },
            new Book
            {
                Id = 5,
                Title = "Domain-Driven Design",
                Author = "Eric Evans",
                ISBN = "9780321125217",
                PublicationDate = new DateOnly(2003, 8, 30)
            },
            new Book
            {
                Id = 6,
                Title = "You Don't Know JS",
                Author = "Kyle Simpson",
                ISBN = "9781491904244",
                PublicationDate = new DateOnly(2015, 12, 27)
            }
        };

        // Get
        [HttpGet]
        public ActionResult<IEnumerable<Book>> GetBooks()
        {
            return Ok(books);
        }

        // Get By Id
        [HttpGet("{id}")]
        public ActionResult<Book> GetBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        // Post
        [HttpPost]
        public ActionResult<Book> AddBook(Book book)
        {
            book.Id = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;

            books.Add(book);

            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
        }

        // Put
        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book updatedBook)
        {
            var book = books.FirstOrDefault(b => b.Id == id);

            if (book == null)
                return NotFound();

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.ISBN = updatedBook.ISBN;
            book.PublicationDate = updatedBook.PublicationDate;

            return NoContent();
        }

        // Delete By Id
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);

            if (book == null)
                return NotFound();

            books.Remove(book);

            return NoContent();
        }
    }
}
