using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TimeTickSync.API.Models
{
    [Table("tbl_Company_Mst")]
    public class Company
    {
        [Key]
        [Column("CompanyID")]
        public int CompanyId { get; set; }
        [Column("CompanyKey")]
        public Guid CompanyKey { get; set; }
        [Column("AreaAlias")]
        public required string AreaAlias { get; set; }
        [Column("IsSyncEnabled")]
        public bool IsSyncEnabled { get; set; }
    }
}
