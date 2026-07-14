namespace UserManagement.Models.Base;
public interface IAuditable
{
    public DateTime CreatedAt {get;set;}
    public int CreatedBy {get;set;}
    public DateTime ModifiedAt {get;set;}
    public int ModifiedBy {get;set;}
}

