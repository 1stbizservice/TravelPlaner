
using Microsoft.EntityFrameworkCore;

namespace Tp.EF.SoftDelete;


public interface ISoftDeleteable
{
    public DateTime? DeletedAt {get;set;}
    public Guid? DeletionId {get;set;}
};


