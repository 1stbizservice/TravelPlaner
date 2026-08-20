using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.TripManagement.Data;



namespace Tp.TripManagement.Services;
public class TripService(ICurrentUser CurrentUser, TripDbContext dbContext, ILogger<TripService> logger)
{

}