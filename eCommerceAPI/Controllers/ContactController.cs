using eCommerceAPI.Data;
using eCommerceAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace eCommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ContactController(ApplicationDbContext db)
        {
            this._db = db;
        }


        [HttpGet]
        public IActionResult GetContacts()
        {
            var contacts = _db.Contacts.Include(x => x.Subject).ToList();
            return Ok(contacts);
        }

        //pagination

         [HttpGet("page")]
         public IActionResult GetContacts(int? page)
         {
            //context.Products.OrderBy(p => p.Id).Skip(10).Take(10);

            if (page == null || page < 1)
            {
                page = 1;
            }

            int pageSize = 5; //how many contacts we will display per page
            int totalPages = 0; //total no of pages

            //calc total no of pages
            decimal count = _db.Contacts.Count();
            totalPages = (int) Math.Ceiling(count / pageSize);

            var contacts = _db.Contacts.Include(c => c.Subject)
                .OrderByDescending(c => c.CreatedAt)
                .Skip((int)(page -1) * pageSize) //ignore a certain number of records and start reading after them.
                .Take(pageSize)
                .ToList();

            //we must return object, pagSize abd page

            var response = new
            {
                TotalPages = totalPages,
                PageSize = pageSize,
                Page = page,
                Contacts = contacts
            };

            return Ok(response);

        }


        [HttpGet("subjects")]
        public IActionResult GetSubjects()
        {
            var subjects = _db.Subjects.ToList(); 
            return Ok(subjects);
        }


        [HttpGet("{id}")]
        public IActionResult GetContact(Guid id)
        {
                var contact = _db.Contacts.Include(c => c.Subject).FirstOrDefault(x => x.Id == id);

                if (contact is null)
                {
                    return NotFound();
                }

                return Ok(contact);
  
        }

        [HttpPost]
        public IActionResult CreateContacts(ContactDto contactDto)
        {
            var subject = _db.Subjects.Find(contactDto.SubjectId);


            if (subject == null)
            {
                ModelState.AddModelError("SubjectId", "Please select a valid subject");
                return BadRequest();
            }

            Contact contact = new Contact()
            {
                FirstName = contactDto.FirstName,
                LastName = contactDto.LastName,
                Email = contactDto.Email,
                Phone = contactDto.Phone ?? "",
                Subject = subject,
                Message = contactDto.Message,
                CreatedAt = DateTime.Now
            };

            _db.Contacts.Add(contact);
            _db.SaveChanges();
            return Ok(contact);
        }


        [HttpPut("{id}")]
        public IActionResult UpdateContact(Guid id, ContactDto contactDto)
        {

            var subject = _db.Subjects.Find(contactDto.SubjectId);


            if (subject == null)
            {
                ModelState.AddModelError("Subject", "Please select a valid subject");
                return BadRequest();
            }

            var contact = _db.Contacts.Find(id);

            if (contact is null)
            {
                return NotFound();
            }

            contact.FirstName = contactDto.FirstName;
            contact.LastName = contactDto.LastName;
            contact.Subject = subject;
            contact.Message = contactDto.Message;
            contact.Email = contactDto.Email;
            contact.Phone = contactDto.Phone ?? "";

            _db.SaveChanges();
            return Ok(contact);

        }

        [HttpDelete("{id}")]
        public IActionResult DeleteContact(Guid id)
        {
            // method 1
            //var contact = _db.Contacts.Find(id);

            //if (contact is null)
            //{
            //    return NotFound();
            //}

            //_db.Contacts.Remove(contact);

            //_db.SaveChanges();

            //return Ok();

            //method 2

            try
            {
                Contact contact = new Contact() { Id = id, Subject = new Subject() };
                _db.Contacts.Remove(contact);
                _db.SaveChanges();
            }
            catch(Exception)
            {
                return NotFound();
            }

            return Ok();
            

        }
    }
}
