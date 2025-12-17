using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfilesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public UserProfilesController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: api/UserProfiles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUserProfiles()
        {
            var profiles = await _context.UserProfiles
                .Include(u => u.IdentityUser)
                .Include(u => u.Orders)
                    .ThenInclude(o => o.Payments)
                .ToListAsync();

            // Map to anonymous objects with explicit email field
            var result = profiles.Select(u => new
            {
                u.UserProfileId,
                u.IdentityUserId,
                u.FirstName,
                u.LastName,
                Email = u.IdentityUser != null ? u.IdentityUser.Email : null,
                UserName = u.IdentityUser != null ? u.IdentityUser.UserName : null,
                u.PhoneNumber,
                u.Address,
                u.CreatedAt,
                u.UpdatedAt,
                u.IsActive,
                IdentityUser = u.IdentityUser != null ? new
                {
                    u.IdentityUser.Id,
                    u.IdentityUser.UserName,
                    u.IdentityUser.Email,
                    u.IdentityUser.NormalizedEmail
                } : null,
                u.Orders,
                u.Carts,
                u.Reviews
            }).ToList();

            return Ok(result);
        }

        // POST: api/UserProfiles
        [HttpPost]
        public async Task<ActionResult<UserProfile>> PostUserProfile([FromBody] UserProfileCreateViewModel vm)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // البحث عن IdentityUser بالبريد
            var identityUser = await _userManager.FindByEmailAsync(vm.Email);
            if (identityUser == null)
                return BadRequest($"No user found with email: {vm.Email}");

            var userProfile = new UserProfile
            {
                IdentityUserId = identityUser.Id,
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                PhoneNumber = vm.PhoneNumber,
                Address = vm.Address,
                IsActive = vm.IsActive,
                Orders = vm.Orders.Select(o => new Order
                {
                    OrderNumber = o.OrderNumber,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    ShippingAddress = o.ShippingAddress,
                    BillingAddress = o.BillingAddress,
                    PhoneNumber = o.PhoneNumber,
                    Notes = o.Notes,
                    OrderDate = o.OrderDate,
                    Payments = o.Payments.Select(p => new Payment
                    {
                        Amount = p.Amount,
                        PaymentMethod = p.PaymentMethod,
                        PaymentStatus = p.PaymentStatus,
                        TransactionId = p.TransactionId,
                        PaymentDate = p.PaymentDate
                    }).ToList()
                }).ToList()
            };

            _context.UserProfiles.Add(userProfile);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserProfiles), new { id = userProfile.UserProfileId }, userProfile);
        }

        private bool UserProfileExists(int id)
        {
            return _context.UserProfiles.Any(e => e.UserProfileId == id);
        }
    }
}
