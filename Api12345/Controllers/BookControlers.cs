using System.Text.Json;
using Api12345.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers;
[ApiController]
[Route("BookApi")]
public class BookControllers : ControllerBase
{
    private const string File = "C:\\Users\\Greench\\RiderProjects\\Api12345\\Api12345\\Data\\BookFile.txt";

    [HttpPost("Add-Book")]
    public ActionResult AddBook(Book book)
    {
        if (string.IsNullOrEmpty(book.Title))
        {
            return Conflict("Title cannot be empty.");
        }

        if (string.IsNullOrEmpty(book.Author))
        {
            return Conflict("Author cannot be empty.");
        }

        if (book.PublicationYear < 1800)
        {
            return Conflict("Publication year cannot be greater than 1880 year.");
        }
        var textInfo = System.IO.File.ReadAllText(File);
        var books = JsonSerializer.Deserialize<List<Book>>(textInfo);
        if (books == null)
        {
            books = new List<Book>();
        }
        if (books.Any(x => x.Id == book.Id))
        {
            return Conflict("Employee already exists");
        }
        

        books.Add(book);
        var serialaizer = JsonSerializer.Serialize(books);
        System.IO.File.WriteAllText(File, serialaizer);
        return Ok();
    }

    [HttpGet("Get-Book")]

    public List<Book> GetBook()
    {
        var textInfo = System.IO.File.ReadAllText(File);
        var books = JsonSerializer.Deserialize<List<Book>>(textInfo); 
        return books;
    }

    [HttpPut("Update-Book")]
    public ActionResult UpdateBook(Book book)
    {
        var textInfo = System.IO.File.ReadAllText(File);
        var books = JsonSerializer.Deserialize<List<Book>>(textInfo);
        if (books == null)
        {
            return Conflict("Book null");
        } 
        var updatedBook = books.FirstOrDefault(x => x.Id == book.Id);
        if (updatedBook == null)
        {
            return Conflict("Book not found");
        }
        
        updatedBook.Title = book.Title;
        updatedBook.Author = book.Author;
        var serialaizer = JsonSerializer.Serialize(books);
        System.IO.File.WriteAllText(File, serialaizer);
        return Ok("Book updated");
    }

    [HttpGet("category/{CategoryId}")]
    public ActionResult GetBook(int CategoryId)
    {
        var textInfo = System.IO.File.ReadAllText(File);
        var books = JsonSerializer.Deserialize<List<Book>>(textInfo);

        var book = books.FirstOrDefault(i => i.CategoryId == CategoryId);
        if (book == null)
        {
            return Conflict("Not found book");
        }
        return Ok(book);
    }

    [HttpGet("search/{author}")]
    public ActionResult GetBookByAuthor(string author)
    {
        var textInfo = System.IO.File.ReadAllText(File);
        var books = JsonSerializer.Deserialize<List<Book>>(textInfo);
        
         var search = books.Where(s=> s.Author == author).ToList();
         
         if (search == null)
             return NotFound("Not found book author");
         return Ok(search);
    }

    [HttpDelete("Delete-Book/{Id}")]
    public ActionResult DeleteBook(int Id)
    {
        var textInfo = System.IO.File.ReadAllText(File);
        var books = JsonSerializer.Deserialize<List<Book>>(textInfo);
        if (books == null)
        {
            return NotFound("Book not null");
        }
        
        var bookDelete = books.FirstOrDefault(d => d.Id == Id);
        if (bookDelete == null)
        {
            return NotFound("Book not found");
        }
        books.Remove(bookDelete);
        var serialaizer = JsonSerializer.Serialize(books);
        System.IO.File.WriteAllText(File, serialaizer);
        return Ok("Book deleted");
 
    }
    
}