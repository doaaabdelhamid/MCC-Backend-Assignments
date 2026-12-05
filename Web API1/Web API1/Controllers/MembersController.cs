using Microsoft.AspNetCore.Mvc;
using Web_API1.Models;

namespace Web_API1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private static List<Member> members = new List<Member>
        {
            new Member
            {
                Id = 1,
                Name = "Doaa",
                Email = "doaa@gmail.com"
            },

            new Member
            {
                Id = 2,
                Name = "Aml",
                Email = "aml@gmail.com"
            },

            new Member
            {
                Id = 3,
                Name = "Asmaa",
                Email = "asmaa@gmail.com"
            }
        };

        private readonly IConfiguration _configuration;

        public MembersController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET /api/members
        [HttpGet]
        public IActionResult GetMembers()
        {
            return Ok(members);
        }

        // GET /api/members/{id}
        [HttpGet("{id}")]
        public IActionResult GetMemberById(int id)
        {
            var member = members.FirstOrDefault(m => m.Id == id);

            if (member == null)
            {
                return NotFound();
            }

            return Ok(member);
        }

        // POST /api/members
        [HttpPost]
        public IActionResult AddMember(Member member)
        {
            member.Id = members.Count == 0
                ? 1
                : members.Max(m => m.Id) + 1;

            members.Add(member);

            return CreatedAtAction(
                nameof(GetMemberById),
                new { id = member.Id },
                member
            );
        }

        // read "Microsoft Club" inside the controller using IConfiguration.
        [HttpGet("club")]
        public IActionResult GetClubName()
        {
            string? clubName = _configuration["ClubName"];

            return Ok(new { ClubName = clubName });
        }
    }
}
