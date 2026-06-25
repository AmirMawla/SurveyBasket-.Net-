using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Caching.Hybrid;
using SurveyBasket.BLL.Interfaces;
using SurveyBasket.DAL.Data;
using SurveyBasket.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SurveyBasket.BLL.Repositories;
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly HybridCache _hybridCache;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IEmailSender _emailSender;

    public IUserRepository Users { get; private set; }
    public IPollRepository Polls { get; private set; }
    public IQuestionRepository Questions { get; private set; }

    public IVoteRepository Votes { get; private set; }

    public INotificationRepository Notifications { get; private set; }

    public IRoleRepository Roles { get; private set; }

    public UnitOfWork(AppDbContext context , HybridCache hybridCache, UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContextAccessor, IEmailSender emailSender , RoleManager<ApplicationRole> roleManager)
    {
        _hybridCache = hybridCache;
        _context = context;
        _userManager = userManager;
        _httpContextAccessor = httpContextAccessor;
        _emailSender = emailSender;
        _roleManager = roleManager;


        Users = new UserRepository(_userManager);
        Polls = new PollRepository(_context, Notifications);
        Questions = new QuestionRepository(_context, _hybridCache);
        Votes = new VoteRepository(_context);
        Notifications = new NotificationRepository(_context, _userManager, _httpContextAccessor, _emailSender);
        Roles = new RoleRepository(_context , _roleManager);



    }

    public void Dispose()
    => _context.Dispose();
}
