using BookStore.API.Contract;
using BookStore.Core.Abstractions;
using BookStore.Core.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBooksServices _booksServices;
        public BooksController(IBooksServices booksServices)
        {
            _booksServices = booksServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<BookResponse>>> GetBooks()
        {
            var books = await _booksServices.GetBooks();

            var response = books
                .Select(x => new BookResponse(x.Id,x.Title,x.Description,x.Price))
                .ToList();

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> CreateBook([FromBody] BookRequest bookRequest)
        {
            var (book, error) = Book.Create(Guid.NewGuid(),bookRequest.Title, bookRequest.Description, bookRequest.Price);

            if (!string.IsNullOrEmpty(error))
            {
                return BadRequest(error);
            }

           var bookId = await _booksServices.CreateBook(book);

            return Ok(bookId);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Guid>> UpdateBook(Guid id, [FromBody] BookRequest bookRequest)
        {
            

            await _booksServices.UpdateBook(id, bookRequest.Title, bookRequest.Description, bookRequest.Price);

            return Ok(id);

        }


        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Guid>> RemoveBook(Guid id)
        {
            await _booksServices.RemoveBook(id);

            return Ok(id);

        }

    }
}
