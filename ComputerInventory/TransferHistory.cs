namespace ComputerInventory
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TransferHistory")]
    public partial class TransferHistory
    {
        [Key]
        public int TransferID { get; set; }

        public int? DeviceID { get; set; }

        public DateTime? TransferDate { get; set; }

        public int? FromEmployeeID { get; set; }

        public int? ToEmployeeID { get; set; }

        [StringLength(500)]
        public string Reason { get; set; }

        [StringLength(50)]
        public string DocumentNumber { get; set; }

        public virtual Devices Devices { get; set; }

        public virtual Employees Employees { get; set; }

        public virtual Employees Employees1 { get; set; }
    }
}
