
namespace Application_Layer.Services.IdentityAndAccess
{
    public class UserManagementService : IUserManagementService
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<Role> _roleManager;
        private readonly UserManager<User> _userManager;


        public UserManagementService(ApplicationDbContext context, RoleManager<Role> roleManager, UserManager<User> userManager = null)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
        }


        public async Task<Result<CreateNewUserDto>> CreateNewUserAsync(CreateNewUserDto model)
        {
            var userByUsername = await _userManager.FindByNameAsync(model.Username);
            if (userByUsername != null)
                return Result.Error("��� �������� ��� ����� ������ ���� ����� ���.");

            var userByEmail = await _userManager.FindByEmailAsync(model.Email);
            if (userByEmail != null)
                return Result.Error("��� ������ ���������� ���� ����� ������.");

            var roleName = model.UserType.ToString();
            var roleExists = await _roleManager.RoleExistsAsync(roleName);
            if (!roleExists)
                return Result.Error("��� �������� ������� ��� ���� �� ������.");

            var user = new User
            {
                UserName = model.Username,
                Email = model.Email,
                PhoneNumber = model.Phone,
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow,
                RoleId = (await _roleManager.FindByNameAsync(roleName)).Id
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                return Result.Error(result.Errors.FirstOrDefault()?.Description ?? "��� ��� ����� ����� ������");
            }

            await _userManager.AddToRoleAsync(user, roleName);

            return Result.Success(model);
        }



        public async Task<Result<PaginatedResult<UserManegeResponse>>> GetAllAsync(UserFilterDto filterDto)
        {
            var Quere = _context.Users.AsNoTracking();

            if (!string.IsNullOrEmpty(filterDto.Search))
            {
                Quere = Quere.Where(x => EF.Functions.Like(x.UserName, $"%{filterDto.Search}%")|| EF.Functions.Like(x.Email, $"%{filterDto.Search}%"));
            }
            if (filterDto.Status.HasValue)
            {
                Quere = Quere.Where(x => x.Status == filterDto.Status.Value);
            }




            var page = filterDto.Page <= 0 ? 1 : filterDto.Page;
            var pageSize = filterDto.PageSize <= 0 ? 10 : filterDto.PageSize;


            var RatingCount = await Quere.CountAsync();

            var users = Quere.Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new UserManegeResponse
                {
                    ID=x.Id,
                    Name = x.UserName,
                    Email = x.Email,
                    Rating = x.Rates.Count(),
                    Status = x.Status,
                    CreatedAt = x.CreatedAt,
                    Avatar = x.Avatar,
                    
                }).ToList();

            var pagination = PaginatedResult<UserManegeResponse>.Sucess(users, RatingCount, page, pageSize);

            return Result<PaginatedResult<UserManegeResponse>>.Success(pagination, "�� ��� ������");


        }
        public async Task<Result<SuspendAndActivateUserDto>> SuspendUserAsync(string UserID)
        {
            var User = await _context.Users.FirstOrDefaultAsync(p => p.Id == UserID);

            if (User == null)
            {
                return Result<SuspendAndActivateUserDto>.NotFound( "�������� ��� �����");
            }
            if (User.Status == UserStatus.Suspended)
            {
                return Result<SuspendAndActivateUserDto>.Conflict( "��� �������� ���� ������");
            }

            User.Status = UserStatus.Suspended;
            try
            {
                await _context.SaveChangesAsync();

                return Result<SuspendAndActivateUserDto>.Success(new SuspendAndActivateUserDto
                {
                    UserID = User.Id
                }, "�� ����� ����� �����");
            }
            catch (Exception ex)
            {
                return Result<SuspendAndActivateUserDto>.Error( "��� ��� ����� ����� ���� ��������");
            }
        }
        public async Task<Result<SuspendAndActivateUserDto>> ActivateUserAsync(string UserId)
        {
            var Users = await _context.Users.FirstOrDefaultAsync(p => p.Id == UserId);
            if (Users == null)
            {
                return Result<SuspendAndActivateUserDto>.NotFound("�������� ��� �����");
            }

            if (Users.Status == UserStatus.Active)
            {
                return Result<SuspendAndActivateUserDto>.Conflict("�������� ��� ������");
            }

            Users.Status = UserStatus.Active;

            try
            {
                await _context.SaveChangesAsync();

                return Result<SuspendAndActivateUserDto>.Success(new SuspendAndActivateUserDto
                {
                    UserID = Users.Id
                }, "�� ����� ����� �����");
            }
            catch (Exception)
            {
                return Result<SuspendAndActivateUserDto>.Error("��� ��� ����� ������ �������");
            }
        }
        public async Task<Result<string>> ChangeUserStatusAsync(int userId, UserStatus newStatus)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return Result<string>.NotFound( "�������� ��� �����");
            }
            user.Status = newStatus;
            await _context.SaveChangesAsync();
            return Result<string>.Success("�� ����� ���� �������� �����");

        }






    }
}
